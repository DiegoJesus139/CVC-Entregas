namespace CVCEntregas.API.Models;

public class Carro
{
    public int Id { get; set; }
    public string Modelo { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public bool Ativo { get; set; } = true;
}