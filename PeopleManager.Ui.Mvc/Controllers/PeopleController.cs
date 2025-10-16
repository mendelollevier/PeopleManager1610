using Microsoft.AspNetCore.Mvc;
using PeopleManager.Ui.Mvc.Repository;

namespace PeopleManager.Ui.Mvc.Controllers
{
    public class PeopleController(Database database) : Controller
    {

        public IActionResult Index()
        {
            var people = database.People;
            return View(people);
        }
    }
}
