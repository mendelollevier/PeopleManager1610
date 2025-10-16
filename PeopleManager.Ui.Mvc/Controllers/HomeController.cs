using Microsoft.AspNetCore.Mvc;
using PeopleManager.Ui.Mvc.Repository;

namespace PeopleManager.Ui.Mvc.Controllers
{
    public class HomeController(Database database) : Controller
    {

        public IActionResult Index()
        {
            var people = database.People;
            return View(people);
        }

        public IActionResult Privacy()
        {
            return View();
        }

    }
}
