using Microsoft.Playwright;
using NUnit.Framework;
using System;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace SnipeIT.Tests
{
    public class AssetCreationTests
    {
        private IBrowser _browser;
        private IBrowserContext _context;
        private IPage _page;
        private string _assetTag = string.Empty;

        [SetUp]
        public async Task SetupAsync()
        {
            var playwright = await Playwright.CreateAsync();
            _browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false
            });

            _context = await _browser.NewContextAsync();
            _page = await _context.NewPageAsync();

            // Login to Snipe-IT
            await _page.GotoAsync("https://demo.snipeitapp.com/login");
            await _page.FillAsync("input[name='username']", "admin");
            await _page.FillAsync("input[name='password']", "password");
            await _page.ClickAsync("button[type='submit']");
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            TestContext.Out.WriteLine($"Logged in successfully");

        }

        [TearDown]
        public async Task TearDownAsync()
        {
            await _context.CloseAsync();
            await _browser.CloseAsync();
        }

        [Test]
        public async Task CreateMacbookAssetAndVerifyAsync()
        {
            // Navigate to the Create Asset page
            await _page.GotoAsync("https://demo.snipeitapp.com/hardware/create");
            await _page.WaitForSelectorAsync("form", new PageWaitForSelectorOptions { Timeout = 60000 });

            // --- Select Model ---
            await _page.ClickAsync("label:has-text('Model') >> xpath=.. >> span.select2-selection");
            await _page.FillAsync("input.select2-search__field", "MacBook Pro 13");
            await _page.ClickAsync("li.select2-results__option:first-child");

            // --- Select Status ---
            await _page.ClickAsync("label:has-text('Status') >> xpath=.. >> span.select2-selection");
            await _page.FillAsync("input.select2-search__field", "Ready to Deploy");
            await _page.ClickAsync("li.select2-results__option:first-child");

            // --- Select Random User for Checkout ---
            await _page.ClickAsync("label:has-text('Checkout to') >> xpath=.. >> span.select2-selection");
            await _page.FillAsync("input.select2-search__field", "a");
            await _page.ClickAsync("li.select2-results__option:first-child");

            // Capture the generated Asset Tag
            var assetTagInput = _page.Locator("input#asset_tag");
            await assetTagInput.WaitForAsync(new() { State = WaitForSelectorState.Attached });
            _assetTag = await assetTagInput.InputValueAsync();
            Assert.That(!string.IsNullOrEmpty(_assetTag), "Asset tag was not generated.");
            TestContext.Out.WriteLine($"Captured Asset Tag: {_assetTag}");

            // Save the asset
            await _page.ClickAsync("button[type='submit'].btn-success");
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            TestContext.Out.WriteLine($"Created Asset successfully");


            // --- Search for the created asset ---
            await _page.GotoAsync("https://demo.snipeitapp.com/hardware");
            var searchBox = _page.Locator("input[type='search'], .search-field").First;
            await searchBox.WaitForAsync();
            await searchBox.FillAsync(_assetTag);
            await _page.Keyboard.PressAsync("Enter");

            var loadingIndicator = _page.Locator(".fixed-table-loading");
            if (await loadingIndicator.IsVisibleAsync())
                await loadingIndicator.WaitForAsync(new() { State = WaitForSelectorState.Hidden });

            var assetLink = _page.Locator("table").Locator($"text={_assetTag}").First;
            await assetLink.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 15000 });

            // Click the asset and verify Asset Tag in header
            await assetLink.ClickAsync();
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await Assertions.Expect(_page.Locator("h1")).ToContainTextAsync(_assetTag);

            // --- Navigate to Edit Page ---
            var editButton = _page.Locator("a[href$='/edit']").First;
            await editButton.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 20000 });
            await editButton.ClickAsync();
            await _page.WaitForURLAsync("**/edit");
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

            // --- Verify Model ---
            var modelField = _page.Locator("label:has-text('Model') >> xpath=.. >> .select2-selection__rendered");
            await Assertions.Expect(modelField).ToHaveTextAsync(
                new Regex("Macbook Pro 13", RegexOptions.IgnoreCase)
            );

            // --- Verify Status ---
            var statusField = _page.Locator("label:has-text('Status') >> xpath=.. >> .select2-selection__rendered");
            await Assertions.Expect(statusField).ToHaveTextAsync(
                new Regex("Ready to Deploy", RegexOptions.IgnoreCase)
            );

            TestContext.Out.WriteLine($"Successfully verified Model and Status for Asset: {_assetTag}");

            // --- Verify History Tab ---
            string viewUrl = _page.Url.Replace("/edit", "");
            await _page.GotoAsync(viewUrl);

            await _page.Locator("a[href*='#history']").ClickAsync();
            var historyPane = _page.Locator("#history");
            await historyPane.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 15000 });

            await Assertions.Expect(historyPane).ToContainTextAsync(_assetTag, new() { Timeout = 15000 });
            TestContext.Out.WriteLine($"History tab verified for Asset Tag: {_assetTag}");
        }
    }
}
