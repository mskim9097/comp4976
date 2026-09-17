using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Diagnostics;

namespace RazorRocks.Pages;

public class ProcessDetailModel : PageModel
{
    public void OnGet(int id)
    {
        ViewData["Proc"] = Process.GetProcessById(id);
    }
}

