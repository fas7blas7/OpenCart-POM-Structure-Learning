
using TestProject.Core;
using TestProject.Pages;

namespace TestProject.Tests
{
    public class LoginTests : BaseTest
    {
        private const string BaseUrl = "https://www.saucedemo.com/";

        [Test]
        public void ValidUserLogin()
        {

            driver.Navigate().GoToUrl(BaseUrl);
            var loginPage = new LoginPage(driver);

            loginPage.Login("standard_user", "secret_sauce");

            Assert.That(driver.Url, Is.EqualTo("https://www.saucedemo.com/inventory.html"));
        }

        [Test]
        public void InvalidLogin()
        {
            driver.Navigate().GoToUrl(BaseUrl);
            var loginPage = new LoginPage(driver);

            loginPage.Login("wrong_username", "wrong_pass");

            Assert.That(loginPage.GetErrorMessage(),
                Is.EqualTo("Epic sadface: Username and password do not match any user in this service"));
        }
    }
}