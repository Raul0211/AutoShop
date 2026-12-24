using AutoShop.Models;
using BlogCore.AccesoDatos.Data.Repository.IRepository;
using Microsoft.AspNetCore.Mvc;

namespace AutoShop.Controllers
{
    public class ClienteController : Controller
    {
        private readonly IContenedorTrabajo _contenedorTrabajo;
        public ClienteController(IContenedorTrabajo contenedorTrabajo)
        {
            _contenedorTrabajo = contenedorTrabajo;
        }

        public IActionResult Index()
        {
            return View(_contenedorTrabajo.Cliente.GetAll());
        }

        /// <summary>
        /// Devuelve los datos de un cliente para llenar el modal de edición.
        /// Se usa un objeto anónimo para no serializar las colecciones de navegación.
        /// </summary>
        [HttpGet]
        public IActionResult Obtener(int id)
        {
            var cliente = _contenedorTrabajo.Cliente.Get(id);
            if (cliente == null)
            {
                return Json(new { success = false, message = "El cliente no existe" });
            }

            return Json(new
            {
                success = true,
                data = new
                {
                    cliente.IdCliente,
                    cliente.Nombre,
                    cliente.Apellido,
                    cliente.Email,
                    cliente.Telefono,
                    cliente.Direccion,
                    cliente.RFC
                }
            });
        }

        /// <summary>
        /// Crea (IdCliente = 0) o actualiza un cliente desde el modal. Devuelve JSON { success, message }.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Guardar([FromBody] Cliente cliente)
        {
            if (cliente == null)
            {
                return Json(new { success = false, message = "No se recibieron datos" });
            }

            // Normalizar antes de validar: espacios, vacíos a NULL y RFC en mayúsculas
            cliente.Nombre = cliente.Nombre?.Trim() ?? string.Empty;
            cliente.Apellido = cliente.Apellido?.Trim() ?? string.Empty;
            cliente.Email = Limpiar(cliente.Email);
            cliente.Telefono = Limpiar(cliente.Telefono);
            cliente.Direccion = Limpiar(cliente.Direccion);
            cliente.RFC = Limpiar(cliente.RFC)?.ToUpperInvariant();

            ModelState.Clear();
            if (!TryValidateModel(cliente))
            {
                var errores = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage);
                return Json(new { success = false, message = string.Join("<br>", errores) });
            }

            // UQ_Cliente_Email: avisar antes de que falle en la BD
            if (cliente.Email != null)
            {
                var duplicado = _contenedorTrabajo.Cliente.GetFirstOrDefault(
                    c => c.Email == cliente.Email && c.IdCliente != cliente.IdCliente);
                if (duplicado != null)
                {
                    return Json(new { success = false, message = "Ya existe un cliente con ese email" });
                }
            }

            if (cliente.IdCliente == 0)
            {
                _contenedorTrabajo.Cliente.Add(cliente);
            }
            else
            {
                if (_contenedorTrabajo.Cliente.Get(cliente.IdCliente) == null)
                {
                    return Json(new { success = false, message = "El cliente no existe" });
                }
                _contenedorTrabajo.Cliente.Update(cliente);
            }

            _contenedorTrabajo.Save();
            return Json(new { success = true, message = "Cliente guardado correctamente" });
        }

        [HttpGet]
        public IActionResult Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var cliente = _contenedorTrabajo.Cliente.Get(id);
            if (cliente == null)
            {
                return NotFound();
            }
            return View(cliente);
        }

        /// <summary>
        /// Elimina un cliente por AJAX. Devuelve JSON { success, message }.
        /// Las FK hacia Cliente son NoAction, así que no se permite borrar si tiene movimientos.
        /// </summary>
        [HttpDelete]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var cliente = _contenedorTrabajo.Cliente.GetFirstOrDefault(
                c => c.IdCliente == id,
                includeProperties: "Cotizaciones,PedidosAutoparte,VentasSeguro,VentasAuto");
            if (cliente == null)
            {
                return Json(new { success = false, message = "El cliente no existe" });
            }

            if (cliente.Cotizaciones.Any() || cliente.PedidosAutoparte.Any()
                || cliente.VentasSeguro.Any() || cliente.VentasAuto.Any())
            {
                return Json(new
                {
                    success = false,
                    message = "No se puede borrar: el cliente tiene cotizaciones, pedidos o ventas registradas"
                });
            }

            _contenedorTrabajo.Cliente.Remove(cliente);
            _contenedorTrabajo.Save();
            return Json(new { success = true, message = "Cliente borrado correctamente" });
        }

        /// <summary>
        /// Quita espacios y convierte cadenas vacías en null (columnas que admiten NULL).
        /// </summary>
        private static string? Limpiar(string? valor)
        {
            return string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
        }
    }
}
