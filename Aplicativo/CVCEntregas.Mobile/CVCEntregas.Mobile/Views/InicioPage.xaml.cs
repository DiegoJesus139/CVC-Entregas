using System.Collections.ObjectModel;
using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace CVCEntregas.Mobile.Views;

public partial class InicioPage : ContentPage
{
    private const string BaseUrl = "http://192.168.15.6:5037";
    private readonly HttpClient _httpClient;
    private readonly ObservableCollection<EntregaResumoItem> _entregasPendentes = new();

    private Dictionary<int, string> _motoristasPorId = new();
    private Dictionary<int, string> _carrosPorId = new();

    public InicioPage()
    {
        InitializeComponent();

        var handler = new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = (_, _, _, _) => true
        };

        _httpClient = new HttpClient(handler)
        {
            Timeout = TimeSpan.FromSeconds(5)
        };

        CvEntregasPendentes.ItemsSource = _entregasPendentes;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CarregarEntregasPendentesDoDiaAsync();
    }

    private async void OnNovaEntregaClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new NovaEntregaPage());
    }

    private async Task CarregarEntregasPendentesDoDiaAsync()
    {
        try
        {
            var motoristasTask = _httpClient.GetFromJsonAsync<List<MotoristaApiDto>>($"{BaseUrl}/api/motoristas");
            var carrosTask = _httpClient.GetFromJsonAsync<List<CarroApiDto>>($"{BaseUrl}/api/carros");
            var entregasTask = _httpClient.GetFromJsonAsync<List<EntregaApiDto>>($"{BaseUrl}/api/entregas");

            await Task.WhenAll(motoristasTask, carrosTask, entregasTask);

            _motoristasPorId = (motoristasTask.Result ?? new())
                .ToDictionary(m => m.Id, m => m.Nome);

            _carrosPorId = (carrosTask.Result ?? new())
                .ToDictionary(c => c.Id, c => $"{c.Modelo} ({c.Cor})");

            var hoje = DateTime.Today;
            var pendentesHoje = (entregasTask.Result ?? new())
                .Where(e =>
                    !string.Equals(e.Status, "Entregue", StringComparison.OrdinalIgnoreCase) &&
                    e.DataCriacao.Date == hoje)
                .OrderByDescending(e => e.DataCriacao)
                .Select(e =>
                {
                    string nomeMotorista = e.MotoristaId.HasValue && _motoristasPorId.TryGetValue(e.MotoristaId.Value, out var mNome)
                        ? mNome
                        : (!string.IsNullOrWhiteSpace(e.Motorista) ? e.Motorista : "Não atribuído");

                    string infoCarro = e.CarroId.HasValue && _carrosPorId.TryGetValue(e.CarroId.Value, out var cDesc)
                        ? $" • {cDesc}"
                        : string.Empty;

                    string resumoItens = e.Itens != null && e.Itens.Count > 0
                        ? string.Join(" | ", e.Itens.Select(i => $"{i.Quantidade} {i.Unidade} - {i.Material}"))
                        : "Sem itens";

                    return new EntregaResumoItem
                    {
                        Id = e.Id,
                        Cliente = e.Cliente,
                        Endereco = e.Endereco,
                        Status = string.IsNullOrWhiteSpace(e.Status) ? "Pendente" : e.Status,
                        ResumoMotoristaCarro = $"Motorista: {nomeMotorista}{infoCarro}",
                        ResumoItens = resumoItens
                    };
                })
                .ToList();

            _entregasPendentes.Clear();
            foreach (var item in pendentesHoje)
                _entregasPendentes.Add(item);

            LblContadorPendentes.Text = _entregasPendentes.Count == 1
                ? "1 pendente"
                : $"{_entregasPendentes.Count} pendentes";
        }
        catch
        {
            _entregasPendentes.Clear();
            LblContadorPendentes.Text = "0 pendentes";
        }
    }

    private async void OnAbrirMapsClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is EntregaResumoItem item && !string.IsNullOrWhiteSpace(item.Endereco))
        {
            string enderecoEncoded = Uri.EscapeDataString(item.Endereco);
            string url = $"https://www.google.com/maps/search/?api=1&query={enderecoEncoded}";
            await Launcher.Default.OpenAsync(url);
        }
    }

    private async void OnMarcarEntregueClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is EntregaResumoItem item)
        {
            bool confirmar = await DisplayAlert(
                "Confirmar Entrega",
                $"Marcar a entrega para '{item.Cliente}' como entregue?",
                "Sim",
                "Cancelar");

            if (!confirmar)
                return;

            try
            {
                var response = await _httpClient.PatchAsync($"{BaseUrl}/api/entregas/{item.Id}/entregar", null);
                if (response.IsSuccessStatusCode)
                {
                    await CarregarEntregasPendentesDoDiaAsync();
                }
                else
                {
                    await DisplayAlert("Erro", "Não foi possível atualizar o status da entrega.", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Erro de Conexão", ex.Message, "OK");
            }
        }
    }

    private class MotoristaApiDto
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("nome")]
        public string Nome { get; set; } = string.Empty;
    }

    private class CarroApiDto
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("modelo")]
        public string Modelo { get; set; } = string.Empty;

        [JsonPropertyName("cor")]
        public string Cor { get; set; } = string.Empty;
    }

    private class ItemEntregaApiDto
    {
        [JsonPropertyName("material")]
        public string Material { get; set; } = string.Empty;

        [JsonPropertyName("quantidade")]
        public string Quantidade { get; set; } = string.Empty;

        [JsonPropertyName("unidade")]
        public string Unidade { get; set; } = string.Empty;
    }

    private class EntregaApiDto
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("cliente")]
        public string Cliente { get; set; } = string.Empty;

        [JsonPropertyName("endereco")]
        public string Endereco { get; set; } = string.Empty;

        [JsonPropertyName("motorista")]
        public string? Motorista { get; set; }

        [JsonPropertyName("motoristaId")]
        public int? MotoristaId { get; set; }

        [JsonPropertyName("carroId")]
        public int? CarroId { get; set; }

        [JsonPropertyName("status")]
        public string? Status { get; set; }

        [JsonPropertyName("dataCriacao")]
        public DateTime DataCriacao { get; set; }

        [JsonPropertyName("itens")]
        public List<ItemEntregaApiDto>? Itens { get; set; }
    }

    public class EntregaResumoItem
    {
        public int Id { get; set; }
        public string Cliente { get; set; } = string.Empty;
        public string Endereco { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string ResumoMotoristaCarro { get; set; } = string.Empty;
        public string ResumoItens { get; set; } = string.Empty;
    }
}