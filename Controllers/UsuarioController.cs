using Microsoft.AspNetCore.Mvc;
using CarolABoutique.Data;
using CarolABoutique.Models;
using MySql.Data.MySqlClient;

namespace CarolABoutique.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly DbConnection _db;

        public UsuariosController(DbConnection db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            var lista = new List<Usuario>();

            using var conn = _db.GetConnection();
            conn.Open();

            string query = "SELECT id_usuario, nombre, correo, rol, fecha_registro FROM Usuarios";
            using var cmd = new MySqlCommand(query, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(new Usuario
                {
                    IdUsuario = reader.GetInt32("id_usuario"),
                    Nombre = reader.GetString("nombre"),
                    Correo = reader.GetString("correo"),
                    Rol = reader.GetString("rol"),
                    FechaRegistro = reader.GetDateTime("fecha_registro")
                });
            }

            return View(lista);
        }

        [HttpPost]
        public IActionResult Crear(string nombre, string correo, string contrasena, string rol)
        {
            using var conn = _db.GetConnection();
            conn.Open();

            string query = @"INSERT INTO Usuarios (nombre, correo, contrasena, rol, fecha_registro) 
                             VALUES (@nombre, @correo, @contrasena, @rol, @fecha)";
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@nombre", nombre);
            cmd.Parameters.AddWithValue("@correo", correo);
            cmd.Parameters.AddWithValue("@contrasena", contrasena);
            cmd.Parameters.AddWithValue("@rol", rol);
            cmd.Parameters.AddWithValue("@fecha", DateTime.Now);
            cmd.ExecuteNonQuery();

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Editar(int idUsuario, string nombre, string correo, string rol)
        {
            using var conn = _db.GetConnection();
            conn.Open();

            string query = @"UPDATE Usuarios SET nombre=@nombre, correo=@correo, rol=@rol 
                             WHERE id_usuario=@id";
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@nombre", nombre);
            cmd.Parameters.AddWithValue("@correo", correo);
            cmd.Parameters.AddWithValue("@rol", rol);
            cmd.Parameters.AddWithValue("@id", idUsuario);
            cmd.ExecuteNonQuery();

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Eliminar(int id)
        {
            using var conn = _db.GetConnection();
            conn.Open();

            string query = "DELETE FROM Usuarios WHERE id_usuario=@id";
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();

            return RedirectToAction("Index");
        }
    }
}