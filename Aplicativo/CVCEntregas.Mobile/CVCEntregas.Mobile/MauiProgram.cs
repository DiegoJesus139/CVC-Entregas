using Microsoft.Extensions.Logging;
using CVCEntregas.Mobile.Views;

namespace CVCEntregas.Mobile;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // Registo explícito de todas as páginas do fluxo
        builder.Services.AddSingleton<LoginPage>();
        builder.Services.AddSingleton<ListaEntregasPage>();
        builder.Services.AddTransient<NovaEntregaPage>();

        return builder.Build();
    }
}