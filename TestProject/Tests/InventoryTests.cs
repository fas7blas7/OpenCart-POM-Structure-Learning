
using TestProject.Core;
using TestProject.Pages;

namespace TestProject.Tests
{

    public class InventoryTests : BaseTest
    {
        private const string BaseUrl = "https://www.saucedemo.com/";

        [Test]
        public void AddToCartByName()
        {
            driver.Navigate().GoToUrl(BaseUrl);
            var loginPage = new LoginPage(driver);
            loginPage.Login("standard_user", "secret_sauce");

            var inventoryPage = new InventoryPage(driver);
            inventoryPage.IsPageLoaded();

            inventoryPage.AddToCartByName("Sauce Labs Backpack");
        }

        [Test]
        public void RemoveFromCart()
        {
            driver.Navigate().GoToUrl(BaseUrl);
            var loginPage = new LoginPage(driver);
            loginPage.Login("standard_user", "secret_sauce");

            var inventoryPage = new InventoryPage(driver);
            inventoryPage.IsPageLoaded();

            var productName = "Sauce Labs Bike Light";
            inventoryPage.AddToCartByName(productName);
            inventoryPage.RemoveProduct(productName);
        }
    }
}
