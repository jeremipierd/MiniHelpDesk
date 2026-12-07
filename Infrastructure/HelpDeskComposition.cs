using MiniHelpDesk.Cqrs;
using MiniHelpDesk.Cqrs.Handlers;
using MiniHelpDesk.Data;

namespace MiniHelpDesk.Infrastructure;

/*
klasa: HelpDeskContext

opis:
Zestaw gotowych do użycia elementów logiki: repozytorium oraz magistrale komend i zapytań
z zarejestrowanymi handlerami.

pola / właściwości:
Repository, ITicketRepository, repozytorium zgłoszeń w pamięci
CommandBus, ICommandBus, magistrala komend
QueryBus, IQueryBus, magistrala zapytań
*/
public sealed record HelpDeskContext(ITicketRepository Repository, ICommandBus CommandBus, IQueryBus QueryBus);

/*
klasa: HelpDeskComposition

opis:
Miejsce składania całej logiki (Composition Root): tworzy repozytorium, magistrale
i rejestruje wszystkie handlery. Używane przez aplikację i przez testy.

pola / właściwości:
brak
*/
public static class HelpDeskComposition
{
    /*
    funkcja: Create

    opis:
    Tworzy repozytorium (lub używa podanego) oraz magistrale z zarejestrowanymi handlerami.

    parametry:
    repository, ITicketRepository?, opcjonalne repozytorium; gdy null powstaje nowe w pamięci

    zwraca:
    HelpDeskContext, gotowy zestaw repozytorium i magistral
    */
    public static HelpDeskContext Create(ITicketRepository? repository = null)
    {
        var repo = repository ?? new InMemoryTicketRepository();

        var commandBus = new CommandBus();
        commandBus.Register(new AddTicketHandler(repo));
        commandBus.Register(new DeleteTicketHandler(repo));
        commandBus.Register(new ChangeTicketStatusHandler(repo));
        commandBus.Register(new EditTicketHandler(repo));

        var queryBus = new QueryBus();
        queryBus.Register(new GetAllTicketsHandler(repo));
        queryBus.Register(new GetTicketByIdHandler(repo));
        queryBus.Register(new GetTicketCountsHandler(repo));

        return new HelpDeskContext(repo, commandBus, queryBus);
    }
}
