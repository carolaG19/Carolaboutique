using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using CarolABoutique.Data;
using CarolABoutique.Models;

namespace CarolABoutique.Controllers
{
    public class ClienteController : Controller
    {
        private readonly DbConnection _db;

        public ClienteController(DbConnection db)
        {
            _db = db;
        }

        public IActionResult Categorias()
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

        public IActionResult ProductosPorCategoria(int id)
        {
            var productos = new List<Producto>();
            using var conn = _db.GetConnection();
            conn.Open();

            string query = @"SELECT id_producto, nombre, descripcion, precio, imagen_url 
                             FROM Productos WHERE id_categoria = @id";
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                productos.Add(new Producto
                {
                    Id_Producto = reader.GetInt32("id_producto"),
                    Nombre = reader.GetString("nombre"),
                    Descripcion = reader.GetString("descripcion"),
                    Precio = reader.GetDecimal("precio"),
                    Imagen_Url = reader.GetString("imagen_url")
                });
            }

            ViewBag.IdCategoria = id;
            return View(productos);
        }
    }
}