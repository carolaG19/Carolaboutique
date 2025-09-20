using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using CarolABoutique.Data;
using CarolABoutique.Models;

namespace CarolABoutique.Controllers.Empleado
{
    public class DetallePedidoController : Controller
    {
        private readonly DbConnection _db;

        public DetallePedidoController(DbConnection db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            var lista = new List<DetallePedido>();
            using var conn = _db.GetConnection();
            conn.Open();

            string query = "SELECT id_detalle, id_pedido, id_producto, cantidad, subtotal FROM detallepedido";
            using var cmd = new MySqlCommand(query, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new DetallePedido
                {
                    IdDetalle = reader.GetInt32("id_detalle"),
                    IdPedido = reader.GetInt32("id_pedido"),
                    IdProducto = reader.GetInt32("id_producto"),
                    Cantidad = reader.GetInt32("cantidad"),
                    Subtotal = reader.GetDecimal("subtotal")
                });
            }

            return View(lista);
        }

        [HttpPost]
        public IActionResult Crear(int idPedido, int idProducto, int cantidad, decimal subtotal)
        {
            using var conn = _db.GetConnection();
            conn.Open();

            string query = @"INSERT INTO detallepedido (id_pedido, id_producto, cantidad, subtotal) 
                             VALUES (@idPedido, @idProducto, @cantidad, @subtotal)";
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@idPedido", idPedido);
            cmd.Parameters.AddWithValue("@idProducto", idProducto);
            cmd.Parameters.AddWithValue("@cantidad", cantidad);
            cmd.Parameters.AddWithValue("@subtotal", subtotal);
            cmd.ExecuteNonQuery();

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Eliminar(int id)
        {
            using var conn = _db.GetConnection();
            conn.Open();

            string query = "DELETE FROM detallepedido WHERE id_detalle=@id";
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();

            return RedirectToAction("Index");
        }
    }
}