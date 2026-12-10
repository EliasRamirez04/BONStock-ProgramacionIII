using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Xunit;

namespace BONStock.E2ETests;

public class BonStockFunctionalTests : BaseE2ETest
{
    [Fact(DisplayName = "CP-001: Inicio de sesion exitoso con credenciales validas (HU-01)")]
    public void Login_ValidCredentials_RedirectsToDashboard()
    {
        Driver.Navigate().GoToUrl($"{BaseUrl}/login");
        Driver.FindElement(By.Id("email")).SendKeys("admin@bonstock.do");
        Driver.FindElement(By.Id("password")).SendKeys("Admin123*");
        Driver.FindElement(By.Id("btn-login")).Click();

        Wait.Until(d => d.Url.Contains("/dashboard"));
        Assert.Contains("/dashboard", Driver.Url);
    }

    [Fact(DisplayName = "CP-002: Rechazo de inicio de sesion con credenciales invalidas (HU-01)")]
    public void Login_InvalidCredentials_ShowsValidationAlert()
    {
        Driver.Navigate().GoToUrl($"{BaseUrl}/login");
        Driver.FindElement(By.Id("email")).SendKeys("admin@bonstock.do");
        Driver.FindElement(By.Id("password")).SendKeys("ClaveIncorrecta999");
        Driver.FindElement(By.Id("btn-login")).Click();

        var errorBanner = Wait.Until(d => d.FindElement(By.CssSelector(".alert-danger, [data-testid='login-error']")));
        Assert.True(errorBanner.Displayed);
    }

    [Fact(DisplayName = "CP-003: Registro de nuevo producto en el catalogo (HU-02)")]
    public void Products_CreateNewProduct_AppearsInCatalog()
    {
        LoginAsAdmin();
        string code = $"PRD-{DateTime.UtcNow:HHmmss}";

        Driver.Navigate().GoToUrl($"{BaseUrl}/products/create");
        Driver.FindElement(By.Id("code")).SendKeys(code);
        Driver.FindElement(By.Id("name")).SendKeys("Cajas de Empaque Kraft");
        new SelectElement(Driver.FindElement(By.Id("categoryId"))).SelectByIndex(1);
        Driver.FindElement(By.Id("minStock")).Clear();
        Driver.FindElement(By.Id("minStock")).SendKeys("10");
        Driver.FindElement(By.Id("btn-save-product")).Click();

        Wait.Until(d => d.Url.Contains("/products"));
        Assert.Contains(code, Driver.PageSource);
    }

    [Fact(DisplayName = "CP-004: Registro de entrada de inventario actualiza stock (HU-05)")]
    public void Inventory_RegisterEntry_IncreasesStock()
    {
        LoginAsAdmin();
        Driver.Navigate().GoToUrl($"{BaseUrl}/movements/entry");

        new SelectElement(Driver.FindElement(By.Id("productId"))).SelectByIndex(1);
        Driver.FindElement(By.Id("quantity")).Clear();
        Driver.FindElement(By.Id("quantity")).SendKeys("25");
        Driver.FindElement(By.Id("notes")).SendKeys("Reposicion automatizada E2E");
        Driver.FindElement(By.Id("btn-submit-movement")).Click();

        var successAlert = Wait.Until(d => d.FindElement(By.CssSelector(".alert-success, [data-testid='movement-success']")));
        Assert.True(successAlert.Displayed);
    }

    [Fact(DisplayName = "CP-005: Bloqueo de salida superior al stock disponible (HU-06)")]
    public void Inventory_RegisterExitExceedingStock_BlocksOperation()
    {
        LoginAsAdmin();
        Driver.Navigate().GoToUrl($"{BaseUrl}/movements/exit");

        new SelectElement(Driver.FindElement(By.Id("productId"))).SelectByIndex(1);
        Driver.FindElement(By.Id("quantity")).Clear();
        Driver.FindElement(By.Id("quantity")).SendKeys("999999");
        Driver.FindElement(By.Id("btn-submit-movement")).Click();

        var errorAlert = Wait.Until(d => d.FindElement(By.CssSelector(".alert-danger, [data-testid='movement-error']")));
        Assert.True(errorAlert.Displayed);
    }
}
