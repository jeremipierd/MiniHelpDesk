using MiniHelpDesk.Models;

namespace MiniHelpDesk.Validation;

/*
klasa: TicketValidationResult

opis:
Wynik walidacji danych zgłoszenia. Dla każdego pola przechowuje komunikat błędu
albo null, gdy pole jest poprawne.

pola / właściwości:
NameError, string?, komunikat błędu nazwy lub null
DescriptionError, string?, komunikat błędu opisu lub null
PriorityError, string?, komunikat błędu priorytetu lub null
IsValid, bool, true gdy wszystkie pola są poprawne
*/
public class TicketValidationResult
{
    public string? NameError { get; init; }
    public string? DescriptionError { get; init; }
    public string? PriorityError { get; init; }

    public bool IsValid => NameError is null && DescriptionError is null && PriorityError is null;
}

/*
klasa: TicketValidator

opis:
Wspólne reguły walidacji zgłoszenia używane na Windows i Androidzie: w handlerach komend
(blokada zapisu błędnych danych) oraz w ViewModelu (walidacja w trakcie wpisywania).

pola / właściwości:
MinNameLength, int, minimalna długość nazwy po usunięciu spacji (3)
MinDescriptionLength, int, minimalna długość opisu po usunięciu spacji (10)
*/
public static class TicketValidator
{
    public const int MinNameLength = 3;
    public const int MinDescriptionLength = 10;

    /*
    funkcja: ValidateName

    opis:
    Sprawdza, czy nazwa po usunięciu spacji z początku i końca ma minimum 3 znaki.

    parametry:
    name, string?, sprawdzana nazwa

    zwraca:
    string?, komunikat błędu albo null gdy nazwa jest poprawna
    */
    public static string? ValidateName(string? name)
    {
        var trimmed = (name ?? "").Trim();
        return trimmed.Length < MinNameLength
            ? $"Nazwa musi mieć co najmniej {MinNameLength} znaki (po usunięciu spacji)."
            : null;
    }

    /*
    funkcja: ValidateDescription

    opis:
    Sprawdza, czy opis po usunięciu spacji z początku i końca ma minimum 10 znaków.

    parametry:
    description, string?, sprawdzany opis

    zwraca:
    string?, komunikat błędu albo null gdy opis jest poprawny
    */
    public static string? ValidateDescription(string? description)
    {
        var trimmed = (description ?? "").Trim();
        return trimmed.Length < MinDescriptionLength
            ? $"Opis musi mieć co najmniej {MinDescriptionLength} znaków (po usunięciu spacji)."
            : null;
    }

    /*
    funkcja: ValidatePriority

    opis:
    Sprawdza, czy wybrano jeden z dopuszczalnych priorytetów (Niski / Średni / Wysoki).

    parametry:
    priority, string?, wybrany priorytet

    zwraca:
    string?, komunikat błędu albo null gdy priorytet jest poprawny
    */
    public static string? ValidatePriority(string? priority)
    {
        if (string.IsNullOrWhiteSpace(priority) || !TicketPriorities.All.Contains(priority))
        {
            return "Wybierz priorytet zgłoszenia.";
        }

        return null;
    }

    /*
    funkcja: Validate

    opis:
    Waliduje wszystkie pola zgłoszenia naraz i zwraca zbiorczy wynik.

    parametry:
    name, string?, nazwa zgłoszenia
    description, string?, opis zgłoszenia
    priority, string?, priorytet zgłoszenia

    zwraca:
    TicketValidationResult, wynik z komunikatami błędów dla poszczególnych pól
    */
    public static TicketValidationResult Validate(string? name, string? description, string? priority)
    {
        return new TicketValidationResult
        {
            NameError = ValidateName(name),
            DescriptionError = ValidateDescription(description),
            PriorityError = ValidatePriority(priority)
        };
    }
}
