using TestProject.Core;
using TestProject.Pages;

namespace TestProject.Tests
{
    public class CartTests : BaseTest
    {
        private const string BaseUrl = "https://www.saucedemo.com/";

        [Test]
        public void GoToCart()
        {
            driver.Navigate().GoToUrl(BaseUrl);
            var loginPage = new LoginPage(driver);

            loginPage.Login("standard_user", "secret_sauce");

            var cartPage = new CartPage(driver);
            cartPage.GoToCart();

            Assert.That(driver.Url, Is.EqualTo($"{BaseUrl}cart.html"));
        }

        [Test]
        public void ContinueShopping()
        {
            driver.Navigate().GoToUrl(BaseUrl);
            var loginPage = new LoginPage(driver);

            loginPage.Login("standard_user", "secret_sauce");

            var cartPage = new CartPage(driver);
            cartPage.GoToCart();
            cartPage.ContinueShopping();

            Assert.That(driver.Url, Is.EqualTo($"{BaseUrl}inventory.html"));
        }

        [Test]
        public void IsCartEmpty()
        {
            driver.Navigate().GoToUrl(BaseUrl);
            var loginPage = new LoginPage(driver);

            loginPage.Login("standard_user", "secret_sauce");

            var inventoryPage = new InventoryPage(driver);
            inventoryPage.IsPageLoaded();

            inventoryPage.AddToCartByName("Sauce Labs Backpack");

            var cartPage = new CartPage(driver);
            cartPage.GoToCart();

            Assert.That(cartPage.IsCartEmpty(), Is.False);
        }

        [Test]
        public void RemoveItemFromCart()
        {
            driver.Navigate().GoToUrl(BaseUrl);
            var loginPage = new LoginPage(driver);

            loginPage.Login("standard_user", "secret_sauce");

            var inventoryPage = new InventoryPage(driver);
            inventoryPage.IsPageLoaded();

            inventoryPage.AddToCartByName("Sauce Labs Backpack");

            var cartPage = new CartPage(driver);
            cartPage.GoToCart();

            Assert.That(cartPage.IsCartEmpty(), Is.False);

            cartPage.RemoveItem();

            Assert.That(cartPage.IsCartEmpty(), Is.True);
        }

        [Test]
        public void Checkout()
        {
            driver.Navigate().GoToUrl(BaseUrl);
            var loginPage = new LoginPage(driver);

            loginPage.Login("standard_user", "secret_sauce");

            var inventoryPage = new InventoryPage(driver);
            inventoryPage.IsPageLoaded();

            inventoryPage.AddToCartByName("Sauce Labs Backpack");

            var cartPage = new CartPage(driver);
            cartPage.GoToCart();

            Assert.That(cartPage.IsCartEmpty(), Is.False);

            cartPage.Checkout();

            Assert.That(driver.Url, Is.EqualTo(BaseUrl + "checkout-step-one.html"));
        }
    }
}
