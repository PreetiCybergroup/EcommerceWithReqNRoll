Feature: EndToEndTest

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
    And I complete the purchase with country "India"
    Then the success message should contain "Success"
    Examples: 
    | username           | password | product1 | product2   |
    | rahulshettyacademy | learning | iphone X | Blackberry |
    | rahulshettyacadem  | learning | iphone X | Blackberry |

