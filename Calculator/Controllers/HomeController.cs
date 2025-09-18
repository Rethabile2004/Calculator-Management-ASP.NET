using System.Diagnostics;
using Calculator.Models;
using Microsoft.AspNetCore.Mvc;

namespace Calculator.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            //
            // Name            : HomeController(ILogger<HomeController> logger)
            // Purpose         : Initializes a new instance of the HomeController class
            // Reuse           : none
            // Input Parameters: ILogger<HomeController> logger - logging dependency
            // Output Type     : HomeController - new instance
            //
            _logger = logger;
        } // end constructor

        public IActionResult Index()
        {
            //
            // Name            : IActionResult Index()
            // Purpose         : Displays the main index view
            // Reuse           : View()
            // Input Parameters: none
            // Output Type     : IActionResult - returns the index view
            //
            return View();
        } // end method

        public IActionResult Privacy()
        {
            //
            // Name            : IActionResult Privacy()
            // Purpose         : Displays the privacy policy page
            // Reuse           : View()
            // Input Parameters: none
            // Output Type     : IActionResult - returns the privacy view
            //
            return View();
        } // end method

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            //
            // Name            : IActionResult Error()
            // Purpose         : Displays the error page when an unhandled exception occurs
            // Reuse           : View()
            // Input Parameters: none
            // Output Type     : IActionResult - returns the error view with an ErrorViewModel
            //
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        } // end method
    } // end class
} // end namespace
