using System.Text;
using System.Text.Json;
using CVCEntregas.Mobile.Models;

namespace CVCEntregas.Mobile.Servicos;

public class ApiServico
{
    private readonly HttpClient _httpClient;
    private const string BaseUrl = "http://192.168.15.6:5037/api/entregas";

    public ApiServico()
    {
        _httpClient = new HttpClient();
    }

    public async Task<bool> EnviarEntregaAsync(Entrega entrega)
    {
        try
        {
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var json = JsonSerializer.Serialize(entrega, options);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(BaseUrl, content);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Erro ao enviar entrega: {ex.Message}");
            return false;
        }
    }
}