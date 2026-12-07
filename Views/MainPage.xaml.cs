using MiniHelpDesk.ViewModels;

namespace MiniHelpDesk.Views;

/*
klasa: MainPage

opis:
Główna strona aplikacji. Zawiera wyłącznie logikę widoku: ustawia BindingContext
i dopasowuje układ do szerokości okna (szeroki: formularz obok listy, wąski: formularz nad listą).
Komendy i zapytania obsługuje MainViewModel, a nie code-behind.

pola / właściwości:
_isWide, bool?, aktualnie zastosowany układ (null przed pierwszym układem)
WideLayoutMinWidth, double, minimalna szerokość okna dla układu szerokiego (800)
*/
public partial class MainPage : ContentPage
{
    private const double WideLayoutMinWidth = 800;
    private bool? _isWide;

    public MainPage(MainViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
        SizeChanged += OnPageSizeChanged;
    }

    /*
    funkcja: OnPageSizeChanged

    opis:
    Reaguje na zmianę rozmiaru strony i w razie potrzeby przełącza układ szeroki / wąski.

    parametry:
    sender, object?, nadawca zdarzenia
    e, EventArgs, argumenty zdarzenia

    zwraca:
    void, nic nie zwraca
    */
    private void OnPageSizeChanged(object? sender, EventArgs e)
    {
        if (Width <= 0)
        {
            return;
        }

        var wide = Width >= WideLayoutMinWidth;
        if (_isWide == wide)
        {
            return;
        }

        _isWide = wide;
        ApplyLayout(wide);
    }

    /*
    funkcja: ApplyLayout

    opis:
    Ustawia kolumny i wiersze głównego Grid oraz pozycje formularza i listy.
    Układ szeroki (Windows): formularz po lewej, lista po prawej.
    Układ wąski (Android): formularz u góry, lista pod nim.

    parametry:
    wide, bool, true dla układu szerokiego

    zwraca:
    void, nic nie zwraca
    */
    private void ApplyLayout(bool wide)
    {
        RootGrid.ColumnDefinitions.Clear();
        RootGrid.RowDefinitions.Clear();

        if (wide)
        {
            RootGrid.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(360)));
            RootGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            RootGrid.RowDefinitions.Add(new RowDefinition(GridLength.Star));

            Grid.SetRow(FormPanel, 0);
            Grid.SetColumn(FormPanel, 0);
            Grid.SetRow(ListPanel, 0);
            Grid.SetColumn(ListPanel, 1);
        }
        else
        {
            RootGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            RootGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            RootGrid.RowDefinitions.Add(new RowDefinition(GridLength.Star));

            Grid.SetRow(FormPanel, 0);
            Grid.SetColumn(FormPanel, 0);
            Grid.SetRow(ListPanel, 1);
            Grid.SetColumn(ListPanel, 0);
        }
    }
}
