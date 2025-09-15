
using Microsoft.AspNetCore.Mvc;

namespace BuggyApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DataController : ControllerBase
    {
        // ⚡ Update this with your SQL Server details
        private readonly string _connectionString =
            "Server=DESKTOP-BB75MBK\\SQLEXPRESS;Database=ThinkBridge;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true";

        [HttpGet]
        public IActionResult GetData()
        {
            string result = null;
            if (result.Length > 0) // will throw NullReferenceException
            {
                return Ok(new { message = "Data fetched" });
            }
            return BadRequest("No data");
        }
    }
}
