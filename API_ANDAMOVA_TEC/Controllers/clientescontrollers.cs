using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using API_ANDAMOVA_TEC.data;
using API_ANDAMOVA_TEC.models;

namespace API_ANDAMOVA_TEC.Controllers
{
    [ApiController]
    [Route("api/clientes")]
    public class clientescontrollers : ControllerBase
    {
        private readonly appDBcontext _context;

        public clientescontrollers(appDBcontext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<clientes>>> GetClientes()
        {
            return await _context.Clientes.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<clientes>> GetClientePorId(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);

            if (cliente == null)
            {
                return NotFound(new { mensaje = $"El cliente con ID {id} no existe en la base de datos." });
            }

            return Ok(cliente);
        }
    }
}