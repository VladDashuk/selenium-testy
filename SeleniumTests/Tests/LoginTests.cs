using NUnit.Framework;
using OpenQA.Selenium;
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
            // Výchozí zákazník demo obchodu
            loginPage.Login("pub@prestashop.com", "123456789");

            // Tlačítko účtu se ukáže jen po úspěšném přihlášení
            Assert.That(loginPage.AccountButton.Displayed, Is.True, "Uživatel není přihlášený.");
        }

        [Test]
        public void TC102_NespravneHeslo()
        {
            loginPage.Login("test@test.com", "uplnespatneheslo123");

            var errorAlert = loginPage.ErrorAlert;
            Assert.That(errorAlert.Displayed, Is.True, "Červená chybová hláška se vůbec neobjevila.");
            Assert.That(errorAlert.Text.Length, Is.GreaterThan(0), "Chybová hláška je prázdná.");
        }

        [Test]
        public void TC103_PrazdnaPole()
        {
            // Schválně pošleme prázdný formulář
            loginPage.Login("", "");

            // Hláška prohlížeče, např. "Please fill out this field."
            var validationMessage = loginPage.EmailField.GetAttribute("validationMessage");
            Assert.That(validationMessage, Is.Not.Empty, "Očekávala se chybová hláška HTML5 validace, ale formulář ji ignoroval.");

            // Formulář tam stále je, takže se neodeslal
            Assert.That(loginPage.SubmitButton.Displayed, Is.True, "Tlačítko pro přihlášení zmizelo, formulář se pravděpodobně odeslal!");
        }

        [TearDown]
        public void TearDown()
        {
            driver?.Quit();
            driver?.Dispose();
        }
    }
}