using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using CarolABoutique.Data;
using CarolABoutique.Models;

namespace CarolABoutique.Controllers.Admin
{
    public class CategoriasController : Controller
    {
        private readonly DbConnection _db;

        public CategoriasController(DbConnection db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            var lista = new List<Categoria>();
            using var conn = _db.GetConnection();
            conn.Open();

            string query = "SELECT id_categoria, nombre, descripcion FROM Categorias";
            using var cmd = new MySqlCommand(query, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Categoria
                {
                    IdCategoria = reader.GetInt32("id_categoria"),
                    Nombre = reader.GetString("nombre"),
                    Descripcion = reader.GetString("descripcion")
                });
            }

            return View(lista);
        }

        [HttpPost]
        public IActionResult Crear(string nombre, string descripcion)
        {
            using var conn = _db.GetConnection();
            conn.Open();

            string query = "INSERT INTO Categorias (nombre, descripcion) VALUES (@nombre, @descripcion)";
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@nombre", nombre);
            cmd.Parameters.AddWithValue("@descripcion", descripcion);
            cmd.ExecuteNonQuery();

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Eliminar(int id)
        {
            using var conn = _db.GetConnection();
            conn.Open();

            string query = "DELETE FROM Categorias WHERE id_categoria=@id";
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();

            return RedirectToAction("Index");
        }
    }
}