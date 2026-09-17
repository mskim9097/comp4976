using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Diagnostics;

namespace RazorRocks.Pages;

public class ProcessDetailBindModel : PageModel
{
    [BindProperty]
    public Process? MyProcess { get; set; }
    
    public void OnGet(int id)
    {
        MyProcess = Process.GetProcessById(id);
    }
}

