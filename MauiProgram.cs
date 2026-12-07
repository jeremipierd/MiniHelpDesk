using MiniHelpDesk.Cqrs;
using MiniHelpDesk.Infrastructure;
using MiniHelpDesk.ViewModels;
using MiniHelpDesk.Views;

namespace MiniHelpDesk;

/*
klasa: MauiProgram

opis:
Punkt startowy aplikacji MAUI (wspólny dla Windows i Androida). Konfiguruje aplikację
i rejestruje w kontenerze zależności logikę CQRS, ViewModele i strony.

pola / właściwości:
brak
*/
public static class MauiProgram
{
    /*
    funkcja: CreateMauiApp

    opis:
    Tworzy i konfiguruje obiekt aplikacji MAUI oraz rejestruje usługi.

    parametry:
    brak

    zwraca:
    MauiApp, skonfigurowana aplikacja
    */
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();

        var context = HelpDeskComposition.Create();
        builder.Services.AddSingleton(context.Repository);
        builder.Services.AddSingleton<ICommandBus>(context.CommandBus);
        builder.Services.AddSingleton<IQueryBus>(context.QueryBus);

        builder.Services.AddSingleton<MainViewModel>();
        builder.Services.AddTransient<TestsViewModel>();

        builder.Services.AddSingleton<AppShell>();
        builder.Services.AddTransient<MainPage>();
        builder.Services.AddTransient<TestsPage>();

        return builder.Build();
    }
}
