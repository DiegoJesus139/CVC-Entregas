namespace CVCEntregas.API.Models;

public class Entrega
{
    public int Id { get; set; }
    public string Cliente { get; set; } = string.Empty;
    public string Endereco { get; set; } = string.Empty;
    public string Motorista { get; set; } = string.Empty;
    public string? Observacao { get; set; }
    public DateTime DataCriacao { get; set; } = DateTime.Now;
    public string Status { get; set; } = "Pendente";
    public DateTime? DataEntrega { get; set; }
    public int? MotoristaId { get; set; }
    public int? CarroId { get; set; }

    public List<ItemEntrega> Itens { get; set; } = new();
}