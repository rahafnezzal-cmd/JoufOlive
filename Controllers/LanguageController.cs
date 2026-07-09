using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;

namespace JoufOlive.Controllers
{
    public class LanguageController : Controller
    {
        public IActionResult SetLanguage(string culture, string? returnUrl = null)
        {
            Response.Cookies.Append(
                CookieRequestCultureProvider.DefaultCookieName,
                CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
                new CookieOptions
                {
                    Expires = DateTimeOffset.UtcNow.AddYears(1),
                    IsEssential = true
                });

            if (string.IsNullOrEmpty(returnUrl))
                returnUrl = "/";

            return LocalRedirect(returnUrl);
        }
    }
}