using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RandevuSistemi.Pages.Klinik;

// Header'dan tek tıkla çıkış yapabilmek için ayrı, basit bir sayfa.
// Panel.cshtml'deki POST formuna göre buradan her sayfadan linklenebiliyor.
public class CikisYapModel : PageModel
{
    public async Task<IActionResult> OnGetAsync()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToPage("/Index");
    }
}
