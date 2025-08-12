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
    public class LoginPage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait wait;
        public LoginPage(IWebDriver driver) 
        {
            _driver = driver;
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
        }

        private IWebElement Username => wait.Until(driver => driver.FindElement(By.XPath("//input[@name='username']")));

        private IWebElement Password => _driver.FindElement(By.Name("password"));

        private IWebElement terms => _driver.FindElement(By.Id("terms"));
        private IWebElement signInButton => wait.Until(driver =>
        {
            var element = driver.FindElement(By.CssSelector("input[id='signInBtn']"));
            return (element.Displayed && element.Enabled) ? element : null;
        });





        public void Login(string username, string password)
        {
            Username.SendKeys(username);
            Password.SendKeys(password);
            terms.Click();
            signInButton.Click();

        }



    }
}
