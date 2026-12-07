using MiniHelpDesk.Infrastructure;
using MiniHelpDesk.Models;
using MiniHelpDesk.ViewModels;

namespace MiniHelpDesk.Tests;

/*
klasa: TestFactory

opis:
Pomocnicza klasa testów: tworzy świeże, niezależne zestawy logiki i ViewModel dla każdego testu.

pola / właściwości:
brak
*/
internal static class TestFactory
{
    /*
    funkcja: CreateContext

    opis:
    Tworzy nowe repozytorium w pamięci wraz z magistralami komend i zapytań.

    parametry:
    brak

    zwraca:
    HelpDeskContext, nowy zestaw logiki
    */
    public static HelpDeskContext CreateContext()
    {
        return HelpDeskComposition.Create();
    }

    /*
    funkcja: CreateViewModel

    opis:
    Tworzy MainViewModel połączony z nowym zestawem logiki.

    parametry:
    brak

    zwraca:
    MainViewModel, nowy ViewModel z pustą listą zgłoszeń
    */
    public static MainViewModel CreateViewModel()
    {
        var context = CreateContext();
        return new MainViewModel(context.CommandBus, context.QueryBus);
    }

    /*
    funkcja: FillValidForm

    opis:
    Wypełnia formularz ViewModelu poprawnymi danymi (tak jak wpisałby je użytkownik).

    parametry:
    viewModel, MainViewModel, ViewModel do wypełnienia
    name, string, nazwa zgłoszenia

    zwraca:
    void, nic nie zwraca
    */
    public static void FillValidForm(MainViewModel viewModel, string name = "Drukarka")
    {
        viewModel.FormName = name;
        viewModel.FormDescription = "Drukarka w biurze nie drukuje";
        viewModel.FormPriority = TicketPriorities.High;
    }
}
