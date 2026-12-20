using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace SeleniumTests.Pages
{
    public class SearchPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        // Selektory pro novou šablonu (Hummingbird)
        private static readonly By ShopFrame = By.Id("framelive");
        private static readonly By SearchInput = By.CssSelector("input[name='s']");
        private static readonly By PageTitle = By.CssSelector("h1");
        private static readonly By ProductCard = By.CssSelector("#js-product-list .product-miniature");
        private static readonly By ProductPrice = By.CssSelector("#js-product-list .product-miniature__price");
        private static readonly By SortButton = By.Id("sort_dropdown_button");
        private static readonly By SortPriceAscending = By.CssSelector(".products__sort-dropdown a[aria-label*='Price, low to high']");
        private static readonly By AccessoriesLink = By.CssSelector("header a[href$='/6-accessories']");
        private static readonly By BrandFilter = By.CssSelector("section[data-name='Brand'] .accordion-button");
        private static readonly By BrandOption = By.CssSelector("section[data-name='Brand'] a.js-search-link");

        public SearchPage(IWebDriver driver)
        {
            this.driver = driver;

            // Demo obchod se někdy načítá déle, proto 30 sekund
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));
            wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
        }

        // Otevře demo a přepne se do obchodu
        public void Open()
        {
            driver.Navigate().GoToUrl("https://demo.prestashop.com/#/en/front");
            var frame = wait.Until(d => d.FindElement(ShopFrame));
            driver.SwitchTo().Frame(frame);
            WaitFor(SearchInput);
        }

        // Demo teď žádnou cookie lištu neukazuje, metoda zůstává kvůli testům
        public void AcceptCookiesIfPresent()
        {
        }

        // Vyhledá slovo a počká na stránku s výsledky (její nadpis obsahuje hledané slovo)
        public void Search(string keyword)
        {
            var input = WaitFor(SearchInput);
            input.Clear();
            input.SendKeys(keyword + Keys.Enter);

            wait.Until(d => d.FindElement(PageTitle).Text.Contains(keyword));
        }

        public int ResultsCount()
        {
            return driver.FindElements(ProductCard).Count;
        }

        public void OpenAccessories()
        {
            ClickOn(AccessoriesLink);
            wait.Until(d => d.FindElement(PageTitle).Text.Contains("Accessories"));
        }

        // Vybere první značku a počká, až se seznam produktů zmenší
        public void ApplyBrandFilters()
        {
            int before = ResultsCount();

            ClickOn(BrandFilter);
            ClickOn(BrandOption);

            wait.Until(d =>
            {
                int now = d.FindElements(ProductCard).Count;
                return now > 0 && now < before;
            });
        }

        // Seřadí produkty a počká, až tlačítko ukáže nové řazení
        public void ApplyPriceAscendingSort()
        {
            ClickOn(SortButton);
            ClickOn(SortPriceAscending);

            wait.Until(d => d.FindElement(SortButton).Text.Contains("Price, low to high"));
        }

        public List<decimal> GetPrices()
        {
            return wait.Until(d =>
            {
                var prices = d.FindElements(ProductPrice).Select(e => ParsePrice(e.Text)).ToList();
                return prices.Count > 0 ? prices : null;
            });
        }

        // Např. "€14.28" nebo "14,28 €" -> 14.28
        private static decimal ParsePrice(string text)
        {
            var number = Regex.Match(text, @"\d+[.,]\d{2}").Value.Replace(",", ".");
            return decimal.Parse(number, CultureInfo.InvariantCulture);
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