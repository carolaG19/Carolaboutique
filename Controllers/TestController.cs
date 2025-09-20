using Microsoft.AspNetCore.Mvc;
using CarolABoutique.Data;
using MySql.Data.MySqlClient;

namespace CarolABoutique.Controllers
{
    public class TestController : Controller
    {
        private readonly DbConnection _db;

        public TestController(DbConnection db)
        {
            _db = db;
        }

        public IActionResult Conexion()
        {
            string resultado;
            try
            {
                using var conn = _db.GetConnection();
                conn.Open();
                resultado = "✅ Conexión exitosa con CarolABoutique";
            }
            catch (Exception ex)
            {
                resultado = $"❌ Error: {ex.Message}";
            }

            ViewBag.Resultado = resultado;
            return View("Conexion");
        }
    }
}