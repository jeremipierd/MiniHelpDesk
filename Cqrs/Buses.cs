namespace MiniHelpDesk.Cqrs;

/*
klasa: ICommandHandler

opis:
Interfejs handlera komendy. Handler zawiera całą logikę wykonania jednej komendy.

pola / właściwości:
brak
*/
public interface ICommandHandler<in TCommand> where TCommand : IAppCommand
{
    CommandResult Handle(TCommand command);
}

/*
klasa: IQueryHandler

opis:
Interfejs handlera zapytania. Handler tylko odczytuje dane i niczego nie zmienia.

pola / właściwości:
brak
*/
public interface IQueryHandler<TQuery, TResult> where TQuery : IAppQuery<TResult>
{
    TResult Handle(TQuery query);
}

/*
klasa: ICommandBus

opis:
Interfejs magistrali komend. ViewModel zna tylko ten interfejs, a nie konkretne handlery.

pola / właściwości:
brak
*/
public interface ICommandBus
{
    CommandResult Send<TCommand>(TCommand command) where TCommand : IAppCommand;
}

/*
klasa: IQueryBus

opis:
Interfejs magistrali zapytań.

pola / właściwości:
brak
*/
public interface IQueryBus
{
    TResult Ask<TResult>(IAppQuery<TResult> query);
}

/*
klasa: CommandBus

opis:
Prosty Command Bus. Przechowuje słownik "typ komendy -> handler" i przekazuje
wysłaną komendę do właściwego handlera.

pola / właściwości:
_handlers, Dictionary<Type, Func<IAppCommand, CommandResult>>, zarejestrowane handlery
*/
public class CommandBus : ICommandBus
{
    private readonly Dictionary<Type, Func<IAppCommand, CommandResult>> _handlers = new();

    /*
    funkcja: Register

    opis:
    Rejestruje handler dla danego typu komendy (nadpisuje poprzedni handler tego typu).

    parametry:
    handler, ICommandHandler<TCommand>, handler obsługujący komendę

    zwraca:
    void, nic nie zwraca
    */
    public void Register<TCommand>(ICommandHandler<TCommand> handler) where TCommand : IAppCommand
    {
        _handlers[typeof(TCommand)] = command => handler.Handle((TCommand)command);
    }

    /*
    funkcja: Send

    opis:
    Wysyła komendę do zarejestrowanego handlera i zwraca jego wynik.
    Gdy handler nie jest zarejestrowany, zgłasza InvalidOperationException.

    parametry:
    command, TCommand, wysyłana komenda

    zwraca:
    CommandResult, wynik wykonania komendy
    */
    public CommandResult Send<TCommand>(TCommand command) where TCommand : IAppCommand
    {
        ArgumentNullException.ThrowIfNull(command);

        if (!_handlers.TryGetValue(typeof(TCommand), out var handler))
        {
            throw new InvalidOperationException($"Brak handlera dla komendy {typeof(TCommand).Name}.");
        }

        return handler(command);
    }
}

/*
klasa: QueryBus

opis:
Prosty Query Bus. Przekazuje zapytanie do zarejestrowanego handlera i zwraca wynik odczytu.

pola / właściwości:
_handlers, Dictionary<Type, Func<object, object?>>, zarejestrowane handlery zapytań
*/
public class QueryBus : IQueryBus
{
    private readonly Dictionary<Type, Func<object, object?>> _handlers = new();

    /*
    funkcja: Register

    opis:
    Rejestruje handler dla danego typu zapytania.

    parametry:
    handler, IQueryHandler<TQuery, TResult>, handler obsługujący zapytanie

    zwraca:
    void, nic nie zwraca
    */
    public void Register<TQuery, TResult>(IQueryHandler<TQuery, TResult> handler)
        where TQuery : IAppQuery<TResult>
    {
        _handlers[typeof(TQuery)] = query => handler.Handle((TQuery)query);
    }

    /*
    funkcja: Ask

    opis:
    Wysyła zapytanie do zarejestrowanego handlera i zwraca wynik.
    Gdy handler nie jest zarejestrowany, zgłasza InvalidOperationException.

    parametry:
    query, IAppQuery<TResult>, wysyłane zapytanie

    zwraca:
    TResult, wynik zapytania
    */
    public TResult Ask<TResult>(IAppQuery<TResult> query)
    {
        ArgumentNullException.ThrowIfNull(query);

        if (!_handlers.TryGetValue(query.GetType(), out var handler))
        {
            throw new InvalidOperationException($"Brak handlera dla zapytania {query.GetType().Name}.");
        }

        return (TResult)handler(query)!;
    }
}
