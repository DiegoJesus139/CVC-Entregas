using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CVCEntregas.API.Data;
using CVCEntregas.API.Models;

namespace CVCEntregas.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MotoristasController : ControllerBase
{
    private readonly AppDbContext _context;

    public MotoristasController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Motorista>>> GetMotoristas()
    {
        return await _context.Motoristas.OrderBy(m => m.Id).ToListAsync();
    }

    [HttpGet("ativos")]
    public async Task<ActionResult<IEnumerable<Motorista>>> GetMotoristasAtivos()
    {
        return await _context.Motoristas
            .Where(m => m.Ativo)
            .OrderBy(m => m.Id)
            .ToListAsync();
    }
}