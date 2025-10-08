using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CarbonCreditMarketplace.Razors.DuyNP.Pages.Authentication
{
    public class LogoutModel : PageModel
    {
        public async Task<IActionResult> OnGet()
        {
            // Xóa cookie auth
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            // Xóa session (an toàn, không l?i)
            if (HttpContext.Session != null)
            {
                HttpContext.Session.Clear();
            }

            return RedirectToPage("/Account/Login");
        }
    }
}