using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SeedIdentity.Pages;

[Authorize(Roles = "Admin")]
public class PrivacyModel : PageModel
{
    public void OnGet()
    {
    }
}

