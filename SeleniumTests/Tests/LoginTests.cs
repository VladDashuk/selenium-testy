using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumTests.Drivers;
using SeleniumTests.Pages;

namespace SeleniumTests.Tests
{
    [TestFixture]
    public class LoginTests
    {
        private IWebDriver driver;
        private LoginPage loginPage;

        [SetUp]
        public void SetUp()
        {
            driver = WebDriverFactory.Create();
            driver.Navigate().GoToUrl("https://demo.prestashop.com/#/en/front");
            loginPage = new LoginPage(driver);
            loginPage.Open();
        }

        [Test]
        public void TC101_UspesnePrihlaseni()
        {
            loginPage.Open();
            loginPage.Login("sefas39009@ostahie.com", "passtest123456");

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            var heading = wait.Until(d => d.FindElement(By.TagName("h1")));

        }

        [Test]
        public void TC102_NespravneHeslo()
        {
            // 1. Otevřeme přihlašovací stránku
            loginPage.Open();

            // 2. Zkusíme se přihlásit s existujícím e-mailem, ale naprostým nesmyslem místo hesla
            loginPage.Login("test@test.com", "uplnespatneheslo123");

            // 3. Vytvoříme si čekače pro tento test
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

            // 4. PrestaShop ukazuje chyby v elementu s třídou ".alert-danger"
            var errorAlert = wait.Until(d => d.FindElement(By.CssSelector(".alert-danger")));

            // 5. Zkontrolujeme, že je hláška viditelná a že opravdu hlásí chybu přihlášení
            Assert.That(errorAlert.Displayed, Is.True, "Červená chybová hláška se vůbec neobjevila.");
            Assert.That(errorAlert.Text.Length, Is.GreaterThan(0), "Chybová hláška je prázdná.");
        }

        [Test]
        public void TC103_PrazdnaPole()
        {
            // 1. Otevřeme přihlašovací stránku
            loginPage.Open();

            // 2. Schválně pošleme prázdný formulář
            loginPage.Login("", "");

            // 3. Zeptáme se políčka pro e-mail na jeho interní HTML5 chybovou hlášku
            var emailInput = loginPage.EmailField;
            var validationMessage = emailInput.GetAttribute("validationMessage");

            // 4. Zkontrolujeme, že prohlížeč zablokoval odeslání
            Assert.That(validationMessage, Is.Not.Empty, "Očekávala se chybová hláška HTML5 validace, ale formulář ji ignoroval.");

            // ověříme že přihlašovací tlačítko nikam nezmizelo a formulář tam stále je.
            Assert.That(loginPage.SubmitButton.Displayed, Is.True, "Tlačítko pro přihlášení zmizelo, formulář se pravděpodobně odeslal!");
        }




        [TearDown]
        public void TearDown()
        {
            driver.Quit();
            driver.Dispose();
        }
    }
}
