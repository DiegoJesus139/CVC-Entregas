using System.Text.Json.Serialization;

namespace CVCEntregas.Mobile.Models;

public class Entrega
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("cliente")]
    public string Cliente { get; set; } = string.Empty;

    [JsonPropertyName("endereco")]
    public string Endereco { get; set; } = string.Empty;

    [JsonPropertyName("motorista")]
    public string Motorista { get; set; } = string.Empty;

    [JsonPropertyName("observacao")]
    public string Observacao { get; set; } = string.Empty;

    [JsonPropertyName("dataCriacao")]
    public DateTime DataCriacao { get; set; } = DateTime.Now;

    [JsonPropertyName("itens")]
    public List<ItemEntrega> Itens { get; set; } = new();
}

public class ItemEntrega
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("material")]
    public string Material { get; set; } = string.Empty;

    [JsonPropertyName("quantidade")]
    public string Quantidade { get; set; } = string.Empty;

    [JsonPropertyName("unidade")]
    public string Unidade { get; set; } = string.Empty;

    [JsonPropertyName("entregaId")]
    public int EntregaId { get; set; }

    [JsonIgnore]
    public string DescricaoFormatada => string.IsNullOrEmpty(Unidade)
        ? $"{Quantidade} - {Material}"
        : $"{Quantidade} {Unidade} - {Material}";
}