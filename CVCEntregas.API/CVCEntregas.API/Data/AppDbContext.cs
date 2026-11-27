using Microsoft.EntityFrameworkCore;
using CVCEntregas.API.Models;

namespace CVCEntregas.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Entrega> Entregas => Set<Entrega>();
    public DbSet<ItemEntrega> ItensEntrega => Set<ItemEntrega>();
    public DbSet<Motorista> Motoristas => Set<Motorista>();
    public DbSet<Carro> Carros => Set<Carro>();
}