namespace MvcRocks.Controllers;

public class ProcessController : Controller
{
    public IActionResult Index()
    {
        ViewBag.Procs = Process.GetProcesses();
        return View();
    }

    public IActionResult Details(int id)
    {
        ViewData["Proc"] = Process.GetProcessById(id);
        return View();
    }

    public IActionResult IndexConcrete()
    {
        return View(Process.GetProcesses());
    }

    public IActionResult DetailsConcrete(int id)
    {
        return View(Process.GetProcessById(id));
    }
}
