using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumTests.Drivers;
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
        private WebDriverWait wait;

        // Selektory pro novou šablonu (Hummingbird)
        private static readonly By ProductLink = By.CssSelector(".product-miniature__title");
        private static readonly By AddToCartButton = By.CssSelector(".product__add-to-cart-button");
        private static readonly By ProceedButton = By.CssSelector("#blockcart-modal a.btn-primary");
        private static readonly By CartItem = By.CssSelector(".js-cart-item");
        private static readonly By RemoveButton = By.CssSelector(".js-remove-from-cart");
        private static readonly By EmptyCartText = By.CssSelector(".cart__empty");
        private static readonly By QuantityInput = By.CssSelector("input.js-cart-line-product-quantity");
        private static readonly By ItemsCount = By.CssSelector(".js-subtotal");
        private static readonly By TotalPrice = By.CssSelector(".js-cart-summary-totals .cart-summary__value");

        [SetUp]
        public void Setup()
        {
            // Prohlížeč se vytvoří přes továrnu: lokálně s oknem, na serveru headless
            driver = WebDriverFactory.Create();

            // Demo obchod se někdy načítá déle, proto 30 sekund
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));
            wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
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
                string filePath = Path.Combine(folderPath, $"{stepName}_{timestamp}.png");

                Screenshot screenshot = ((ITakesScreenshot)driver).GetScreenshot();
                screenshot.SaveAsFile(filePath);

                Console.WriteLine($"Screenshot ulozen: {filePath}");
            }
            catch (Exception e)
            {
                Console.WriteLine($"Nepodarilo se vytvorit screenshot: {e.Message}");
            }
        }

        // --- ČEKÁNÍ: prvek je vidět a dá se použít ---
        private IWebElement WaitFor(By locator)
        {
            return wait.Until(d =>
            {
                var element = d.FindElement(locator);
                return element.Displayed && element.Enabled ? element : null;
            });
        }

        // --- KLIKNUTÍ: posune prvek doprostřed obrazovky a klikne, až když ho nic nezakrývá ---
        private void ClickOn(By locator)
        {
            wait.Until(d =>
            {
                var element = d.FindElement(locator);
                if (!element.Displayed || !element.Enabled) return false;

                ((IJavaScriptExecutor)d).ExecuteScript(
                    "arguments[0].scrollIntoView({ block: 'center', behavior: 'instant' });", element);

                try
                {
                    element.Click();
                    return true;
                }
                catch (ElementClickInterceptedException)
                {
                    return false; // stránka se ještě hýbe, zkusíme to znovu
                }
            });
        }

        // --- SPOLEČNÉ KROKY: otevře obchod, přidá první produkt a přejde do košíku ---
        private void AddFirstProductToCart(string testName)
        {
            driver.Navigate().GoToUrl("https://demo.prestashop.com/#/en/front");
            var frame = wait.Until(d => d.FindElement(By.Id("framelive")));
            driver.SwitchTo().Frame(frame);

            WaitFor(ProductLink);
            TakeScreenshot($"{testName}_1_Uvodni_Stranka");
            ClickOn(ProductLink);

            WaitFor(AddToCartButton);
            TakeScreenshot($"{testName}_2_Detail_Produktu");
            System.Threading.Thread.Sleep(1000); // skripty e-shopu se musí načíst
            ClickOn(AddToCartButton);

            WaitFor(ProceedButton);
            System.Threading.Thread.Sleep(500); // animace modálního okna
            TakeScreenshot($"{testName}_3_Modalni_Okno");
            ClickOn(ProceedButton);

            WaitFor(CartItem);
            TakeScreenshot($"{testName}_4_Kosik_S_Produktem");
        }

        // ======================== TESTY ===========================

        [Test]
        public void TC301_AddItemToCart()
        {
            AddFirstProductToCart("TC301");

            Assert.That(driver.FindElements(CartItem).Count, Is.EqualTo(1), "Zboží se nepřidalo do košíku");
        }

        [Test]
        public void TC302_RemoveItemFromCart()
        {
            AddFirstProductToCart("TC302");

            ClickOn(RemoveButton);

            WaitFor(EmptyCartText);
            Assert.That(driver.FindElements(CartItem).Count, Is.EqualTo(0), "Zboží se nesmazalo z košíku");

            TakeScreenshot("TC302_Prazdny_Kosik");
        }

        [Test]
        public void TC303_UpdateItemQuantity()
        {
            AddFirstProductToCart("TC303");

            var quantityInput = WaitFor(QuantityInput);
            quantityInput.SendKeys(Keys.Control + "a");
            quantityInput.SendKeys("2" + Keys.Enter);

            // Souhrn objednávky se změní, až když obchod změnu opravdu uloží
            bool updated = wait.Until(d => d.FindElement(ItemsCount).Text.Contains("2 items"));
            Assert.That(updated, Is.True, "Množství zboží se neaktualizovalo na 2");

            TakeScreenshot("TC303_Upravene_Mnozstvi");
        }

        [Test]
        public void TC304_CheckTotalPrice()
        {
            AddFirstProductToCart("TC304");

            var text = Regex.Replace(WaitFor(TotalPrice).Text, @"[^\d.,]", "").Replace(",", ".");

            Assert.That(decimal.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out var total), Is.True, "Nepodařilo se přečíst celkovou cenu");
            Assert.That(total, Is.GreaterThan(0), "Celková částka musí být větší než 0");

            TakeScreenshot("TC304_Zkontrolovana_Cena");
        }
    }
}
