//Activity, request tracing, request ID nikalne ke kaam aata hai
using System.Diagnostics;
using System.Drawing;

using Azure.Core;

//Advanced error handling ke liye
//HTTP status code related features provide karta hai
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Newtonsoft.Json.Linq;
using OnlineMartApp.Models;
using PowerGridApp.Components;
using PowerGridApp.Components.ViewModels; // Ensure this matches your project structure

namespace PowerGridApp.Controllers
{
    //MVC controller hai
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        //ASP.NET Core automatically logger inject karta hai(DI)
        //Constructor ke time:
        //_logger initialize hota hai
        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
            _logger.LogInformation("Smart Grid Home Portal initialized.");
        }

        // GET: Home/Index
       // Public landing page for the Smart Power Grid system 
        public IActionResult Index()
        {
            return View();
        }

        // GET: Home/Privacy
       // Regulatory and data privacy information 
        public IActionResult Privacy()
        {
            return View();
        }

        // Standard Error Handling
        //Browser ko bol raha hai:
        //Error page cache mat karo
        //Har request pe fresh error dikhao
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        // Custom Security & Status Error Handling
        [Route("/Home/HandleError/{code:int}")]
        public IActionResult HandleError(int code)
        {
           // Logging unauthorized or failed grid access attempts
            _logger.LogWarning("System Error encountered. Status Code: {Code}", code);

            ViewData["StatusCode"] = code;

            var statusCodeReExecuteFeature = HttpContext.Features.Get<IStatusCodeReExecuteFeature>();
            if (statusCodeReExecuteFeature != null)
            {
            //    View mein show kar sakte ho:
            //    Kis URL pe error aaya
                ViewData["OriginalPath"] = statusCodeReExecuteFeature.OriginalPath;
            }

            // Returns a specialized corporate error view
            return View("MyError");
        }
    }
}