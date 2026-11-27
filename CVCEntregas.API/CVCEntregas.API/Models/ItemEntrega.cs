namespace CVCEntregas.API.Models;

public class ItemEntrega
{
    public int Id { get; set; }
    public string Material { get; set; } = string.Empty;
    public string Quantidade { get; set; } = string.Empty;
    public string Unidade { get; set; } = string.Empty;

    // Chave estrangeira que vincula o item à entrega principal
    public int EntregaId { get; set; }
}