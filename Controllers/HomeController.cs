using Microsoft.AspNetCore.Mvc;

namespace portfolioApp.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult AboutUs()
        {
            return View();
        }

        public IActionResult Skills()
        {
            List<string> skills = new List<string>();
            skills.Add("ASP.NET Core MVC");
            skills.Add("ASP.NET Core Web API");
            skills.Add("SQL Server");
            skills.Add("C#");
            skills.Add("Entity Framework Core");
            skills.Add("ReactJs");

            ViewData["PageTitle"] = " My Technical Skills";
            ViewData["skills"] = skills;

            return View();
        }

        public IActionResult ContactUs()
        {
            return View();
        }

    }
}
