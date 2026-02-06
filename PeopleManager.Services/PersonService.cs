using Microsoft.EntityFrameworkCore;
using PeopleManager.Model;
using PeopleManager.Repository;

namespace PeopleManager.Services
{
    public class PersonService(PeopleManagerDbContext dbContext)
    {
        //Find (lijst)
        public IList<Person> Find()
        {
            var people = dbContext.People
                .Include(p => p.Function)
                .ToList();

            return people;
        }

        //Get (één)

        //Create

        //Update

        //Delete
    }
}
