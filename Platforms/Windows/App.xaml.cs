namespace MiniHelpDesk.WinUI;

/*
klasa: App

opis:
Punkt wejścia aplikacji na Windows (kod platformowy wymagany przez MAUI). Uruchamia wspólną
aplikację przez MauiProgram.CreateMauiApp.

pola / właściwości:
brak
*/
public partial class App : MauiWinUIApplication
{
    public App()
    {
        this.InitializeComponent();
    }

    protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
}
