using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;  // ✅ install Microsoft.Data.SqlClient NuGet package

namespace BuggyApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InvoiceController : ControllerBase
    {
        // ⚡ Update this with your SQL Server details
        private readonly string _connectionString =
            "Server=DESKTOP-BB75MBK\\SQLEXPRESS;Database=ThinkBridge;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true";

        [HttpGet]
        //[Route("api/[controller]")]
        public IActionResult GetInvoice()
        {
            var items = new List<Item>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT Name, Price FROM InvoiceItems"; // ✅ only name & price

                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(new Item
                        {
                            name = reader.GetString(0),
                            price = (double)reader.GetDecimal(1) // convert decimal → double
                        });
                    }
                }
            }

            if (items.Count == 0)
            {
                return NotFound("No invoice found");
            }

            return Ok(new { items });
        }

        public class Item
        {
            public string name { get; set; }
            public double price { get; set; }
        }
    }
}
