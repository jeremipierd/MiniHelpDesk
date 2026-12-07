namespace MiniHelpDesk;

/*
klasa: App

opis:
Główna klasa aplikacji MAUI. Tworzy okno z powłoką (AppShell) zawierającą strony
"Zgłoszenia" i "Testy". Ten sam kod działa na Windows i Androidzie.

pola / właściwości:
_shell, AppShell, powłoka aplikacji pobrana z kontenera zależności
*/
public partial class App : Application
{
    private readonly AppShell _shell;

    public App(AppShell shell)
    {
        InitializeComponent();
        _shell = shell;
    }

    /*
    funkcja: CreateWindow

    opis:
    Tworzy okno aplikacji. Na Windows ustawia wygodny rozmiar okna (układ szeroki).

    parametry:
    activationState, IActivationState?, stan aktywacji aplikacji

    zwraca:
    Window, okno aplikacji
    */
    protected override Window CreateWindow(IActivationState? activationState)
    {
        var window = new Window(_shell) { Title = "Mini HelpDesk" };

        if (DeviceInfo.Platform == DevicePlatform.WinUI)
        {
            window.Width = 1000;
            window.Height = 700;
        }

        return window;
    }
}
