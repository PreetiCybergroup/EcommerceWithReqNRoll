using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpecflowDemo.Page_Objects
{
    public class PurchasePage
    {
        IWebDriver driver;
        WebDriverWait wait;
        public PurchasePage(IWebDriver driver)
        {
            this.driver = driver;
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));

        }

        private IWebElement dropDownText => driver.FindElement(By.CssSelector("#country"));

        private IList<IWebElement> dropDownList => wait.Until(driver => driver.FindElements(By.XPath("//div[@class='suggestions']/descendant::a")));

        public void selectOptionInDropDown(string option)
        {
            dropDownText.SendKeys(option);
            foreach (IWebElement options in dropDownList)
            {
                if (options.Text == "India")
                {
                    options.Click();
                }
            }
        }

        private IWebElement termsCheckBox => driver.FindElement(By.CssSelector("label[for='checkbox2']"));

        private IWebElement purchaseButton => wait.Until(driver => {
            var element = driver.FindElement(By.XPath("//input[@value='Purchase']"));
            return element.Displayed && element.Enabled ? element : null;
        });

        public void completePurchase(string option)
        {
            selectOptionInDropDown(option);
            termsCheckBox.Click();
            purchaseButton.Click();
        }

        private IWebElement successMessage => driver.FindElement(By.CssSelector(".alert-dismissible strong"));

        public string getSuccessMessage()
        {
            return successMessage.Text;
        }

        private IWebElement closeButton => driver.FindElement(By.CssSelector(".alert-dismissible a"));

        public void tapCloseButton()
        {
            closeButton.Click();
        }


    }
}
