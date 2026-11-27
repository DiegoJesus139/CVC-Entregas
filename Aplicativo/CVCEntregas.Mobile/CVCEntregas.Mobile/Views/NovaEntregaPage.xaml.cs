using System.Collections.ObjectModel;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using CVCEntregas.Mobile.Models;

namespace CVCEntregas.Mobile.Views
{
    public partial class NovaEntregaPage : ContentPage
    {
        private List<Cliente> _listaClientes = new();
        private List<MotoristaItem> _listaMotoristas = new();
        private List<CarroItem> _listaCarros = new();
        private ObservableCollection<ItemEntregaTemp> _itensPedido = new();
        private readonly HttpClient _httpClient;

        private const string BaseUrl = "http://192.168.15.6:5037";

        public NovaEntregaPage()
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

            CvItens.ItemsSource = _itensPedido;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await CarregarDadosIniciaisAsync();
        }

        private async void OnVoltarClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }

        private async Task CarregarDadosIniciaisAsync()
        {
            await CarregarClientesDaAPIAsync();
            await CarregarMotoristasDaAPIAsync();
            await CarregarCarrosDaAPIAsync();
        }

        private async Task CarregarClientesDaAPIAsync()
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<List<Cliente>>($"{BaseUrl}/api/clientes");

                if (response != null && response.Count > 0)
                {
                    _listaClientes = response;
                }
                else
                {
                    CarregarClientesFicticios();
                }
            }
            catch
            {
                CarregarClientesFicticios();
            }

            PckCliente.ItemsSource = null;
            PckCliente.ItemsSource = _listaClientes;
        }

        private async Task CarregarMotoristasDaAPIAsync()
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<List<MotoristaItem>>($"{BaseUrl}/api/motoristas/ativos");
                _listaMotoristas = response ?? new List<MotoristaItem>();
            }
            catch
            {
                _listaMotoristas = new List<MotoristaItem>();
            }

            PckMotorista.ItemsSource = null;
            PckMotorista.ItemsSource = _listaMotoristas;
        }

        private async Task CarregarCarrosDaAPIAsync()
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<List<CarroItem>>($"{BaseUrl}/api/carros/ativos");
                _listaCarros = response ?? new List<CarroItem>();
            }
            catch
            {
                _listaCarros = new List<CarroItem>();
            }

            PckCarro.ItemsSource = null;
            PckCarro.ItemsSource = _listaCarros;
        }

        private void CarregarClientesFicticios()
        {
            if (_listaClientes.Count == 0)
            {
                _listaClientes = new List<Cliente>
                {
                    new Cliente { Id = 1, Nome = "Depósito Exemplo (Sem API)", Endereco = "Rua Teste, 100 - São Paulo" }
                };
            }
        }

        private void OnClienteSelectedIndexChanged(object sender, EventArgs e)
        {
            if (PckCliente.SelectedItem is Cliente clienteSelecionado)
            {
                TxtEndereco.Text = clienteSelecionado.Endereco;
            }
        }

        private void OnMaterialSelectedIndexChanged(object sender, EventArgs e)
        {
            PckUnidade.Items.Clear();

            if (PckMaterial.SelectedItem == null) return;

            string material = PckMaterial.SelectedItem.ToString() ?? "";

            if (material.Contains("Areia") || material.Contains("Pedra") || material.Contains("Pedrisco"))
            {
                PckUnidade.Items.Add("m³ (Metro Cúbico)");
                PckUnidade.Items.Add("Saco(s)");
                PckUnidade.SelectedIndex = 0;
            }
            else if (material.Contains("Tijolo"))
            {
                PckUnidade.Items.Add("Milheiro(s)");
                PckUnidade.Items.Add("Unidade(s)");
                PckUnidade.SelectedIndex = 0;
            }
        }

        private void OnAdicionarProdutoClicked(object sender, EventArgs e)
        {
            if (PckMaterial.SelectedItem == null || string.IsNullOrWhiteSpace(TxtQuantidade.Text) || PckUnidade.SelectedItem == null)
            {
                DisplayAlert("Atenção", "Preencha o Produto, Quantidade e Unidade.", "OK");
                return;
            }

            _itensPedido.Add(new ItemEntregaTemp
            {
                Material = PckMaterial.SelectedItem.ToString()!,
                Quantidade = TxtQuantidade.Text.Trim(),
                Unidade = PckUnidade.SelectedItem.ToString()!
            });

            PckMaterial.SelectedIndex = -1;
            TxtQuantidade.Text = string.Empty;
            PckUnidade.Items.Clear();
        }

        private void OnRemoverProdutoClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            if (button?.CommandParameter is ItemEntregaTemp item)
            {
                _itensPedido.Remove(item);
            }
        }

        private async void OnSalvarPedidoClicked(object sender, EventArgs e)
        {
            if (PckCliente.SelectedItem == null || string.IsNullOrWhiteSpace(TxtEndereco.Text))
            {
                await DisplayAlert("Erro", "Selecione um cliente e informe o endereço.", "OK");
                return;
            }

            if (_itensPedido.Count == 0)
            {
                await DisplayAlert("Erro", "Adicione pelo menos um produto ao pedido.", "OK");
                return;
            }

            if (PckMotorista.SelectedItem is not MotoristaItem motoristaSelecionado)
            {
                await DisplayAlert("Erro", "Selecione o motorista responsável.", "OK");
                return;
            }

            var carroSelecionado = PckCarro.SelectedItem as CarroItem;
            var clienteSelecionado = (Cliente)PckCliente.SelectedItem;

            var novoPedido = new
            {
                Cliente = clienteSelecionado.Nome,
                Endereco = TxtEndereco.Text.Trim(),
                Motorista = motoristaSelecionado.Nome,
                MotoristaId = motoristaSelecionado.Id,
                CarroId = carroSelecionado?.Id,
                Observacao = string.IsNullOrWhiteSpace(TxtObservacao.Text) ? null : TxtObservacao.Text.Trim(),
                DataCriacao = DateTime.Now,
                Itens = _itensPedido.Select(i => new
                {
                    Material = i.Material,
                    Quantidade = i.Quantidade,
                    Unidade = i.Unidade
                }).ToList()
            };

            try
            {
                var response = await _httpClient.PostAsJsonAsync($"{BaseUrl}/api/entregas", novoPedido);

                if (response.IsSuccessStatusCode)
                {
                    await DisplayAlert("Sucesso", "Pedido salvo no banco com sucesso!", "OK");
                    await Navigation.PopAsync();
                }
                else
                {
                    var detalhe = await response.Content.ReadAsStringAsync();
                    await DisplayAlert("Erro da API", $"Falha ao salvar ({(int)response.StatusCode}): {detalhe}", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Erro de Conexão", $"Não foi possível enviar para a API: {ex.Message}", "OK");
            }
        }
    }

    public class MotoristaItem
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("nome")]
        public string Nome { get; set; } = string.Empty;
    }

    public class CarroItem
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("modelo")]
        public string Modelo { get; set; } = string.Empty;

        [JsonPropertyName("cor")]
        public string Cor { get; set; } = string.Empty;

        [JsonPropertyName("placa")]
        public string? Placa { get; set; }

        public string DescricaoCompleta => string.IsNullOrWhiteSpace(Placa)
            ? $"{Modelo} ({Cor})"
            : $"{Modelo} ({Cor}) - {Placa}";
    }

    public class ItemEntregaTemp
    {
        public string Material { get; set; } = string.Empty;
        public string Quantidade { get; set; } = string.Empty;
        public string Unidade { get; set; } = string.Empty;

        public string DescricaoFormatada => $"{Quantidade} {Unidade} - {Material}";
    }
}