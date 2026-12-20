using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace SeleniumTests.Drivers
{
    public static class WebDriverFactory
    {
        public static IWebDriver Create()
        {
            var options = new ChromeOptions();

            // GitHub Actions nastaví proměnnou CI=true -> na serveru běžíme headless (bez okna).
            // Lokálně na Windows se okno normálně zobrazí.
            bool isCi = Environment.GetEnvironmentVariable("CI") == "true";

            if (isCi)
            {
                options.AddArgument("--headless=new");       // běh na pozadí v RAM, bez okna
                options.AddArgument("--no-sandbox");         // aby nespadl v kontejneru serveru
                options.AddArgument("--disable-dev-shm-usage"); // malý /dev/shm na serveru -> zápis do /tmp
                options.AddArgument("--window-size=1920,1080"); // desktop verze (jinak mobilní)
            }

            var driver = new ChromeDriver(options);

            // Lokálně maximalizujeme; na serveru okno není, velikost řeší argument výše.
            if (!isCi)
            {
                driver.Manage().Window.Maximize();
            }

            return driver;
        }
    }
}
