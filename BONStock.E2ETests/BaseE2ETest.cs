using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace BONStock.E2ETests;

public abstract class BaseE2ETest : IDisposable
{
    protected readonly IWebDriver Driver;
    protected readonly WebDriverWait Wait;
    protected readonly string BaseUrl;

    protected BaseE2ETest()
    {
        BaseUrl = Environment.GetEnvironmentVariable("BONSTOCK_BASE_URL") ?? "http://localhost:5000";

        var options = new ChromeOptions();
        if (Environment.GetEnvironmentVariable("HEADLESS") == "true")
        {
            options.AddArgument("--headless=new");
        }
        options.AddArgument("--window-size=1366,768");
        options.AddArgument("--no-sandbox");
        options.AddArgument("--disable-dev-shm-usage");

        Driver = new ChromeDriver(options);
        Driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
        Wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
    }

    protected void LoginAsAdmin()
    {
        Driver.Navigate().GoToUrl($"{BaseUrl}/login");
        Driver.FindElement(By.Id("email")).SendKeys("admin@bonstock.do");
        Driver.FindElement(By.Id("password")).SendKeys("Admin123*");
        Driver.FindElement(By.Id("btn-login")).Click();
        Wait.Until(d => d.Url.Contains("/dashboard"));
    }

    public void Dispose()
    {
        Driver.Quit();
        Driver.Dispose();
    }
}
