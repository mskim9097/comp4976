using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SeedIdentity.Pages;

[Authorize(Roles = "Admin, Member")]
public class IndexModel : PageModel
{
    public void OnGet()
    {

    }
}
