using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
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
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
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
            searchPage.AcceptCookiesIfPresent(); // Dobrý zvyk to odkliknout hned na začátku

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

            searchPage.Search("mug");
            searchPage.ApplyBrandFilters();

            Assert.That(searchPage.ResultsCount(), Is.GreaterThan(0), "Filtr podle značky nedal žádné výsledky.");
        }

        [Test]
        public void TC204_SortByPriceAscending()
        {
            searchPage.Open();
            searchPage.AcceptCookiesIfPresent();

            searchPage.Search("mug");
            searchPage.ApplyPriceAscendingSort();

            var firstPrice = searchPage.GetFirstItemPrice();

            Assert.That(firstPrice, Is.Not.Null, "Cena první karty nebyla nalezena.");
            Assert.That(firstPrice, Is.LessThan(5000), $"Očekávala se nízká cena, ale bylo získáno: {firstPrice}");
        }
    }
}