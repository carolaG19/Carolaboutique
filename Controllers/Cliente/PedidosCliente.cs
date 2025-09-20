using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using CarolABoutique.Data;
using CarolABoutique.Models;

namespace CarolABoutique.Controllers.Cliente
{
    public class PedidosClienteController : Controller
    {
        private readonly DbConnection _db;

        public PedidosClienteController(DbConnection db)
        {
            _db = db;
        }

        public IActionResult Realizar()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Realizar(int idProducto, int cantidad)
        {
            int idUsuario = 1; // ← Aquí puedes usar el ID del cliente autenticado
            decimal precioUnitario = 0;

            using var conn = _db.GetConnection();
            conn.Open();

            // Obtener precio del producto
            string precioQuery = "SELECT precio FROM productos WHERE id_producto=@id";
            using var precioCmd = new MySqlCommand(precioQuery, conn);
            precioCmd.Parameters.AddWithValue("@id", idProducto);
            using var reader = precioCmd.ExecuteReader();
            if (reader.Read())
            {
                precioUnitario = reader.GetDecimal("precio");
            }
            reader.Close();

            // Insertar pedido
            string pedidoQuery = @"INSERT INTO pedidos (id_usuario, fecha, estado) 
                                   VALUES (@idUsuario, @fecha, 'Pendiente')";
            using var pedidoCmd = new MySqlCommand(pedidoQuery, conn);
            pedidoCmd.Parameters.AddWithValue("@idUsuario", idUsuario);
            pedidoCmd.Parameters.AddWithValue("@fecha", DateTime.Now);
            pedidoCmd.ExecuteNonQuery();

            long idPedido = pedidoCmd.LastInsertedId;

            // Insertar detalle
            string detalleQuery = @"INSERT INTO detallepedido (id_pedido, id_producto, cantidad, subtotal) 
                                    VALUES (@idPedido, @idProducto, @cantidad, @subtotal)";
            using var detalleCmd = new MySqlCommand(detalleQuery, conn);
            detalleCmd.Parameters.AddWithValue("@idPedido", idPedido);
            detalleCmd.Parameters.AddWithValue("@idProducto", idProducto);
            detalleCmd.Parameters.AddWithValue("@cantidad", cantidad);
            detalleCmd.Parameters.AddWithValue("@subtotal", precioUnitario * cantidad);
            detalleCmd.ExecuteNonQuery();

            return RedirectToAction("Confirmacion");
        }

        public IActionResult Confirmacion()
        {
            return View();
        }
    }
}