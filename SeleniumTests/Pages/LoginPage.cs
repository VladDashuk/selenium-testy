using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Linq;

namespace SeleniumTests.Pages
{
    public class LoginPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        // Selektory pro novou šablonu (Hummingbird)
        private static readonly By ShopFrame = By.Id("framelive");
        private static readonly By SignInLink = By.CssSelector(".ps-customersignin a[href*='login']");
        private static readonly By EmailInput = By.CssSelector("#login-form input[name='email']");
        private static readonly By PasswordInput = By.CssSelector("#login-form input[name='password']");
        private static readonly By SubmitLogin = By.Id("submit-login");
        private static readonly By AccountMenu = By.Id("userMenuButton");
        private static readonly By ErrorMessage = By.CssSelector(".alert-danger");

        public LoginPage(IWebDriver driver)
        {
            this.driver = driver;

            // Demo obchod se někdy načítá déle, proto 30 sekund
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));
            wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
        }

        public IWebElement EmailField => WaitFor(EmailInput);
        public IWebElement PasswordField => WaitFor(PasswordInput);
        public IWebElement SubmitButton => WaitFor(SubmitLogin);

        // Tlačítko účtu existuje, jen když je zákazník přihlášený
        public IWebElement AccountButton => WaitFor(AccountMenu);
        public IWebElement ErrorAlert => WaitFor(ErrorMessage);

        // Přepne se do obchodu a otevře přihlašovací stránku
        public void Open()
        {
            driver.SwitchTo().DefaultContent();
            var frame = wait.Until(d => d.FindElement(ShopFrame));
            driver.SwitchTo().Frame(frame);

            ClickOn(SignInLink);
            WaitFor(SubmitLogin);
        }

        public void Login(string email, string password)
        {
            EmailField.Clear();
            EmailField.SendKeys(email);

            PasswordField.Clear();
            PasswordField.SendKeys(password);

            ClickOn(SubmitLogin);
        }

        // Počká, až je prvek vidět
        private IWebElement WaitFor(By locator)
        {
            return wait.Until(d => d.FindElements(locator).FirstOrDefault(e => e.Displayed));
        }

        // Posune prvek doprostřed obrazovky a klikne, až když ho nic nezakrývá
        private void ClickOn(By locator)
        {
            wait.Until(d =>
            {
                var element = d.FindElements(locator).FirstOrDefault(e => e.Displayed && e.Enabled);
                if (element == null) return false;

                ((IJavaScriptExecutor)d).ExecuteScript(
                    "arguments[0].scrollIntoView({ block: 'center', behavior: 'instant' });", element);

                try
                {
                    element.Click();
                    return true;
                }
                catch (ElementClickInterceptedException)
                {
                    return false;
                }
            });
        }
    }
}