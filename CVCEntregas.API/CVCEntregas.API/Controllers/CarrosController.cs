using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CVCEntregas.API.Data;
using CVCEntregas.API.Models;

namespace CVCEntregas.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CarrosController : ControllerBase
{
    private readonly AppDbContext _context;

    public CarrosController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Carro>>> GetCarros()
    {
        return await _context.Carros.OrderBy(c => c.Id).ToListAsync();
    }

    [HttpGet("ativos")]
    public async Task<ActionResult<IEnumerable<Carro>>> GetCarrosAtivos()
    {
        return await _context.Carros
            .Where(c => c.Ativo)
            .OrderBy(c => c.Id)
            .ToListAsync();
    }
}