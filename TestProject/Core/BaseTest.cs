using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestProject.Core
{
    public abstract class BaseTest
    {
        protected IWebDriver driver;


        [SetUp]
        public void Setup()
        {
            var options = new ChromeOptions();

            options.AddArgument("--guest");
            options.AddArgument("--disable-save-password-bubble");
            options.AddUserProfilePreference("profile.password_manager_enabled", false);
            options.AddUserProfilePreference("credentials_enable_service", false);
            options.AddArgument("--headless=new");
            options.AddArgument("--no-sandbox");
            options.AddArgument("--disable-dev-shm-usage");

            driver = new ChromeDriver(options);

            driver.Manage().Window.Size = new System.Drawing.Size(1920, 1080);
        }

        [TearDown]
        public void TearDown()
        {
            driver.Dispose();
            driver.Quit();
        }
    }
}


