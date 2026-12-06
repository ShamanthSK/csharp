using Employee_Entity.Data;
using Employee_Entity.Models;
using Microsoft.AspNetCore.Mvc;

namespace Employee_Entity.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly ApplicationDbContext db;

        public EmployeeController(ApplicationDbContext context)
        {
            db = context;
        }

        // DISPLAY ALL EMPLOYEES
        public IActionResult Index()
        {
            var data = db.Employees.ToList();

            return View(data);
        }

        // INSERT - GET
        public IActionResult Create()
        {
            return View();
        }

        // INSERT - POST
        [HttpPost]
        public IActionResult Create(Employee obj)
        {
            if (!ModelState.IsValid)
            {
                return View(obj);
            }

            db.Employees.Add(obj);
            db.SaveChanges();

            return RedirectToAction("Index");
        }

        // UPDATE - GET
        public IActionResult Edit(int id)
        {
            var data = db.Employees.Find(id);

            if (data == null)
            {
                return NotFound();
            }

            return View(data);
        }

        // UPDATE - POST
        [HttpPost]
        public IActionResult Edit(Employee obj)
        {
            if (!ModelState.IsValid)
            {
                return View(obj);
            }

            var employee = db.Employees.Find(obj.Eno);
            if (employee == null)
            {
                return NotFound();
            }

            employee.Ename = obj.Ename;
            employee.Doj = obj.Doj;
            employee.Sal = obj.Sal;

            db.SaveChanges();

            return RedirectToAction("Index");
        }

        // DELETE - GET
        public IActionResult Delete(int id)
        {
            var data = db.Employees.Find(id);

            if (data == null)
            {
                return NotFound();
            }

            return View(data);
        }

        // DELETE - POST
        [HttpPost]
        [ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var data = db.Employees.Find(id);

            if (data != null)
            {
                db.Employees.Remove(data);

                db.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}
