using Microsoft.AspNetCore.Mvc;
using CarolABoutique.Models;
using MySql.Data.MySqlClient;
using System.Collections.Generic;

namespace CarolABoutique.Controllers
{
    public class PedidoController : Controller
    {
        private readonly string _connectionString = "Server=localhost;Database=carolaboutique;User=root;Password=tu_clave;";

        public IActionResult Productos()
        {
            List<Producto> productos = new List<Producto>();

            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();
                string query = "SELECT id_producto, nombre, descripcion, precio, imagen_url, stock, id_categoria, fecha_agregado FROM productos";

                using (var command = new MySqlCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        productos.Add(new Producto
                        {
                            Id_Producto = reader.GetInt32("id_producto"),
                            Nombre = reader.GetString("nombre"),
                            Descripcion = reader.GetString("descripcion"),
                            Precio = reader.GetDecimal("precio"),
                            Imagen_Url = reader.GetString("imagen_url"),
                            Stock = reader.GetInt32("stock"),
                            Id_Categoria = reader.GetInt32("id_categoria"),
                            Fecha_Agregado = reader.GetDateTime("fecha_agregado")
                        });
                    }
                }
            }

            return View(productos);
        }

        public IActionResult ProductosPorCategoria(int id)
        {
            List<Producto> productos = new List<Producto>();

            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();
                string query = "SELECT id_producto, nombre, descripcion, precio, imagen_url, stock, id_categoria, fecha_agregado FROM productos WHERE id_categoria = @id";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            productos.Add(new Producto
                            {
                                Id_Producto = reader.GetInt32("id_producto"),
                                Nombre = reader.GetString("nombre"),
                                Descripcion = reader.GetString("descripcion"),
                                Precio = reader.GetDecimal("precio"),
                                Imagen_Url = reader.GetString("imagen_url"),
                                Stock = reader.GetInt32("stock"),
                                Id_Categoria = reader.GetInt32("id_categoria"),
                                Fecha_Agregado = reader.GetDateTime("fecha_agregado")
                            });
                        }
                    }
                }
            }

            return View("ProductoPorCategoria", productos);
        }
    }
}