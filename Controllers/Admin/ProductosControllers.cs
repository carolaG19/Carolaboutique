using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using CarolABoutique.Data;
using CarolABoutique.Models;

namespace CarolABoutique.Controllers.Admin
{
    public class ProductosController : Controller
    {
        private readonly DbConnection _db;

        public ProductosController(DbConnection db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            var lista = new List<Producto>();
            using var conn = _db.GetConnection();
            conn.Open();

            string query = "SELECT id_producto, nombre, descripcion, precio, imagen_url, id_categoria FROM Productos";
            using var cmd = new MySqlCommand(query, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Producto
                {
                    Id_Producto = reader.GetInt32("id_producto"),
                    Nombre = reader.GetString("nombre"),
                    Descripcion = reader.GetString("descripcion"),
                    Precio = reader.GetDecimal("precio"),
                    Imagen_Url = reader.GetString("imagen_url"),
                    Id_Categoria = reader.GetInt32("id_categoria")
                });
            }

            return View(lista);
        }

        [HttpPost]
        public IActionResult Crear(string nombre, string descripcion, decimal precio, string imagenUrl, int idCategoria)
        {
            using var conn = _db.GetConnection();
            conn.Open();

            string query = @"INSERT INTO Productos (nombre, descripcion, precio, imagen_url, id_categoria) 
                             VALUES (@nombre, @descripcion, @precio, @imagenUrl, @idCategoria)";
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@nombre", nombre);
            cmd.Parameters.AddWithValue("@descripcion", descripcion);
            cmd.Parameters.AddWithValue("@precio", precio);
            cmd.Parameters.AddWithValue("@imagenUrl", imagenUrl);
            cmd.Parameters.AddWithValue("@idCategoria", idCategoria);
            cmd.ExecuteNonQuery();

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Editar(int idProducto, string nombre, string descripcion, decimal precio, string imagenUrl, int idCategoria)
        {
            using var conn = _db.GetConnection();
            conn.Open();

            string query = @"UPDATE Productos 
                             SET nombre=@nombre, descripcion=@descripcion, precio=@precio, imagen_url=@imagenUrl, id_categoria=@idCategoria 
                             WHERE id_producto=@id";
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@nombre", nombre);
            cmd.Parameters.AddWithValue("@descripcion", descripcion);
            cmd.Parameters.AddWithValue("@precio", precio);
            cmd.Parameters.AddWithValue("@imagenUrl", imagenUrl);
            cmd.Parameters.AddWithValue("@idCategoria", idCategoria);
            cmd.Parameters.AddWithValue("@id", idProducto);
            cmd.ExecuteNonQuery();

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Eliminar(int id)
        {
            using var conn = _db.GetConnection();
            conn.Open();

            string query = "DELETE FROM Productos WHERE id_producto=@id";
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();

            return RedirectToAction("Index");
        }
    }
}