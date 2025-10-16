using PeopleManager.Ui.Mvc.Models;

namespace PeopleManager.Ui.Mvc.Repository
{
    public class Database
    {
        public IList<Person> People { get; set; } = new List<Person>();

        public void LoadPeople()
        {
            People = new List<Person>
            {
                new Person { FirstName = "Alice", LastName = "Johnson", Email = "alice.johnson@example.com" },
                new Person { FirstName = "Bob", LastName = "Smith", Email = null },
                new Person { FirstName = "Charlie", LastName = "Brown", Email = "charlie.brown@example.com" },
                new Person { FirstName = "Diana", LastName = "Miller" }, // no email, allowed
                new Person { FirstName = "Ethan", LastName = "Clark", Email = "ethan.clark@example.com" },
                new Person { FirstName = "Fiona", LastName = "Davis", Email = null },
                new Person { FirstName = "George", LastName = "Wilson", Email = "george.wilson@example.com" },
                new Person { FirstName = "Hannah", LastName = "Lopez" }, // left out
                new Person { FirstName = "Ian", LastName = "Martinez", Email = "ian.martinez@example.com" },
                new Person { FirstName = "Julia", LastName = "Taylor", Email = null }
            };
        }
    }
}
