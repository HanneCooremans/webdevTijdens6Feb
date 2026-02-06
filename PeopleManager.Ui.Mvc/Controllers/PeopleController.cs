using JetBrains.Annotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PeopleManager.Model;
using PeopleManager.Repository;

namespace PeopleManager.Ui.Mvc.Controllers
{
    public class PeopleController(PeopleManagerDbContext dbContext) : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            var people = dbContext.People
                .Include(p => p.Function)
                .ToList();
            return View(people);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return CreateEditView("Create");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([FromForm]Person person)
        {
            if (!ModelState.IsValid)
            {
                return CreateEditView("Create", person);
            }

            dbContext.People.Add(person);
            dbContext.SaveChanges();

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit([FromRoute] int id)
        {
            var person = dbContext.People.FirstOrDefault(p => p.Id == id);

            return CreateEditView("Edit", person);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit([FromRoute]int id, [FromForm]Person person)
        {
            if (!ModelState.IsValid)
            {
                return CreateEditView("Edit", person);
            }
            var dbPerson = dbContext.People.FirstOrDefault(p => p.Id == id);

            if (dbPerson is null)
            {
                return RedirectToAction("Index");
            }

            dbPerson.FirstName = person.FirstName;
            dbPerson.LastName = person.LastName;
            dbPerson.Email = person.Email;
            dbPerson.FunctionId = person.FunctionId;

            dbContext.SaveChanges();

            return RedirectToAction("Index");
        }

        [AspMvcView]
        private IActionResult CreateEditView([AspMvcView]string viewName, Person? person = null)
        {
            var functions = dbContext.Functions.ToList();
            ViewBag.Functions = functions;
            return View(viewName, person);
        }

        [HttpGet]
        public IActionResult Delete([FromRoute] int id)
        {
            var person = dbContext.People.FirstOrDefault(p => p.Id == id);
            return View(person);
        }

        [HttpPost("[controller]/Delete/{id:int?}")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var dbPerson = dbContext.People.FirstOrDefault(p => p.Id == id);

            if (dbPerson is null)
            {
                return RedirectToAction("Index");
            }

            dbContext.People.Remove(dbPerson);


            dbContext.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
