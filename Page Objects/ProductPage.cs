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
    public class ProductPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;
        public ProductPage(IWebDriver driver)
        {
            this.driver = driver;
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
        }

        private IWebElement checkOutButton => wait.Until(driver =>
        {
            var element = driver.FindElement(By.XPath("//a[contains(text(), 'Checkout')]"));
            return element.Displayed && element.Enabled ? element : null;
        });

        private IList<IWebElement> productList => wait.Until(driver => driver.FindElements(By.CssSelector("div[class='card h-100']")));

        private IWebElement product => driver.FindElement(By.CssSelector(".card-title a"));
            
        private IWebElement addToCartButton => driver.FindElement(By.CssSelector(".card-footer button"));

        public void GoToCartPage(IList<string> expectedProducts)
        {
            foreach (IWebElement item in productList)
            {
                if (expectedProducts.Contains(item.FindElement(By.CssSelector(".card-title a")).Text))
                {
                    item.FindElement(By.CssSelector(".card-footer button")).Click();
                }
            }

            checkOutButton.Click();

        }


    }
}


    