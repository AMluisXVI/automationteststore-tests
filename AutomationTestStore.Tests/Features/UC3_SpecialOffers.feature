Feature: UC-3 Special offers
  As a shopper
  I want the Specials page to list only discounted products
  So that I can trust the offers I see

  Scenario Outline: Every product on the Specials page has a discount
    Given the store home page is opened
    When I open the "Specials" page from the header
    Then every product on the Specials page has a discount

    Examples:
      | browser |
      | Chrome  |
      | Firefox |
