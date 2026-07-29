using Microsoft.Playwright;
using VyneSDETTakeHome.TestMethods;

namespace VyneSDETTakeHome.TestHelpers
{
   public class SauceLogin : BaseTest
   {

      public class LoginPage
      {
         private readonly IPage _page;

         // Locators using resilient data-test attributes
         private ILocator UsernameInput => _page.Locator("[data-test='username']");
         private ILocator PasswordInput => _page.Locator("[data-test='password']");
         private ILocator LoginButton => _page.Locator("[data-test='login-button']");
         private ILocator ErrorMessage => _page.Locator("[data-test='error']");

         public LoginPage(IPage page)
         {
            _page = page;
         }

         public async Task NavigateToAsync(string url)
         {
            await _page.GotoAsync(url);
         }

         public async Task LoginAsync(string username, string password)
         {
            await UsernameInput.FillAsync(username);
            await PasswordInput.FillAsync(password);
            await LoginButton.ClickAsync();
         }

         public async Task<string> GetErrorMessageTextAsync()
         {
            return await ErrorMessage.TextContentAsync() ?? string.Empty;
         }

         public async Task<bool> IsLoginFormDisplayedAsync()
         {
            return await LoginButton.IsVisibleAsync();
         }

      }

   }
}
