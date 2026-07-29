using Microsoft.Playwright;

namespace VyneSDETTakeHome.TestHelpers
{
   public class InventoryPage
   {
      private readonly IPage _page;

      // Locators
      private ILocator PageTitle => _page.Locator(".title");
      private ILocator InventoryContainer => _page.Locator("#inventory_container").First;
      private ILocator AddBackpackButton => _page.Locator("[data-test=\"add-to-cart-sauce-labs-backpack\"]");
      private ILocator RemoveBackpackButton => _page.Locator("[data-test=\"remove-sauce-labs-backpack\"]");
      private ILocator CartBadge => _page.Locator("[data-test=\"shopping-cart-badge\"]");
      private ILocator CartLink => _page.Locator("[data-test=\"shopping-cart-link\"]");
      private ILocator ItemImages => _page.Locator(".inventory_item_img img");

      public InventoryPage(IPage page)
      {
         _page = page;
      }

      public async Task<bool> IsInventoryContainerDisplayedAsync()
      {
         return await InventoryContainer.IsVisibleAsync();
      }

      public async Task<string> GetPageTitleTextAsync()
      {
         return await PageTitle.TextContentAsync() ?? string.Empty;
      }

      public async Task AddBackpackToCartAsync()
      {
         await AddBackpackButton.ClickAsync();
      }

      public async Task RemoveBackpackFromCartAsync()
      {
         await RemoveBackpackButton.ClickAsync();
      }

      public async Task<string> GetBackpackButtonTextAsync()
      {
         var button = _page.Locator("[data-test=\"add-to-cart-sauce-labs-backpack\"], [data-test=\"remove-sauce-labs-backpack\"]");
         return await button.TextContentAsync() ?? string.Empty;
      }

      public async Task<bool> IsCartBadgeDisplayedAsync()
      {
         return await CartBadge.IsVisibleAsync();
      }

      public async Task<string> GetCartBadgeCountAsync()
      {
         return await CartBadge.TextContentAsync() ?? string.Empty;
      }

      public async Task ClickCartAsync()
      {
         await CartLink.ClickAsync();
      }

      /// <summary>
      /// Retrieves all image src attributes for items on the inventory page.
      /// </summary>
      public async Task<List<string>> GetInventoryImageSourcesAsync()
      {
         var count = await ItemImages.CountAsync();
         var sources = new List<string>();

         for (int i = 0; i < count; i++)
         {
            string? src = await ItemImages.Nth(i).GetAttributeAsync("src");
            if (!string.IsNullOrEmpty(src))
            {
               sources.Add(src);
            }
         }

         return sources;
      }

   }
}