namespace CVCEntregas.Mobile.Views;

public partial class ListaEntregasPage : ContentPage
{
    public ListaEntregasPage(bool isAdmin = false)
    {
        InitializeComponent();

        BtnNovaEntrega.IsVisible = isAdmin;
    }

    private void OnNovaEntregaClicked(object sender, EventArgs e)
    {
        // Redireciona com segurança utilizando NavigationPage para manter a pilha de navegação
        Application.Current!.MainPage = new NavigationPage(new NovaEntregaPage());
    }
}