using Microsoft.AspNetCore.Mvc;
using northwind_app.Models;
using System.Diagnostics;

namespace northwind_app.Controllers
{
    public class HomeController : Controller
    {
        WeatherClient _weatherClient;
        public HomeController(WeatherClient weatherClient)
        {
            _weatherClient = weatherClient;
        }
        public async Task<IActionResult> Index()
        {
            var Forecasts = await _weatherClient.GetWeatherAsync();

            return View(Forecasts);

        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
