Feature: UC-1 Account registration
  As a new customer
  I want to create an account
  So that I am logged in under that account

  Scenario Outline: New customer creates an account and is logged in
    Given the store home page is opened
    When I open the "Login or register" page from the header
    And I continue as a new customer
    And I register with the "<user>" test data
    Then the account is created
    When I continue to my account
    Then the "My Account" page is displayed and contains my username
    And the page header contains "Welcome back" with my name

    Examples:
      | browser | user          |
      | Chrome  | ukCustomer    |
      | Firefox | ukCustomer    |
      | Chrome  | spainCustomer |
      | Firefox | spainCustomer |
