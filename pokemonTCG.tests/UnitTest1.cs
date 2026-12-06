using Microsoft.Playwright;
using NUnit.Framework;

namespace pokemonTCG.tests;

[TestFixture]
public class PokedexE2ETests
{

    private const string BaseUrl = "http://localhost:5000";

    private IPlaywright _playwright = null!;
    private IBrowser _browser = null!;
    private IPage _page = null!;

    [SetUp]
    public async Task Setup()
    {
        _playwright = await Playwright.CreateAsync();

        // Headless = false forces the real browser window to pop open on your screen!
        // SlowMo = 600 slows down clicks by 0.6 seconds so you can watch it happen
        _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = false,
            SlowMo = 600
        });

        var context = await _browser.NewContextAsync(new BrowserNewContextOptions
        {
            IgnoreHTTPSErrors = true
        });

        _page = await context.NewPageAsync();
    }

    [TearDown]
    public async Task Teardown()
    {
        await _browser.CloseAsync();
        _playwright.Dispose();
    }

    [Test]  // test to search for a certain card
    public async Task SearchForCharizard_DisplaysCharizardCards()
    {
        await _page.GotoAsync(BaseUrl);

        var searchInput = _page.Locator("input[placeholder*='Search card name']");
        await searchInput.FillAsync("Charizard");
        await _page.GetByRole(AriaRole.Button, new() { Name = "Search Cards" }).ClickAsync();

        var firstCardTitle = _page.Locator(".card-title", new() { HasTextString = "Charizard" }).First;
        await Assertions.Expect(firstCardTitle).ToBeVisibleAsync(new() { Timeout = 10000 });
    }

    [Test]  // tests if next page works
    public async Task Pagination_NextButton_AdvancesToPage2()
    {
        await _page.GotoAsync(BaseUrl);

        var searchInput = _page.Locator("input[placeholder*='Search card name']");
        await searchInput.FillAsync("");
        await _page.GetByRole(AriaRole.Button, new() { Name = "Search Cards" }).ClickAsync();

        var nextButton = _page.GetByRole(AriaRole.Button, new() { Name = "Next" });
        await Assertions.Expect(nextButton).ToBeVisibleAsync(new() { Timeout = 10000 });
        await nextButton.ClickAsync();

        await Assertions.Expect(_page.GetByText("Page 2 of")).ToBeVisibleAsync();
    }

    [Test]  // tests looking at detail
    public async Task ClickingCard_OpensDetailModal()
    {
        await _page.GotoAsync(BaseUrl);

        var firstCard = _page.Locator(".card").First;
        await Assertions.Expect(firstCard).ToBeVisibleAsync(new() { Timeout = 10000 });
        await firstCard.ClickAsync();

        var closeButton = _page.GetByRole(AriaRole.Button, new() { Name = "Close" }).First;
        await Assertions.Expect(closeButton).ToBeVisibleAsync(new() { Timeout = 10000 });
    }
}
