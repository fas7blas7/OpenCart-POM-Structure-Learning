using TestProject.Core;
using TestProject.Pages;

namespace TestProject.Tests
{

    [TestFixture]
    public class CheckoutTests : BaseTest
    {
        private const string BaseUrl = "https://www.saucedemo.com/";


        [Test]
        public void TestCheckoutPageLoaded()
        {
            driver.Navigate().GoToUrl(BaseUrl);
            var loginPage = new LoginPage(driver);
            loginPage.Login("standard_user", "secret_sauce");

            var inventoryPage = new InventoryPage(driver);
            inventoryPage.IsPageLoaded();

            inventoryPage.AddToCartByName("Sauce Labs Backpack");
            var cartPage = new CartPage(driver);
            cartPage.GoToCart();
            cartPage.Checkout();

            var checkoutPage = new CheckoutPage(driver);
            
            Assert.That(checkoutPage.IsPageLoaded(), Is.True, "The checkout page did not load correctly.");
        }

       
        [Test]
        public void TestContinueToNextStep()
        {
            driver.Navigate().GoToUrl(BaseUrl);
            var loginPage = new LoginPage(driver);
            loginPage.Login("standard_user", "secret_sauce");

            var inventoryPage = new InventoryPage(driver);
            inventoryPage.IsPageLoaded();

            inventoryPage.AddToCartByName("Sauce Labs Backpack");
            var cartPage = new CartPage(driver);
            cartPage.GoToCart();
            cartPage.Checkout();

            var checkoutPage = new CheckoutPage(driver);
            checkoutPage.EnterFirstName("John");
            checkoutPage.EnterLastName("Doe");
            checkoutPage.EnterPostalCode("12345");
            checkoutPage.ClickContinue();

            // Assert that the user is redirected to the next step in the checkout process
            Assert.That(driver.Url.Contains("checkout-step-two.html"), Is.True, "The user was not redirected to the next step in the checkout process.");
        }

        [Test]
        public void TestCompleteOrder()
        {
            driver.Navigate().GoToUrl(BaseUrl);
            var loginPage = new LoginPage(driver);
            loginPage.Login("standard_user", "secret_sauce");

            var inventoryPage = new InventoryPage(driver);
            inventoryPage.IsPageLoaded();

            inventoryPage.AddToCartByName("Sauce Labs Backpack");
            var cartPage = new CartPage(driver);
            cartPage.GoToCart();
            cartPage.Checkout();

            var checkoutPage = new CheckoutPage(driver);
            checkoutPage.EnterFirstName("John");
            checkoutPage.EnterLastName("Doe");
            checkoutPage.EnterPostalCode("12345");
            checkoutPage.ClickContinue();

            // Click the "Finish" button
            checkoutPage.ClickFinish();

            // Assert that the user is redirected to the checkout complete page
            Assert.That(driver.Url.Contains("checkout-complete.html"), Is.True, "The user was not redirected to the checkout complete page.");

            // Assert that the order completion message is displayed
            Assert.That(checkoutPage.IsCheckoutComplete(), Is.True, "The order completion message was not displayed.");
        }
    }
}


