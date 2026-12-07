namespace MiniHelpDesk.Models;

/*
klasa: TicketPriorities

opis:
Stałe z dopuszczalnymi priorytetami zgłoszenia oraz ich lista do wyboru w formularzu.

pola / właściwości:
Low, string, priorytet "Niski"
Medium, string, priorytet "Średni"
High, string, priorytet "Wysoki"
All, IReadOnlyList<string>, lista wszystkich priorytetów
*/
public static class TicketPriorities
{
    public const string Low = "Niski";
    public const string Medium = "Średni";
    public const string High = "Wysoki";

    public static readonly IReadOnlyList<string> All = new[] { Low, Medium, High };
}

/*
klasa: TicketStatuses

opis:
Stałe z dopuszczalnymi statusami zgłoszenia oraz ich lista.

pola / właściwości:
New, string, status "Nowe" (domyślny dla nowego zgłoszenia)
InProgress, string, status "W trakcie"
Closed, string, status "Zamknięte"
All, IReadOnlyList<string>, lista wszystkich statusów
*/
public static class TicketStatuses
{
    public const string New = "Nowe";
    public const string InProgress = "W trakcie";
    public const string Closed = "Zamknięte";

    public static readonly IReadOnlyList<string> All = new[] { New, InProgress, Closed };
}

/*
klasa: Ticket

opis:
Przechowuje dane pojedynczego zgłoszenia technicznego. Dziedziczy po ObservableObject,
dzięki czemu zmiana nazwy, opisu, priorytetu lub statusu jest od razu widoczna w interfejsie.

pola / właściwości:
Id, int, unikalny identyfikator zgłoszenia (nadawany przez repozytorium)
Name, string, nazwa problemu
Description, string, opis problemu
Priority, string, priorytet (Niski / Średni / Wysoki)
Status, string, aktualny status (Nowe / W trakcie / Zamknięte)
*/
public class Ticket : ObservableObject
{
    private string _name = "";
    private string _description = "";
    private string _priority = TicketPriorities.Medium;
    private string _status = TicketStatuses.New;

    public int Id { get; set; }

    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    public string Description
    {
        get => _description;
        set => SetProperty(ref _description, value);
    }

    public string Priority
    {
        get => _priority;
        set => SetProperty(ref _priority, value);
    }

    public string Status
    {
        get => _status;
        set => SetProperty(ref _status, value);
    }
}
