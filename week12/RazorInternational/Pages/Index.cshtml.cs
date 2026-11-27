using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Localization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorInternational.Pages;

public class IndexModel : PageModel
{
    private readonly IStringLocalizer<IndexModel> _localizer;
    private readonly IHtmlLocalizer<IndexModel> _htmlLocalizer;
    private readonly ILogger<IndexModel> _logger;

    public IndexModel(ILogger<IndexModel> logger,
        IStringLocalizer<IndexModel> localizer,
        IHtmlLocalizer<IndexModel> htmlLocalizer)
    {
        _logger = logger;
        _localizer = localizer;
        _htmlLocalizer = htmlLocalizer;
    }

    public void OnGet()
    {
        ViewData["Message"] = _localizer["Message"];
    }

    public IActionResult OnPost(string culture, string returnUrl)
    {
        Response.Cookies.Append(
         CookieRequestCultureProvider.DefaultCookieName,
         CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
         new CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1) }
        );

        return LocalRedirect(returnUrl);
    }


}
