namespace CVCEntregas.Mobile;

public partial class App : Application
{
    public App(IServiceProvider serviceProvider)
    {
        InitializeComponent();

        // Resolve a LoginPage de forma segura pelo contentor
        MainPage = serviceProvider.GetRequiredService<Views.LoginPage>();
    }
}