using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Diagnostics;

namespace RazorRocks.Pages;

public class ProcessModel : PageModel
{
    public void OnGet()
    {
        ViewData["Procs"] = Process.GetProcesses();
    }
}

