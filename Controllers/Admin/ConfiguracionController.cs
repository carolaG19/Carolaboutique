using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using CarolABoutique.Data;
using CarolABoutique.Models;

namespace CarolABoutique.Controllers.Admin
{
    public class ConfiguracionController : Controller
    {
        private readonly DbConnection _db;

        public ConfiguracionController(DbConnection db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            Configuracion config = new();
            using var conn = _db.GetConnection();
            conn.Open();

            string query = "SELECT id_config, nombre_tienda, descripcion, logo_url FROM configuracion LIMIT 1";
            using var cmd = new MySqlCommand(query, conn);
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                config.IdConfig = reader.GetInt32("id_config");
                config.NombreTienda = reader.GetString("nombre_tienda");
                config.Descripcion = reader.GetString("descripcion");
                config.LogoUrl = reader.GetString("logo_url");
            }

            return View(config);
        }

        [HttpPost]
        public IActionResult Editar(int idConfig, string nombreTienda, string descripcion, string logoUrl)
        {
            using var conn = _db.GetConnection();
            conn.Open();

            string query = @"UPDATE configuracion 
                             SET nombre_tienda=@nombre, descripcion=@descripcion, logo_url=@logo 
                             WHERE id_config=@id";
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@nombre", nombreTienda);
            cmd.Parameters.AddWithValue("@descripcion", descripcion);
            cmd.Parameters.AddWithValue("@logo", logoUrl);
            cmd.Parameters.AddWithValue("@id", idConfig);
            cmd.ExecuteNonQuery();

            return RedirectToAction("Index");
        }
    }
}