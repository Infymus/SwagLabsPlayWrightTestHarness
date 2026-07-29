using Microsoft.VisualStudio.TestPlatform.ObjectModel;
using NUnit.Framework;
using VyneSDETTakeHome.TestHelpers;
using VyneSDETTakeHome.TestMethods;
using static VyneSDETTakeHome.TestHelpers.SauceLogin;

namespace VyneSDETTakeHome.TestCases
{
   /// <summary>
   /// This tests the UI webpage using Playwright against saucedemo.com
   /// </summary>
   /// 
   [TestFixture]
   public class SauceDemo : BaseTest
   {
      [TestCase("P1_SuccessfulLogin_LoadsInventoryPage")]
      public async Task P1_SuccessfulLogin_LoadsInventoryPage(string testName)
      {
         DebugOutputSep();
         DebugOutput($"inTestCaseID = {testName}");
         DebugOutputSep();

         // 1. Navigate to SauceDemo Base URL using InitialUrl/SauceDemoBaseUrl
         string targetUrl = InitialUrl;
         var loginPage = new LoginPage(Page);
         await loginPage.NavigateToAsync(targetUrl);

         // 2 & 3 & 4. Enter StandardUser credentials and click Login button
         await loginPage.LoginAsync(StandardUser ?? "standard_user", LoginPassword ?? "secret_sauce");

         // 5. Initialize InventoryPage Object Model
         var inventoryPage = new InventoryPage(Page);

         // 6. Assert that the "Products" header or inventory container is displayed
         bool isContainerDisplayed = await inventoryPage.IsInventoryContainerDisplayedAsync();
         Assert.That(isContainerDisplayed, Is.True, "Expected inventory container to be displayed after login.");

         string titleText = await inventoryPage.GetPageTitleTextAsync();
         Assert.That(titleText, Is.EqualTo("Products"), "Expected header title to be 'Products'.");

         // 7. Assert that the browser URL contains "/inventory.html"
         Assert.That(Page.Url, Does.Contain("/inventory.html"), "Expected URL to contain '/inventory.html'.");

         // Test Finished, Write out Debug Log
         DebugOutput($"**** TEST PASSED");
      }

      [TestCase("P1_EndToEndCheckout_CompletesOrderSuccessfully")]
      public async Task P1_EndToEndCheckout_CompletesOrderSuccessfully(string testName)
      {
         DebugOutputSep();
         DebugOutput($"inTestCaseID = {testName}");
         DebugOutputSep();

         string targetUrl = SauceDemoBaseUrl;
         string selectedItemName = "Sauce Labs Backpack";

         // 1. Log in with StandardUser credentials.
         var loginPage = new LoginPage(Page);
         await loginPage.NavigateToAsync(targetUrl);
         await loginPage.LoginAsync(StandardUser ?? "standard_user", LoginPassword ?? "secret_sauce");

         // 2. From the Inventory Page, select and add an item ("Sauce Labs Backpack") to the cart.
         var inventoryPage = new InventoryPage(Page);
         await inventoryPage.AddBackpackToCartAsync();

         // 3. Assert that the shopping cart badge updates to "1".
         string cartBadgeCount = await inventoryPage.GetCartBadgeCountAsync();
         Assert.That(cartBadgeCount, Is.EqualTo("1"), "Expected shopping cart badge count to be '1'.");
         DebugOutput($"Cart Badge Count Verified: {cartBadgeCount}");

         // 4. Click the shopping cart link to navigate to CartPage.
         await inventoryPage.ClickCartAsync();
         var cartPage = new CartPage(Page);

         // 5. Assert that the selected item appears in the cart item list.
         bool isItemInCart = await cartPage.IsItemInCartAsync(selectedItemName);
         Assert.That(isItemInCart, Is.True, $"Expected '{selectedItemName}' to be visible in the cart.");
         DebugOutput($"Cart Item Verified: {selectedItemName}");

         // 6. Click the "Checkout" button to navigate to CheckoutStepOne.
         await cartPage.ClickCheckoutAsync();
         var checkoutStepOne = new CheckoutStepOnePage(Page);

         // 7. Fill in First Name, Last Name, and Postal Code, then click "Continue".
         await checkoutStepOne.FillCustomerInfoAndContinueAsync("John", "Doe", "84095");
         var checkoutStepTwo = new CheckoutStepTwoPage(Page);

         // 8. On CheckoutStepTwo, verify item total and click "Finish".
         bool isTotalDisplayed = await checkoutStepTwo.IsItemTotalDisplayedAsync();
         Assert.That(isTotalDisplayed, Is.True, "Expected item subtotal to be displayed on Checkout Step Two.");
         await checkoutStepTwo.ClickFinishAsync();

         // 9. Assert that the Checkout Complete page displays "Thank you for your order!".
         var checkoutComplete = new CheckoutCompletePage(Page);
         string completeHeader = await checkoutComplete.GetCompleteHeaderAsync();
         Assert.That(completeHeader, Is.EqualTo("Thank you for your order!"), "Expected confirmation message header.");

         DebugOutput($"Confirmation Header Verified: '{completeHeader}'");
         DebugOutput("**** TEST PASSED");
      }

