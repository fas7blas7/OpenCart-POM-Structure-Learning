using OpenQA.Selenium;
using TestProject.Core;

namespace TestProject.Pages
{

    public class CartPage : BasePage
    {
        private readonly By cartButton = By.ClassName("shopping_cart_link");
        private readonly By cartList = By.CssSelector(".cart_item");
        private readonly By removeButtonOfProductWithName = By.Id("remove-sauce-labs-backpack");
        private readonly By continueShoppingButton = By.Id("continue-shopping");
        private readonly By checkoutButton = By.Id("checkout");

        public CartPage(IWebDriver driver) : base(driver)
        {
        }

        public void GoToCart()
        {
            Click(cartButton);
        }        

        public bool IsCartEmpty()
        {
            return !FindElements(cartList).Any();
        }

        public void RemoveItem()
        {
            
            Click(removeButtonOfProductWithName);
        }

        public void ContinueShopping()
        {
            Click(continueShoppingButton);
        }

        public void Checkout()
        {
            Click(checkoutButton);
        }


    }
}
