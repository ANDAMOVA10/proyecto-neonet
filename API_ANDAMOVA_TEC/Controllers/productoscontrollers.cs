using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using API_ANDAMOVA_TEC.data;
using API_ANDAMOVA_TEC.models;

namespace API_ANDAMOVA_TEC.Controllers
{
    [ApiController]
    [Route("api/productos")]
    public class productoscontrollers : ControllerBase
    {
        private readonly appDBcontext _context;

        public productoscontrollers(appDBcontext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<producto>>> GetProductos()
        {
            var listaProductos = await _context.Productos.ToListAsync();
            return Ok(listaProductos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<producto>> GetProducto(int id)
        {
            var prod = await _context.Productos.FindAsync(id);

            if (prod == null)
            {
                return NotFound(new { mensaje = "producto no existente" });
            }

            return Ok(prod);
        }
    }
}