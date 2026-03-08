using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace SeleniumTests.Pages
{
    public class LoginPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait; // Přidáváme chytrého čekače

        public LoginPage(IWebDriver driver)
        {
            this.driver = driver;
            // Nastavíme limit na 15 vteřin pro celou přihlašovací stránku
            this.wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));
        }

        public void Open()
        {
            // 1. Otevřeme správnou adresu PrestaShopu
            driver.Navigate().GoToUrl("https://demo.prestashop.com/#/en/front");

            // 2. Počkáme na iFrame a proskočíme dovnitř (bez toho robot e-shop neuvidí!)
            wait.Until(d => d.FindElement(By.Id("framelive")));
            driver.SwitchTo().Frame("framelive");

            // 3. Najdeme tlačítko "Sign in" (v PrestaShopu je to odkaz 'a' uvnitř 'div.user-info')
            var userInfoBtn = wait.Until(d => d.FindElement(By.CssSelector("div.user-info a")));
            userInfoBtn.Click();
        }

      
        // U e-mailu přidáme i wait, aby robot počkal na načtení celého formuláře
        public IWebElement EmailField => wait.Until(d => d.FindElement(By.Name("email")));
        public IWebElement PasswordField => driver.FindElement(By.Name("password"));
        public IWebElement SubmitButton => driver.FindElement(By.Id("submit-login"));

        public void Login(string email, string password)
        {
            // Tady už robot jen bezpečně vyplní políčka
            EmailField.Clear();
            EmailField.SendKeys(email);

            PasswordField.Clear();
            PasswordField.SendKeys(password);

            SubmitButton.Click();
        }
    }
}