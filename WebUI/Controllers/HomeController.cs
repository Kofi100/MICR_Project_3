using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WebUI.Models;
//bottom insertions are for testing db connection
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Data.SqlClient;

namespace WebUI.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;

        public HomeController(ILogger<HomeController> logger, IConfiguration configuration, IWebHostEnvironment env)
        {
            _logger = logger;
            _configuration = configuration;
            _env = env;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult IndexDebug()
        {            string? conn = _configuration.GetConnectionString("MicrAppConnection");
            string resultdisplayed;
            if (_env.IsDevelopment() && !string.IsNullOrWhiteSpace(conn))
            {
                try
                {
                    using var connection = new SqlConnection(conn);
                    connection.Open();

                    using var cmd = new SqlCommand("SELECT database_id FROM sys.databases WHERE name = 'MicrDB'", connection);
                    var r = cmd.ExecuteScalar();

                    resultdisplayed = r != null
                        ? "✅ Success! Server found and 'MicrDB' exists."
                        : "⚠️ Server found, but 'MicrDB' is missing.";
                }
                catch (Exception ex)
                {
                    resultdisplayed = $"❌ Connection Failed: {ex.Message}";
                }
            }
            else
            {
                // Do not attempt connection / show full string in non-development environments
                resultdisplayed = _env.IsDevelopment()
                    ? "No connection string configured."
                    : "Database status is hidden in non-development environments.";
            }

            // Mask connection string for display (only limited info)
            string masked = MaskConnectionString(conn);

            ViewData["DbTestResult"] = resultdisplayed;
            ViewData["IsDevelopment"] = _env.IsDevelopment();
            ViewData["ConnectionStringMasked"] = masked;

            return View();
            
        }
        private static string MaskConnectionString(string? connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString)) return string.Empty;
            try
            {
                var builder = new SqlConnectionStringBuilder(connectionString);
                return $"Data Source={builder.DataSource}; Initial Catalog={builder.InitialCatalog};";
            }
            catch
            {
                // fallback: do not expose raw connection string
                return string.Empty;
            }
        }
		public IActionResult Navigate(string place, string role)
		{
			if (string.IsNullOrEmpty(place) || string.IsNullOrEmpty(role))
			{
				return RedirectToAction("Index");
			}

			// Navigate based on place and role
			return (place, role) switch
			{
				// RCB Roles
				("RCB", "SystemAdmin") => RedirectToAction("SysAdminDashboard", "RCB"),
				("RCB", "Supervisor") => RedirectToAction("SupervisorDashboard", "RCB"),
				("RCB", "NormalUser") => RedirectToAction("NormalUserDashboard", "RCB"),

                // Apex Bank Roles - Route to existing controllers
                ("ApexBank", "CustomerService") => RedirectToAction("Index", "UserProfile"),
                ("ApexBank", "Validator") => RedirectToAction("Index", "AuthorizeUserRecords"),
                ("ApexBank", "Authorizer") => RedirectToAction("Index", "ValidateUserRecords"),

                // Legacy Apex routes (backwards compatibility)
                ("ApexBank", "SystemAdmin") => RedirectToAction("Index", "UserProfile"),
                ("ApexBank", "Supervisor") => RedirectToAction("Index", "UserRecords"),

                _ => RedirectToAction("Index")
			};
		}
		public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
