using Microsoft.Playwright;

namespace VyneSDETTakeHome.TestHelpers
{
   public class CartPage
   {
      private readonly IPage _page;

      public CartPage(IPage page) => _page = page;

      public async Task<bool> IsItemInCartAsync(string itemName)
      {
         return await _page.Locator($"[data-test=\"inventory-item-name\"]:has-text(\"{itemName}\")").IsVisibleAsync();
      }

      public async Task ClickCheckoutAsync()
      {
         await _page.Locator("[data-test=\"checkout\"]").ClickAsync();
      }
   }

   public class CheckoutStepOnePage
   {
      private readonly IPage _page;

      public CheckoutStepOnePage(IPage page) => _page = page;

      public async Task FillCustomerInfoAndContinueAsync(string firstName, string lastName, string zipCode)
      {
         await _page.Locator("[data-test=\"firstName\"]").FillAsync(firstName);
         await _page.Locator("[data-test=\"lastName\"]").FillAsync(lastName);
         await _page.Locator("[data-test=\"postalCode\"]").FillAsync(zipCode);
         await _page.Locator("[data-test=\"continue\"]").ClickAsync();
      }
   }

   public class CheckoutStepTwoPage
   {
      private readonly IPage _page;

      public CheckoutStepTwoPage(IPage page) => _page = page;

      public async Task<bool> IsItemTotalDisplayedAsync()
      {
         return await _page.Locator("[data-test=\"subtotal-label\"]").IsVisibleAsync();
      }

      public async Task ClickFinishAsync()
      {
         await _page.Locator("[data-test=\"finish\"]").ClickAsync();
      }
   }

   public class CheckoutCompletePage
   {
      private readonly IPage _page;

      public CheckoutCompletePage(IPage page) => _page = page;

      public async Task<string> GetCompleteHeaderAsync()
      {
         return await _page.Locator("[data-test=\"complete-header\"]").TextContentAsync() ?? string.Empty;
      }
   }

}
