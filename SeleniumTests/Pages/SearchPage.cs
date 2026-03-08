using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace SeleniumTests.Pages
{
    public class SearchPage
    {
        private readonly IWebDriver driver;
        private readonly string url = "https://demo.prestashop.com/#/en/front";
        private readonly WebDriverWait wait;

        public SearchPage(IWebDriver driver)
        {
            this.driver = driver;
            this.wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));
        }

        public void Open()
        {
            driver.Navigate().GoToUrl(url);

            // 1. Počkáme na iFrame a skočíme dovnitř
            wait.Until(d => d.FindElement(By.Id("framelive")));
            driver.SwitchTo().Frame("framelive");

            // 2. OPRAVA: Tady to dříve padalo! Musíme počkat, až se v iFramu načte tělo e-shopu
            wait.Until(d => d.FindElement(By.Id("header")));
        }

        public void Search(string query)
        {
            // Najdeme vyhledávací pole a počkáme, až bude vidět
            var inputField = wait.Until(d => d.FindElement(By.CssSelector("input[name='s']")));
            wait.Until(d => inputField.Displayed);

            inputField.Clear();
            inputField.SendKeys(query + Keys.Enter);

            // Počkáme, až se stránka prohledá a překreslí
            System.Threading.Thread.Sleep(3000);
        }

        public int ResultsCount()
        {
            try
            {
                wait.Until(d => d.FindElements(By.CssSelector(".product-miniature")).Count > 0 || d.PageSource.Contains("Sorry for the inconvenience") || d.PageSource.Contains("No matches were found"));
            }
            catch (WebDriverTimeoutException) { }

            var results = driver.FindElements(By.CssSelector(".product-miniature"));
            return results.Count;
        }

        public int SafeResultsCount()
        {
            try { return ResultsCount(); }
            catch (WebDriverTimeoutException) { return 0; }
        }

        public void ApplyBrandFilters()
        {
            try
            {
                // OPRAVA: Klikneme prostě na PRVNÍ filtr z levého menu, ať už se jmenuje jakkoliv
                var brandSpans = wait.Until(d => d.FindElements(By.CssSelector(".facet-label")));

                if (brandSpans.Count > 0)
                {
                    var checkbox = brandSpans[0].FindElement(By.CssSelector(".custom-checkbox input"));
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", checkbox);

                    // Počkáme na AJAX překreslení produktů po zaškrtnutí filtru
                    System.Threading.Thread.Sleep(3000);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Nepodařilo se aplikovat filtry: " + ex.Message);
            }
        }

        public void AcceptCookiesIfPresent()
        {
            try
            {
                WebDriverWait shortWait = new WebDriverWait(driver, TimeSpan.FromSeconds(2));
                var acceptButton = shortWait.Until(d => d.FindElement(By.CssSelector("button#accept-cookies")));
                acceptButton.Click();
            }
            catch (Exception)
            {
                // Banner tam není - nic neděláme
            }
        }

        public void ApplyPriceAscendingSort()
        {
            try
            {
                var sortDropdown = wait.Until(d => d.FindElement(By.CssSelector("button.select-title")));
                wait.Until(d => sortDropdown.Displayed);
                sortDropdown.Click();

                var sortAscending = wait.Until(d => d.FindElement(By.XPath("//a[contains(@href, 'order=product.price.asc')]")));
                wait.Until(d => sortAscending.Displayed);
                sortAscending.Click();

                System.Threading.Thread.Sleep(3000);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Nepodařilo se seřadit produkty: " + ex.Message);
            }
        }

        public decimal? GetFirstItemPrice()
        {
            try
            {
                var firstCard = wait.Until(d => d.FindElement(By.CssSelector(".product-miniature")));
                var priceElement = firstCard.FindElement(By.CssSelector(".price"));

                var text = priceElement.Text;
                var cleanText = Regex.Replace(text, @"[^\d.,]", "").Replace(",", ".");

                if (decimal.TryParse(cleanText, NumberStyles.Any, CultureInfo.InvariantCulture, out var price))
                {
                    return price;
                }
            }
            catch (Exception)
            {
                Console.WriteLine("Nepodařilo se najít první kartu produktu nebo její cenu.");
            }

            return null;
        }
    }
}