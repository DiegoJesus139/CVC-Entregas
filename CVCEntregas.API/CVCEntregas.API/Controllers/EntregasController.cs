using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CVCEntregas.API.Data;
using CVCEntregas.API.Models;

namespace CVCEntregas.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EntregasController : ControllerBase
{
    private readonly AppDbContext _context;

    public EntregasController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Entrega>>> GetEntregas()
    {
        return await _context.Entregas
            .Include(e => e.Itens)
            .OrderByDescending(e => e.DataCriacao)
            .ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<Entrega>> PostEntrega(Entrega entrega)
    {
        if (entrega.DataCriacao == default)
            entrega.DataCriacao = DateTime.Now;

        if (string.IsNullOrWhiteSpace(entrega.Status))
            entrega.Status = "Pendente";

        _context.Entregas.Add(entrega);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetEntregas), new { id = entrega.Id }, entrega);
    }

    [HttpPatch("{id}/entregar")]
    public async Task<IActionResult> MarcarComoEntregue(int id)
    {
        var entrega = await _context.Entregas.FindAsync(id);
        if (entrega == null)
            return NotFound();

        entrega.Status = "Entregue";
        entrega.DataEntrega = DateTime.Now;

        await _context.SaveChangesAsync();
        return NoContent();
    }
}