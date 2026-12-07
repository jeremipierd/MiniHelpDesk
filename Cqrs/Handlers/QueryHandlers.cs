using MiniHelpDesk.Data;
using MiniHelpDesk.Models;

namespace MiniHelpDesk.Cqrs.Handlers;

/*
klasa: GetAllTicketsHandler

opis:
Obsługuje GetAllTicketsQuery: zwraca wszystkie zgłoszenia z repozytorium (tylko odczyt).

pola / właściwości:
_repository, ITicketRepository, repozytorium zgłoszeń
*/
public class GetAllTicketsHandler : IQueryHandler<GetAllTicketsQuery, IReadOnlyList<Ticket>>
{
    private readonly ITicketRepository _repository;

    public GetAllTicketsHandler(ITicketRepository repository)
    {
        _repository = repository;
    }

    /*
    funkcja: Handle

    opis:
    Zwraca listę wszystkich zgłoszeń.

    parametry:
    query, GetAllTicketsQuery, zapytanie o wszystkie zgłoszenia

    zwraca:
    IReadOnlyList<Ticket>, lista zgłoszeń
    */
    public IReadOnlyList<Ticket> Handle(GetAllTicketsQuery query)
    {
        return _repository.GetAll();
    }
}

/*
klasa: GetTicketByIdHandler

opis:
Obsługuje GetTicketByIdQuery: zwraca jedno zgłoszenie lub null.

pola / właściwości:
_repository, ITicketRepository, repozytorium zgłoszeń
*/
public class GetTicketByIdHandler : IQueryHandler<GetTicketByIdQuery, Ticket?>
{
    private readonly ITicketRepository _repository;

    public GetTicketByIdHandler(ITicketRepository repository)
    {
        _repository = repository;
    }

    /*
    funkcja: Handle

    opis:
    Wyszukuje zgłoszenie po identyfikatorze.

    parametry:
    query, GetTicketByIdQuery, zapytanie z Id zgłoszenia

    zwraca:
    Ticket?, znalezione zgłoszenie lub null
    */
    public Ticket? Handle(GetTicketByIdQuery query)
    {
        return _repository.GetById(query.Id);
    }
}

/*
klasa: GetTicketCountsHandler

opis:
Obsługuje GetTicketCountsQuery: liczy wszystkie oraz niezakończone zgłoszenia.

pola / właściwości:
_repository, ITicketRepository, repozytorium zgłoszeń
*/
public class GetTicketCountsHandler : IQueryHandler<GetTicketCountsQuery, TicketCounts>
{
    private readonly ITicketRepository _repository;

    public GetTicketCountsHandler(ITicketRepository repository)
    {
        _repository = repository;
    }

    /*
    funkcja: Handle

    opis:
    Zlicza wszystkie zgłoszenia i te, których status jest inny niż "Zamknięte".

    parametry:
    query, GetTicketCountsQuery, zapytanie o liczniki

    zwraca:
    TicketCounts, liczba wszystkich i niezakończonych zgłoszeń
    */
    public TicketCounts Handle(GetTicketCountsQuery query)
    {
        var all = _repository.GetAll();
        var open = all.Count(t => t.Status != TicketStatuses.Closed);
        return new TicketCounts(all.Count, open);
    }
}
