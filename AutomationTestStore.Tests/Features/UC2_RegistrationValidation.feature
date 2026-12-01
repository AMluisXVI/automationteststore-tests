Feature: UC-2 Registration form validation
  As a new customer
  I want to see a clear message when my login name has an invalid length
  So that I can fix it before registering

  Scenario Outline: Login name error is shown only for out-of-range lengths
    Given the store home page is opened
    When I open the "Login or register" page from the header
    And I continue as a new customer
    And I submit the registration form with all fields blank
    Then the login name length error is displayed
    When I enter a login name for the "<case>" length case and submit the form
    Then the login name length error is displayed only if that length is out of the valid range

    Examples:
      | browser | case      |
      | Chrome  | tooShort  |
      | Chrome  | minLength |
      | Chrome  | maxLength |
      | Chrome  | tooLong   |
      | Firefox | tooShort  |
      | Firefox | minLength |
      | Firefox | maxLength |
      | Firefox | tooLong   |
