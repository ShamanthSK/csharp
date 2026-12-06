using Inventory.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Inventory.Controllers
{
    public class HomeController : Controller
    {
        private readonly IConfiguration Configuration;
        private readonly ILogger<HomeController> Logger;

        public HomeController(IConfiguration configuration, ILogger<HomeController> logger)
        {
            Configuration = configuration;
            Logger = logger;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var inventoryItems = new List<global::Inventory.Models.Inventory>();
            string connectionString = Configuration.GetConnectionString("DefaultConnection");

            try
            {
                using SqlConnection connection = new SqlConnection(connectionString);
                using SqlCommand command = new SqlCommand(
                    "SELECT Id, Name, Price, Quantity FROM dbo.CreateInventory ORDER BY Id DESC",
                    connection);

                connection.Open();
                using SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    inventoryItems.Add(new global::Inventory.Models.Inventory
                    {
                        Id = reader.GetInt32(0),
                        Name = reader.GetString(1).Trim(),
                        Price = reader.GetDecimal(2),
                        Quantity = reader.GetInt32(3)
                    });
                }
            }
            catch (SqlException exception)
            {
                Logger.LogError(exception, "Failed to load inventory items.");
                ViewBag.Error = "Could not load inventory items. Check that InventoryDB and its dbo.CreateInventory table are available.";
            }

            return View(inventoryItems);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new global::Inventory.Models.Inventory());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(global::Inventory.Models.Inventory inventory)
        {
            if (!ModelState.IsValid)
            {
                return View(inventory);
            }

            string connectionString =
                Configuration.GetConnectionString("DefaultConnection");

            try
            {
                using SqlConnection connection = new SqlConnection(connectionString);
                using SqlCommand command = new SqlCommand(
                    "INSERT INTO dbo.CreateInventory (Name, Price, Quantity, Result) " +
                    "VALUES (@Name, @Price, @Quantity, @Result)",
                    connection)
                {
                    CommandType = CommandType.Text,
                    CommandTimeout = 30
                };

                command.Parameters.Add("@Name", SqlDbType.NChar, 20)
                    .Value = inventory.Name;
                command.Parameters.Add("@Price", SqlDbType.Money)
                    .Value = inventory.Price;
                command.Parameters.Add("@Quantity", SqlDbType.Int)
                    .Value = inventory.Quantity;
                command.Parameters.Add("@Result", SqlDbType.VarChar, 50)
                    .Value = "Created successfully";

                connection.Open();
                command.ExecuteNonQuery();

                TempData["Result"] = "Item created successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (SqlException exception)
            {
                Logger.LogError(exception, "Failed to create inventory item {InventoryName}.", inventory.Name);
                ModelState.AddModelError(string.Empty, "Could not save the item. Check that InventoryDB and its dbo.CreateInventory table are available, then try again.");
                return View(inventory);
            }
        }
    }
}
