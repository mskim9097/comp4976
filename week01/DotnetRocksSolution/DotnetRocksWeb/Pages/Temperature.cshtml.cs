using DotnetRocksLibrary;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DotnetRocksWeb.Pages;

public class TemperatureModel : PageModel
{
    [BindProperty]
    public double Value { get; set; }

    [BindProperty]
    public string Direction { get; set; } = "CtoF";

    public double? Result { get; private set; }

    public void OnGet()
    {
    }

    public void OnPost()
    {
        Result = Direction == "FtoC"
            ? TemperatureConverter.FahrenheitToCelsius(Value)
            : TemperatureConverter.CelsiusToFahrenheit(Value);
    }
}
