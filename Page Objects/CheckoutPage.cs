using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SpecflowDemo.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpecflowDemo.Page_Objects
{
    public class CheckoutPage
    {
        private readonly IWebDriver driver;
        WebDriverWait wait;
        public CheckoutPage(IWebDriver driver)
        {
            this.driver = driver;
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
        }

        private IWebElement continueShoppingBtnText => wait.Until(driver => driver.FindElement(By.XPath("//button[@class='btn btn-default']")));

        public string getContinueShoppingBtnText()
        {
            return continueShoppingBtnText.Text;
        }

        private IList<IWebElement> checkoutProducts => driver.FindElements(By.CssSelector("h4.media-heading a"));

        public string[] getCheckedOutProducts()
        {
            string[] actualProducts = new string[2];


            for (int i = 0; i < checkoutProducts.Count; i++)
            {
                actualProducts[i] = checkoutProducts[i].Text;

            }

            return actualProducts;
        }

        //.Click();

        private IWebElement checkOutButton => driver.FindElement(By.CssSelector(".btn-success"));

        public void tapCheckOutButton()
        {
            checkOutButton.Click();
        }


    }
}
