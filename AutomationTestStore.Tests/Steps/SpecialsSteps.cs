using System.Globalization;
using AutomationTestStore.Tests.Core;
using AutomationTestStore.Tests.Pages;
using FluentAssertions;
using FluentAssertions.Execution;
using Reqnroll;
using Serilog;

namespace AutomationTestStore.Tests.Steps;

[Binding]
public sealed class SpecialsSteps
{
    private readonly SpecialsPage specialsPage;

    public SpecialsSteps(ILogger log) => specialsPage = new SpecialsPage(DriverManager.Instance.Driver, log);

    [Then("every product on the Specials page has a discount")]
    public void ThenEveryProductOnTheSpecialsPageHasADiscount()
    {
        specialsPage.IsOpened.Should().BeTrue("the Specials link should open the special offers page");
        var products = specialsPage.GetAllProducts();

        using var scope = new AssertionScope();
        foreach (var product in products)
        {
            product.OldPrice.Should().NotBeEmpty("'{0}' should show its original price", product.Name);
            product.NewPrice.Should().NotBeEmpty("'{0}' should show its discounted price", product.Name);
            if (product.OldPrice.Length > 0 && product.NewPrice.Length > 0)
            {
                ParsePrice(product.NewPrice).Should().BeLessThan(ParsePrice(product.OldPrice),
                    "'{0}' should be cheaper than its original price", product.Name);
            }
        }
    }

    private static decimal ParsePrice(string price) =>
        decimal.Parse(new string(price.Where(c => char.IsDigit(c) || c == '.').ToArray()), CultureInfo.InvariantCulture);
}
