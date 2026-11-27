using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CVCEntregas.API.Data;
using CVCEntregas.API.Models;

namespace CVCEntregas.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ClientesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/clientes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cliente>>> GetClientes()
        {
            return await _context.Clientes.ToListAsync();
        }
    }
}