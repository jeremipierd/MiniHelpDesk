using MiniHelpDesk.Models;
using MiniHelpDesk.Validation;

namespace MiniHelpDesk.Cqrs;

/*
klasa: IAppCommand

opis:
Interfejs znacznik (marker) dla komend CQRS, czyli operacji zmieniających dane.

pola / właściwości:
brak
*/
public interface IAppCommand
{
}

/*
klasa: IAppQuery

opis:
Interfejs znacznik dla zapytań CQRS (Queries), czyli operacji tylko do odczytu.
Parametr TResult określa typ zwracanego wyniku.

pola / właściwości:
brak
*/
public interface IAppQuery<TResult>
{
}

/*
klasa: AddTicketCommand

opis:
Komenda dodania nowego zgłoszenia. Nowe zgłoszenie dostaje status "Nowe".

pola / właściwości:
Name, string, nazwa zgłoszenia
Description, string, opis zgłoszenia
Priority, string?, wybrany priorytet (null gdy niewybrany)
*/
public record AddTicketCommand(string Name, string Description, string? Priority) : IAppCommand;

/*
klasa: DeleteTicketCommand

opis:
Komenda usunięcia zgłoszenia o podanym identyfikatorze.

pola / właściwości:
Id, int, identyfikator usuwanego zgłoszenia
*/
public record DeleteTicketCommand(int Id) : IAppCommand;

/*
klasa: ChangeTicketStatusCommand

opis:
Komenda zmiany statusu zgłoszenia na Nowe, W trakcie lub Zamknięte.

pola / właściwości:
Id, int, identyfikator zgłoszenia
NewStatus, string, nowy status
*/
public record ChangeTicketStatusCommand(int Id, string NewStatus) : IAppCommand;

/*
klasa: EditTicketCommand

opis:
Komenda edycji nazwy, opisu i priorytetu istniejącego zgłoszenia.

pola / właściwości:
Id, int, identyfikator edytowanego zgłoszenia
Name, string, nowa nazwa
Description, string, nowy opis
Priority, string?, nowy priorytet
*/
public record EditTicketCommand(int Id, string Name, string Description, string? Priority) : IAppCommand;

/*
klasa: GetAllTicketsQuery

opis:
Zapytanie o listę wszystkich zgłoszeń.

pola / właściwości:
brak
*/
public record GetAllTicketsQuery : IAppQuery<IReadOnlyList<Ticket>>;

/*
klasa: GetTicketByIdQuery

opis:
Zapytanie o pojedyncze zgłoszenie na podstawie identyfikatora (null gdy nie istnieje).

pola / właściwości:
Id, int, identyfikator szukanego zgłoszenia
*/
public record GetTicketByIdQuery(int Id) : IAppQuery<Ticket?>;

/*
klasa: GetTicketCountsQuery

opis:
Zapytanie o liczniki: wszystkie zgłoszenia oraz zgłoszenia niezakończone.

pola / właściwości:
brak
*/
public record GetTicketCountsQuery : IAppQuery<TicketCounts>;

/*
klasa: TicketCounts

opis:
Wynik zapytania GetTicketCountsQuery.

pola / właściwości:
Total, int, liczba wszystkich zgłoszeń
Open, int, liczba zgłoszeń niezakończonych (status inny niż Zamknięte)
*/
public record TicketCounts(int Total, int Open);

/*
klasa: CommandResult

opis:
Wynik wykonania komendy: informacja o powodzeniu, błędzie ogólnym, błędach walidacji
oraz (dla dodawania) identyfikatorze utworzonego zgłoszenia.

pola / właściwości:
Success, bool, true gdy komenda została wykonana
Error, string?, ogólny komunikat błędu
Validation, TicketValidationResult?, szczegółowe błędy pól (przy niepoprawnych danych)
TicketId, int?, identyfikator utworzonego zgłoszenia
*/
public class CommandResult
{
    public bool Success { get; private init; }
    public string? Error { get; private init; }
    public TicketValidationResult? Validation { get; private init; }
    public int? TicketId { get; private init; }

    /*
    funkcja: Ok

    opis:
    Tworzy wynik oznaczający powodzenie komendy.

    parametry:
    ticketId, int?, identyfikator utworzonego zgłoszenia (opcjonalnie)

    zwraca:
    CommandResult, wynik z Success = true
    */
    public static CommandResult Ok(int? ticketId = null) => new() { Success = true, TicketId = ticketId };

    /*
    funkcja: Fail

    opis:
    Tworzy wynik oznaczający niepowodzenie komendy z komunikatem.

    parametry:
    error, string, komunikat błędu

    zwraca:
    CommandResult, wynik z Success = false
    */
    public static CommandResult Fail(string error) => new() { Success = false, Error = error };

    /*
    funkcja: Invalid

    opis:
    Tworzy wynik oznaczający odrzucenie komendy z powodu niepoprawnych danych.

    parametry:
    validation, TicketValidationResult, błędy poszczególnych pól

    zwraca:
    CommandResult, wynik z Success = false i uzupełnioną walidacją
    */
    public static CommandResult Invalid(TicketValidationResult validation) =>
        new() { Success = false, Error = "Dane zgłoszenia są niepoprawne.", Validation = validation };
}
