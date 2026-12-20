using NUnit.Framework;
using OpenQA.Selenium;
using SeleniumTests.Drivers;
using SeleniumTests.Pages;

namespace SeleniumTests.Tests
{
    [TestFixture]
    public class SearchTests
    {
        private IWebDriver driver;
        private SearchPage searchPage;

        [SetUp]
        public void SetUp()
        {
            
            driver = WebDriverFactory.Create();
            searchPage = new SearchPage(driver);
        }

        [TearDown]
        public void TearDown()
        {
            if (TestContext.CurrentContext.Result.Outcome.Status == NUnit.Framework.Interfaces.TestStatus.Passed)
            {
                driver.Quit();
                driver.Dispose();
            }
        }

        [Test]
        public void TC201_SearchByKeyword()
        {
            searchPage.Open();
            searchPage.AcceptCookiesIfPresent();

            // Hledáme "mug" (hrnek), protože to v PrestaShop demu reálně existuje
            searchPage.Search("mug");

            Assert.That(searchPage.ResultsCount(), Is.GreaterThan(0), "Výsledky hledání nebyly nalezeny.");
        }

        [Test]
        public void TC202_SearchByInvalidKeyword()
        {
            searchPage.Open();
            searchPage.AcceptCookiesIfPresent();

            searchPage.Search("``");

            Assert.That(searchPage.ResultsCount(), Is.EqualTo(0), "Očekávalo se, že nebudou žádné výsledky.");
        }

        [Test]
        public void TC203_FilterByBrand()
        {
            searchPage.Open();
            searchPage.AcceptCookiesIfPresent();

            // Filtr podle značky je jen na stránce kategorie, ne ve výsledcích hledání
            searchPage.OpenAccessories();
            int before = searchPage.ResultsCount();

            searchPage.ApplyBrandFilters();

            Assert.That(searchPage.ResultsCount(), Is.GreaterThan(0), "Filtr podle značky nedal žádné výsledky.");
            Assert.That(searchPage.ResultsCount(), Is.LessThan(before), "Filtr podle značky nic nevyfiltroval.");
        }

        [Test]
        public void TC204_SortByPriceAscending()
        {
            searchPage.Open();
            searchPage.AcceptCookiesIfPresent();

            searchPage.Search("mug");
            searchPage.ApplyPriceAscendingSort();

            var prices = searchPage.GetPrices();

            Assert.That(prices, Is.Not.Empty, "Ceny nebyly nalezeny.");
            Assert.That(prices, Is.Ordered, "Ceny nejsou seřazené od nejnižší.");
        }
    }
}
