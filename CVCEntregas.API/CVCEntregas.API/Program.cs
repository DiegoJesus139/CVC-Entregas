using Microsoft.EntityFrameworkCore;
using CVCEntregas.API.Data;

var builder = WebApplication.CreateBuilder(args);

// Configuração do Banco de Dados SQL Server
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Adiciona os serviços para Controllers
builder.Services.AddControllers();

// Adiciona o gerador do Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Ativa o Swagger UI
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "CVC Entregas API v1");
    c.RoutePrefix = "swagger";
});

app.MapControllers();

app.Run();