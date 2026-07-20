using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using API_ANDAMOVA_TEC.data;
using API_ANDAMOVA_TEC.models;

namespace API_ANDAMOVA_TEC.Controllers
{
    [ApiController]
    [Route("api/ventas")]
    public class ventascontrollers : ControllerBase
    {
        private readonly appDBcontext _context;

        public ventascontrollers(appDBcontext context)
        {
            _context = context;
        }

        // listar ventas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ventas>>> GetVentas()
        {
            return await _context.Ventas.ToListAsync();
        }

        // consultar historial de ventas por cliente
        [HttpGet("cliente/{clienteId}")]
        public async Task<ActionResult<IEnumerable<ventas>>> GetVentasPorCliente(int clienteId)
        {
            var historial = await _context.Ventas
                .Where(v => v.ClienteId == clienteId) 
                .ToListAsync();

            return Ok(historial);
        }

        // registrar una nueva venta con detalles y validaciones
        [HttpPost]
        public async Task<IActionResult> CrearVenta([FromBody] VentaEstructuraInyeccion nuevaVentaDTO)
        {
            var cliente = await _context.Clientes.FindAsync(nuevaVentaDTO.ClienteId);
            if (cliente == null)
            {
                return BadRequest(new { mensaje = "El cliente no existe en la base de datos." });
            }

            if (!cliente.Email.Contains("@") || !cliente.Email.Contains("."))
            {
                return BadRequest(new { mensaje = $"El email del cliente ({cliente.Email}) no tiene un formato valido." });
            }

            using var transaccion = await _context.Database.BeginTransactionAsync();

            try
            {
                // crear la cabecera de la Venta
                var cabeceraVenta = new ventas
                {
                    Fecha = DateTime.Now,
                    ClienteId = nuevaVentaDTO.ClienteId 
                };

                _context.Ventas.Add(cabeceraVenta);
                await _context.SaveChangesAsync(); 

                // procesar detalles de la venta
                foreach (var detalleDTO in nuevaVentaDTO.Detalles)
                {
                    var prod = await _context.Productos.FindAsync(detalleDTO.ProductoId);
                    if (prod == null)
                    {
                        return BadRequest(new { mensaje = $"El producto con ID {detalleDTO.ProductoId} no existe." });
                    }

                    if (prod.Stock < detalleDTO.Cantidad)
                    {
                        return BadRequest(new { mensaje = $"Stock insuficiente para {prod.Nombre}. Disponible: {prod.Stock}, Solicitado: {detalleDTO.Cantidad}" });
                    }

                    prod.Stock -= detalleDTO.Cantidad;

                    var detalleVenta = new detalleventa
                    {
                        VentaId = cabeceraVenta.Id,         
                        ProductoId = detalleDTO.ProductoId, 
                        Cantidad = detalleDTO.Cantidad,
                        PrecioUnitario = prod.Precio        
                    };

                    _context.DetallesVentas.Add(detalleVenta);
                }

                await _context.SaveChangesAsync();
                await transaccion.CommitAsync();

                return Ok(new { mensaje = "Venta registrada con exito y stock actualizado.", ventaId = cabeceraVenta.Id });
            }
            catch (Exception ex)
            {
                await transaccion.RollbackAsync();
                return StatusCode(500, new { mensaje = "Ocurrio un error al procesar la venta.", error = ex.Message });
            }
        }
    }

    public class VentaEstructuraInyeccion
    {
        public int ClienteId { get; set; }
        public List<DetalleInyeccion> Detalles { get; set; } = new List<DetalleInyeccion>();
    }

    public class DetalleInyeccion
    {
        public int ProductoId { get; set; }
        public int Cantidad { get; set; }
    }
}