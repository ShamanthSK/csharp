using EmployeeADO.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using EmployeeADO.Models;

namespace EmployeeADO.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IConfiguration configuration;

        public EmployeeController(IConfiguration config)
        {
            configuration = config;
        }

        // DISPLAY ALL EMPLOYEES
        public IActionResult Index()
        {
            List<Employee> list = new List<Employee>();

            string con = configuration.GetConnectionString("con");

            using (SqlConnection conn = new SqlConnection(con))
            {
                string query = "SELECT * FROM Employee";

                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    Employee obj = new Employee();

                    obj.Eno = Convert.ToInt32(dr["Eno"]);
                    obj.Ename = dr["Ename"].ToString();
                    obj.Doj = Convert.ToDateTime(dr["Doj"]);
                    obj.Sal = Convert.ToDecimal(dr["Sal"]);

                    list.Add(obj);
                }
            }

            return View(list);
        }

        // INSERT - GET
        public IActionResult Create()
        {
            return View();
        }

        // INSERT - POST
        [HttpPost]
        // INSERT - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Employee obj)
        {
            string con = configuration.GetConnectionString("con");

            using (SqlConnection conn = new SqlConnection(con))
            {
                string query = @"INSERT INTO Employee
                         (Ename, Doj, Sal)
                         VALUES (@Ename, @Doj, @Sal)";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Ename", obj.Ename);
                cmd.Parameters.AddWithValue("@Doj", obj.Doj);
                cmd.Parameters.AddWithValue("@Sal", obj.Sal);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }

        // UPDATE - GET
        public IActionResult Edit(int id)
        {
            Employee obj = new Employee();

            string con = configuration.GetConnectionString("con");

            using (SqlConnection conn = new SqlConnection(con))
            {
                string query = "SELECT * FROM Employee WHERE Eno=@Eno";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Eno", id);

                conn.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    obj.Eno = Convert.ToInt32(dr["Eno"]);
                    obj.Ename = dr["Ename"].ToString();
                    obj.Doj = Convert.ToDateTime(dr["Doj"]);
                    obj.Sal = Convert.ToDecimal(dr["Sal"]);
                }
                else
                {
                    return NotFound();
                }
            }

            return View(obj);
        }

        // UPDATE - POST
        [HttpPost]
        public IActionResult Edit(Employee obj)
        {
            string con = configuration.GetConnectionString("con");

            using (SqlConnection conn = new SqlConnection(con))
            {
                string query = "UPDATE Employee SET Ename=@Ename, Doj=@Doj, Sal=@Sal WHERE Eno=@Eno";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Eno", obj.Eno);
                cmd.Parameters.AddWithValue("@Ename", obj.Ename);
                cmd.Parameters.AddWithValue("@Doj", obj.Doj);
                cmd.Parameters.AddWithValue("@Sal", obj.Sal);

                conn.Open();

                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }

        // DETAILS - GET
        public IActionResult Details(int id)
        {
            Employee obj = new Employee();

            string con = configuration.GetConnectionString("con");

            using (SqlConnection conn = new SqlConnection(con))
            {
                string query = "SELECT * FROM Employee WHERE Eno=@Eno";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Eno", id);

                conn.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    obj.Eno = Convert.ToInt32(dr["Eno"]);
                    obj.Ename = dr["Ename"].ToString();
                    obj.Doj = Convert.ToDateTime(dr["Doj"]);
                    obj.Sal = Convert.ToDecimal(dr["Sal"]);
                }
                else
                {
                    return NotFound();
                }
            }

            return View(obj);
        }



        // DELETE - GET
        public IActionResult Delete(int id)
        {
            Employee obj = new Employee();

            string con = configuration.GetConnectionString("con");

            using (SqlConnection conn = new SqlConnection(con))
            {
                string query = "SELECT * FROM Employee WHERE Eno=@Eno";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Eno", id);

                conn.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    obj.Eno = Convert.ToInt32(dr["Eno"]);
                    obj.Ename = dr["Ename"].ToString();
                    obj.Doj = Convert.ToDateTime(dr["Doj"]);
                    obj.Sal = Convert.ToDecimal(dr["Sal"]);
                }
                else
                {
                    return NotFound();
                }
            }

            return View(obj);
        }

        // DELETE - POST
        [HttpPost]
        [ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            string con = configuration.GetConnectionString("con");

            using (SqlConnection conn = new SqlConnection(con))
            {
                string query = "DELETE FROM Employee WHERE Eno=@Eno";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Eno", id);

                conn.Open();

                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }
    }
}
