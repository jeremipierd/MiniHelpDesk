using MiniHelpDesk.ViewModels;

namespace MiniHelpDesk.Views;

/*
klasa: TestsPage

opis:
Strona z przyciskiem uruchamiającym testy MSTest wbudowane w aplikację oraz listą wyników.
Cała logika uruchamiania znajduje się w TestsViewModel.

pola / właściwości:
brak
*/
public partial class TestsPage : ContentPage
{
    public TestsPage(TestsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
