using Microsoft.AspNetCore.Mvc;
using CarolABoutique.Data;
using CarolABoutique.Models;
using MySql.Data.MySqlClient;

namespace CarolABoutique.Controllers
{
    public class AuthController : Controller
    {
        private readonly DbConnection _db;

        public AuthController(DbConnection db)
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(UsuarioLogin model)
        {
            using var conn = _db.GetConnection();
            conn.Open();

            string query = "SELECT id_usuario, nombre, rol FROM Usuarios WHERE correo = @correo AND contrasena = @contrasena";
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@correo", model.Correo);
            cmd.Parameters.AddWithValue("@contrasena", model.Contrasena);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                HttpContext.Session.SetInt32("id_usuario", reader.GetInt32("id_usuario"));
                HttpContext.Session.SetString("nombre", reader.GetString("nombre"));
                HttpContext.Session.SetString("rol", reader.GetString("rol"));

                var rol = reader.GetString("rol");
                return rol switch
                {
                    "admin" => RedirectToAction("Dashboard", "Admin"),
                    "empleado" => RedirectToAction("Panel", "Empleado"),
                    "cliente" => RedirectToAction("Categorias", "Cliente"),
                    _ => RedirectToAction("Login")
                };
            }

            ViewBag.Error = "Correo o contraseña incorrectos";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}