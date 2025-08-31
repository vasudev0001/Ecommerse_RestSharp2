Feature: Login Validation

A short summary of the feature

 Scenario Outline: Verify login functionality with various credentials
    Given I set the login API base URL to "https://rahulshettyacademy.com"
    And I prepare the login request with endpoint "/api/ecom/auth/login"
    And I use login credentials with userName "<userName>" and password "<password>"
    When I send the POST request to the application login
    Then the response status code should be <response>

Examples:
| userName           | password     | response |
| vasuK12@gmail.com  | vsK12345678@ | 200      |
| vasuK12 @gmail.com |              | 400      |
|                    |              | 400      |