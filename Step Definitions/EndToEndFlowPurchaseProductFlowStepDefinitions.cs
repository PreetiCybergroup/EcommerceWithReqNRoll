using AngleSharp;
using Microsoft.Extensions.Configuration;
using NUnit.Framework;
using OpenQA.Selenium;
using Reqnroll;
using SpecflowDemo.Models;
using SpecflowDemo.Page_Objects;
using SpecflowDemo.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using IConfiguration = Microsoft.Extensions.Configuration.IConfiguration;


namespace SpecflowDemo
{
    [Binding]
    public class EndToEndFlowPurchaseProductFlowStepDefinitions
    {
        private readonly DriverContext _driverContext;
        private readonly IConfiguration _configuration;
        

        public EndToEndFlowPurchaseProductFlowStepDefinitions(DriverContext driverContext, IConfiguration configuration)
        {
            _driverContext = driverContext;
            _configuration = configuration;
        }
        [Given("I launch the application")]
        public void GivenILaunchTheApplication()
        {
            try
            {
                _driverContext.Driver.Navigate().GoToUrl("https://rahulshettyacademy.com/loginpagePractise/");
                Console.WriteLine("URL loaded successfully: " + _driverContext.Driver.Title);
            }
            catch (WebDriverException ex)
            {
                Console.WriteLine("ERROR: Unable to load URL. Message: " + ex.Message);
                throw;
            }

        }

        [When("I login with username {string} and password {string}")]
        public void WhenILoginWithUsernameAndPassword(string rahulshettyacademy, string learning)
        {
            string username = _configuration["credentials:username"];
            string password = _configuration["credentials:password"];
            LoginPage _loginPage = new LoginPage(_driverContext.Driver);
            _loginPage.Login(username, password);
        }

        [When("I add the products to the cart and proceed to checkout")]
        public void WhenIAddTheProductsToTheCartAndProceedToCheckout()
        {
            IList<string> _productList = TestDataLoader.LoadJson("Products.json");
            //_productList = TestDataLoader.LoadJson<string>("Products.json").ToList();
            //_products.
            ProductPage productPage = new ProductPage(_driverContext.Driver);
            productPage.GoToCartPage(_productList);
        }


        
        [Then("the cart should contain:")]
        public void ThenTheCartShouldContain(DataTable dataTable)
        {
            var expectedProducts = dataTable.Rows.Select(r => r["productName"]).ToArray();
           // var actualProducts = checkoutPage.GetCheckedOutProducts();

            ///string[] expectedProducts = [];
            CheckoutPage _checkOutPage = new CheckoutPage(_driverContext.Driver);
            string[] actualProducts = _checkOutPage.getCheckedOutProducts();

            Assert.That(actualProducts, Is.EqualTo(expectedProducts));

            _checkOutPage.tapCheckOutButton();
        }

        [Then("I complete the purchase with country {string}")]
        public void ThenICompleteThePurchaseWithCountry(string india)
        {
            PurchasePage purchasePage = new PurchasePage(_driverContext.Driver);
            purchasePage.completePurchase(india);
        }

        [Then("the success message should contain {string}")]
        public void ThenTheSuccessMessageShouldContain(string success)
        {
            Assert.That("Success", Is.EqualTo(success));
        }
    }
}
