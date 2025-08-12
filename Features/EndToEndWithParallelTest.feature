Feature: EndToEndWithParallelTest

This feature tests the login, product selection, cart verification, and purchase process.

@Regression
Scenario Outline: Complete product purchase flow with valid and invalid credentials
Given I launch the application
When I login with username "<username>" and password "<password>"
And I add the products to the cart and proceed to checkout
Then the cart should contain:
    |  productName |
    | iphone X    |
    | Blackberry  |
And I complete the purchase with country "<country>"
Then the success message should contain "<message>"
