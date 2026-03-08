using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Globalization;

namespace SeleniumTests.Tests
{
    [TestFixture]
    public class CartTests
    {
        private IWebDriver driver;

        [SetUp]
        public void Setup()
        {
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
        }

        [TearDown]
        public void TearDown()
        {
            if (TestContext.CurrentContext.Result.Outcome.Status == NUnit.Framework.Interfaces.TestStatus.Passed)
            {
                if (driver != null)
                {
                    driver.Quit();
                    driver.Dispose();
                }
            }
        }

        // --- POMOCNÁ METODA PRO SCREENSHOTY ---
        private void TakeScreenshot(string stepName)
        {
            try
            {
                string folderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Screenshots");
                Directory.CreateDirectory(folderPath);

                string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string fileName = $"{stepName}_{timestamp}.png";
                string filePath = Path.Combine(folderPath, fileName);

                Screenshot screenshot = ((ITakesScreenshot)driver).GetScreenshot();
                screenshot.SaveAsFile(filePath);

                Console.WriteLine($"📸 Screenshot uložen: {filePath}");
            }
            catch (Exception e)
            {
                Console.WriteLine($"❌ Nepodařilo se vytvořit screenshot: {e.Message}");
            }
        }

        // --- POMOCNÁ METODA PRO PŘÍPRAVU KOŠÍKU (Opravená verze pro modál) ---
        private void PrepareCartWithOneItem()
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));
            driver.Navigate().GoToUrl("https://demo.prestashop.com/#/en/front");
            wait.Until(d => d.FindElement(By.Id("framelive")));
            driver.SwitchTo().Frame("framelive");

            var firstProduct = wait.Until(d => d.FindElement(By.CssSelector(".product-miniature")));
            wait.Until(d => firstProduct.Displayed);
            firstProduct.Click();

            var addToCartBtn = wait.Until(d => d.FindElement(By.CssSelector(".add-to-cart")));
            wait.Until(d => addToCartBtn.Displayed && addToCartBtn.Enabled);

            // OPRAVA 1: Počkáme 1 vteřinu, než se načtou skripty e-shopu, a pak klikneme bezpečně
            System.Threading.Thread.Sleep(1000);
            try { addToCartBtn.Click(); }
            catch { ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", addToCartBtn); }

            var modal = wait.Until(d => d.FindElement(By.Id("blockcart-modal")));
            wait.Until(d => modal.Displayed);
            System.Threading.Thread.Sleep(500);

            var proceedBtn = modal.FindElement(By.CssSelector("a.btn-primary"));
            try { proceedBtn.Click(); }
            catch { ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", proceedBtn); }

            wait.Until(d => d.FindElement(By.CssSelector(".cart-item")));
        }

        // ==========================================================
        // ======================== TESTY ===========================
        // ==========================================================

        [Test]
        public void TC301_AddItemToCart()
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));

            driver.Navigate().GoToUrl("https://demo.prestashop.com/#/en/front");
            wait.Until(d => d.FindElement(By.Id("framelive")));
            driver.SwitchTo().Frame("framelive");

            TakeScreenshot("TC301_1_Uvodni_Stranka");

            var firstProduct = wait.Until(d => d.FindElement(By.CssSelector(".product-miniature")));
            wait.Until(d => firstProduct.Displayed);
            firstProduct.Click();

            TakeScreenshot("TC301_2_Detail_Produktu");

            var addToCartBtn = wait.Until(d => d.FindElement(By.CssSelector(".add-to-cart")));
            wait.Until(d => addToCartBtn.Displayed && addToCartBtn.Enabled);
            addToCartBtn.Click();

            // OPRAVA: Robustnější čekání na modální okno
            var modal = wait.Until(d => d.FindElement(By.Id("blockcart-modal")));
            wait.Until(d => modal.Displayed);
            System.Threading.Thread.Sleep(500);

            TakeScreenshot("TC301_3_Modalni_Okno");

            var proceedToCheckoutBtn = modal.FindElement(By.CssSelector("a.btn-primary"));
            try { proceedToCheckoutBtn.Click(); }
            catch (ElementNotInteractableException) { ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", proceedToCheckoutBtn); }

            wait.Until(d => d.FindElement(By.CssSelector(".cart-item")));
            TakeScreenshot("TC301_4_Kosik_S_Produktem");

            var cartItems = driver.FindElements(By.CssSelector(".cart-item"));
            Assert.That(cartItems.Count, Is.GreaterThan(0), "Zboží se nepřidalo do košíku");
        }

        [Test]
        public void TC302_RemoveItemFromCart()
        {
            PrepareCartWithOneItem();

            var removeButtons = driver.FindElements(By.CssSelector(".remove-from-cart"));

            if (removeButtons.Count > 0)
            {
                removeButtons[0].Click();
                System.Threading.Thread.Sleep(3000);

                var cartItems = driver.FindElements(By.CssSelector(".cart-item"));
                Assert.That(cartItems.Count, Is.EqualTo(0), "Zboží se nesmazalo z košíku");

                TakeScreenshot("TC302_Prazdny_Kosik");
            }
            else
            {
                Assert.Inconclusive("V košíku nebylo žádné zboží ke smazání");
            }
        }

        [Test]
        public void TC303_UpdateItemQuantity()
        {
            PrepareCartWithOneItem();

            var quantityInput = driver.FindElement(By.CssSelector("input.js-cart-line-product-quantity"));

            // OPRAVA 2: Vybereme všechen text (Ctrl+A) a přepíšeme ho na "2"
            quantityInput.SendKeys(Keys.Control + "a");
            quantityInput.SendKeys("2" + Keys.Enter);

            System.Threading.Thread.Sleep(3000);

            var refreshedQuantityInput = driver.FindElement(By.CssSelector("input.js-cart-line-product-quantity"));
            var updatedValue = refreshedQuantityInput.GetAttribute("value");

            Assert.That(updatedValue, Is.EqualTo("2"), "Množství zboží se neaktualizovalo na 2");

            TakeScreenshot("TC303_Upravene_Mnozstvi");
        }

        [Test]
        public void TC304_CheckTotalPrice()
        {
            PrepareCartWithOneItem();

            var totalElement = driver.FindElement(By.CssSelector(".cart-total .value"));

            var text = Regex.Replace(totalElement.Text, @"[^\d.,]", "").Replace(",", ".");

            Assert.That(decimal.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out var total), Is.True, "Nepodařilo se přečíst celkovou cenu");
            Assert.That(total, Is.GreaterThan(0), "Celková částka musí být větší než 0");

            TakeScreenshot("TC304_Zkontrolovana_Cena");
        }
    }
}