      [TestCase("P2_LockedOutUser_DisplaysErrorMessage")]
      public async Task P2_LockedOutUser_DisplaysErrorMessage(string testName)
      {
         DebugOutputSep();
         DebugOutput($"inTestCaseID = {testName}");
         DebugOutputSep();

         // 1. Navigate to SauceDemo Base URL.
         string targetUrl = SauceDemoBaseUrl;
         var loginPage = new LoginPage(Page);
         await loginPage.NavigateToAsync(targetUrl);

         // 2 & 3. Enter LockedOutUser credentials ("locked_out_user" and "secret_sauce") and click Login.
         string lockedUser = LockedOutUser ?? "locked_out_user";
         string password = LoginPassword ?? "secret_sauce";

         await loginPage.LoginAsync(lockedUser, password);
         DebugOutput($"Attempted login with user: '{lockedUser}'");

         // 4. Assert that the login form remains visible (login did not proceed).
         bool isLoginFormVisible = await loginPage.IsLoginFormDisplayedAsync();
         Assert.That(isLoginFormVisible, Is.True, "Expected login form to remain visible after failed login attempt.");
         DebugOutput("Verified login form is still displayed.");

         // 5. Assert that the error message container displays text containing "Epic sadface: Sorry, this user has been locked out.".
         string expectedErrorMessage = "Epic sadface: Sorry, this user has been locked out.";
         string actualErrorMessage = await loginPage.GetErrorMessageTextAsync();

         Assert.That(actualErrorMessage, Does.Contain(expectedErrorMessage), $"Expected error message to contain: '{expectedErrorMessage}'");
         DebugOutput($"Verified Error Message Displayed: '{actualErrorMessage}'");

         DebugOutput("**** TEST PASSED");
      }


      [TestCase("P2_RemoveItemFromCart_UpdatesCartBadge")]
      public async Task P2_RemoveItemFromCart_UpdatesCartBadge(string testName)
      {
         DebugOutputSep();
         DebugOutput($"inTestCaseID = {testName}");
         DebugOutputSep();

         // 1. Log in with StandardUser credentials.
         string targetUrl = SauceDemoBaseUrl;
         var loginPage = new LoginPage(Page);
         await loginPage.NavigateToAsync(targetUrl);
         await loginPage.LoginAsync(StandardUser ?? "standard_user", LoginPassword ?? "secret_sauce");

         var inventoryPage = new InventoryPage(Page);

         // 2. Add an item to the cart from the Inventory page.
         await inventoryPage.AddBackpackToCartAsync();
         string badgeCountAfterAdd = await inventoryPage.GetCartBadgeCountAsync();
         Assert.That(badgeCountAfterAdd, Is.EqualTo("1"), "Expected shopping cart badge to show '1' after adding item.");
         DebugOutput($"Item added. Cart badge count: {badgeCountAfterAdd}");

         // 3. Click "Remove" for that item.
         await inventoryPage.RemoveBackpackFromCartAsync();
         DebugOutput("Clicked 'Remove' button for Sauce Labs Backpack.");

         // 4. Assert that the item button text reverts back to "Add to cart".
         string buttonText = await inventoryPage.GetBackpackButtonTextAsync();
         Assert.That(buttonText, Is.EqualTo("Add to cart"), "Expected item button text to revert back to 'Add to cart'.");
         DebugOutput($"Verified item button text: '{buttonText}'");

         // 5. Assert that the shopping cart badge is no longer displayed (count is 0).
         bool isBadgeVisible = await inventoryPage.IsCartBadgeDisplayedAsync();
         Assert.That(isBadgeVisible, Is.False, "Expected shopping cart badge to no longer be displayed after removing all items.");
         DebugOutput("Verified shopping cart badge is hidden.");

         DebugOutput("**** TEST PASSED");
      }

      [TestCase("P3_ProblemUser_DetectsBrokenImagesOnInventoryPage")]
      public async Task P3_ProblemUser_DetectsBrokenImagesOnInventoryPage(string testName)
      {
         DebugOutputSep();
         DebugOutput($"inTestCaseID = {testName}");
         DebugOutputSep();

         // 1. Navigate to SauceDemo Base URL.
         string targetUrl = SauceDemoBaseUrl;
         var loginPage = new LoginPage(Page);
         await loginPage.NavigateToAsync(targetUrl);

         // 2 & 3. Enter ProblemUser credentials ("problem_user" and "secret_sauce") and click Login.
         string user = ProblemUser ?? "problem_user";
         string password = LoginPassword ?? "secret_sauce";

         await loginPage.LoginAsync(user, password);
         DebugOutput($"Logged in with problem user: '{user}'");

         // 4. Inspect the item image source URLs on the Inventory page.
         var inventoryPage = new InventoryPage(Page);
         List<string> imageSources = await inventoryPage.GetInventoryImageSourcesAsync();

         Assert.That(imageSources, Is.Not.Empty, "Expected to find inventory item images on the page.");
         DebugOutput($"Found {imageSources.Count} item images on the Inventory Page.");

         // 5. Assert that image sources are broken or point to incorrect assets (e.g., "sl-404").
         int brokenImageCount = imageSources.Count(src => src.Contains("sl-404"));

         DebugOutput($"Detected {brokenImageCount} broken images containing 'sl-404'.");

         Assert.That(brokenImageCount, Is.GreaterThan(0), "Expected problem_user session to display broken 'sl-404' image sources.");

         DebugOutput("**** TEST PASSED");
      }
   }
}
