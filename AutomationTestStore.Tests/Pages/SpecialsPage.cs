using OpenQA.Selenium;
using Serilog;

namespace AutomationTestStore.Tests.Pages;

public sealed record ProductPrice(string Name, string NewPrice, string OldPrice);

public sealed class SpecialsPage : BasePage
{
    private const string ProductCard = ".thumbnails.grid > div:not(.clearfix)";
    private const string ProductName = ".prdocutname";
    private const string NewPrice = ".pricenew";
    private const string OldPrice = ".priceold";
    private const string NextPageLink = "ul.pagination li:not(.disabled) a[href*='page=']";

    // If the store always showed ">", the loop would never end; fail with a clear message instead.
    private const int MaxPages = 50;

    public SpecialsPage(IWebDriver driver, ILogger log)
        : base(driver, log)
    {
    }

    public bool IsOpened => UrlContains("product/special");

    /// <summary>Collects products from every page of the pagination.</summary>
    public IReadOnlyList<ProductPrice> GetAllProducts()
    {
        var products = new List<ProductPrice>();
        for (var page = 1; page <= MaxPages; page++)
        {
            Find(ProductCard);
            var pageProducts = FindAll(ProductCard).Select(ReadProduct).ToList();
            Log.Information("Specials page {Page}: {Count} products", page, pageProducts.Count);
            products.AddRange(pageProducts);

            var next = FindAll(NextPageLink).FirstOrDefault(a => a.Text.Trim() == ">");
            if (next is null)
            {
                return products;
            }

            var firstCard = FindAll(ProductCard).First();
            next.Click();
            Wait.Until(_ => IsStale(firstCard));
        }

        throw new InvalidOperationException($"Specials still shows a next page after {MaxPages} pages; the pagination looks broken.");
    }

    private static ProductPrice ReadProduct(IWebElement card) =>
        new(
            card.FindElement(By.CssSelector(ProductName)).Text.Trim(),
            TextOrEmpty(card, NewPrice),
            TextOrEmpty(card, OldPrice));

    private static string TextOrEmpty(IWebElement card, string css) =>
        card.FindElements(By.CssSelector(css)).FirstOrDefault()?.Text.Trim() ?? string.Empty;
}
