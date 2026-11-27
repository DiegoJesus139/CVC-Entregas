using System;
using Microsoft.Maui.Controls;

namespace CVCEntregas.Mobile.Views
{
    public partial class LoginPage : ContentPage
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private async void OnEntrarClicked(object sender, EventArgs e)
        {
            try
            {
                string usuario = TxtUsuario.Text?.Trim() ?? "";
                string senha = TxtSenha.Text?.Trim() ?? "";

                if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(senha))
                {
                    await DisplayAlert("Atenção", "Por favor, preencha o usuário e a senha.", "OK");
                    return;
                }

                // Validação de Admin
                if (usuario.Equals("admin", StringComparison.OrdinalIgnoreCase) && senha == "123")
                {
                    Application.Current!.MainPage = new NavigationPage(new InicioPage());
                }
                else
                {
                    await DisplayAlert("Acesso Negado", "Usuário ou senha incorretos!", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Erro", $"Detalhe do erro: {ex.Message}", "OK");
            }
        }
    }
}