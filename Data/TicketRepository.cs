using MiniHelpDesk.Models;

namespace MiniHelpDesk.Data;

/*
klasa: ITicketRepository

opis:
Interfejs repozytorium zgłoszeń. Handlery komend i zapytań korzystają wyłącznie z niego,
więc przechowywanie danych (tu: w pamięci) można łatwo wymienić.

pola / właściwości:
brak
*/
public interface ITicketRepository
{
    Ticket Add(Ticket ticket);
    bool Remove(int id);
    Ticket? GetById(int id);
    IReadOnlyList<Ticket> GetAll();
}

/*
klasa: InMemoryTicketRepository

opis:
Repozytorium przechowujące zgłoszenia wyłącznie w pamięci (lista). Nadaje unikalne Id.

pola / właściwości:
_items, List<Ticket>, przechowywane zgłoszenia
_nextId, int, następny identyfikator do nadania
*/
public class InMemoryTicketRepository : ITicketRepository
{
    private readonly List<Ticket> _items = new();
    private int _nextId = 1;

    /*
    funkcja: Add

    opis:
    Nadaje zgłoszeniu unikalne Id i dodaje je do repozytorium.

    parametry:
    ticket, Ticket, zgłoszenie do zapisania

    zwraca:
    Ticket, to samo zgłoszenie z nadanym Id
    */
    public Ticket Add(Ticket ticket)
    {
        ticket.Id = _nextId++;
        _items.Add(ticket);
        return ticket;
    }

    /*
    funkcja: Remove

    opis:
    Usuwa zgłoszenie o podanym identyfikatorze.

    parametry:
    id, int, identyfikator zgłoszenia do usunięcia

    zwraca:
    bool, true gdy zgłoszenie istniało i zostało usunięte
    */
    public bool Remove(int id)
    {
        var ticket = GetById(id);
        return ticket is not null && _items.Remove(ticket);
    }

    /*
    funkcja: GetById

    opis:
    Wyszukuje zgłoszenie na podstawie identyfikatora.

    parametry:
    id, int, identyfikator szukanego zgłoszenia

    zwraca:
    Ticket?, znalezione zgłoszenie lub null
    */
    public Ticket? GetById(int id)
    {
        return _items.FirstOrDefault(t => t.Id == id);
    }

    /*
    funkcja: GetAll

    opis:
    Zwraca kopię listy wszystkich zgłoszeń (w kolejności dodania).

    parametry:
    brak

    zwraca:
    IReadOnlyList<Ticket>, lista wszystkich zgłoszeń
    */
    public IReadOnlyList<Ticket> GetAll()
    {
        return _items.ToList();
    }
}
