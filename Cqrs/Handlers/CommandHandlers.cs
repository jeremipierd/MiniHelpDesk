using MiniHelpDesk.Data;
using MiniHelpDesk.Models;
using MiniHelpDesk.Validation;

namespace MiniHelpDesk.Cqrs.Handlers;

/*
klasa: AddTicketHandler

opis:
Obsługuje AddTicketCommand: waliduje dane, a przy poprawnych tworzy zgłoszenie
ze statusem "Nowe" i zapisuje je w repozytorium. Błędnych danych nie zapisuje.

pola / właściwości:
_repository, ITicketRepository, repozytorium zgłoszeń
*/
public class AddTicketHandler : ICommandHandler<AddTicketCommand>
{
    private readonly ITicketRepository _repository;

    public AddTicketHandler(ITicketRepository repository)
    {
        _repository = repository;
    }

    /*
    funkcja: Handle

    opis:
    Waliduje komendę i dodaje nowe zgłoszenie (nazwa i opis są zapisywane bez spacji na brzegach).

    parametry:
    command, AddTicketCommand, dane nowego zgłoszenia

    zwraca:
    CommandResult, sukces z Id nowego zgłoszenia albo błędy walidacji
    */
    public CommandResult Handle(AddTicketCommand command)
    {
        var validation = TicketValidator.Validate(command.Name, command.Description, command.Priority);
        if (!validation.IsValid)
        {
            return CommandResult.Invalid(validation);
        }

        var ticket = new Ticket
        {
            Name = command.Name.Trim(),
            Description = command.Description.Trim(),
            Priority = command.Priority!,
            Status = TicketStatuses.New
        };

        _repository.Add(ticket);
        return CommandResult.Ok(ticket.Id);
    }
}

/*
klasa: DeleteTicketHandler

opis:
Obsługuje DeleteTicketCommand: usuwa wybrane zgłoszenie z repozytorium.

pola / właściwości:
_repository, ITicketRepository, repozytorium zgłoszeń
*/
public class DeleteTicketHandler : ICommandHandler<DeleteTicketCommand>
{
    private readonly ITicketRepository _repository;

    public DeleteTicketHandler(ITicketRepository repository)
    {
        _repository = repository;
    }

    /*
    funkcja: Handle

    opis:
    Usuwa zgłoszenie o podanym Id.

    parametry:
    command, DeleteTicketCommand, komenda z Id zgłoszenia

    zwraca:
    CommandResult, sukces albo błąd gdy zgłoszenie nie istnieje
    */
    public CommandResult Handle(DeleteTicketCommand command)
    {
        return _repository.Remove(command.Id)
            ? CommandResult.Ok()
            : CommandResult.Fail("Nie znaleziono zgłoszenia.");
    }
}

/*
klasa: ChangeTicketStatusHandler

opis:
Obsługuje ChangeTicketStatusCommand: zmienia status zgłoszenia na jeden z dozwolonych.
Zmiana właściwości Status wywołuje PropertyChanged, więc lista nie jest przebudowywana.

pola / właściwości:
_repository, ITicketRepository, repozytorium zgłoszeń
*/
public class ChangeTicketStatusHandler : ICommandHandler<ChangeTicketStatusCommand>
{
    private readonly ITicketRepository _repository;

    public ChangeTicketStatusHandler(ITicketRepository repository)
    {
        _repository = repository;
    }

    /*
    funkcja: Handle

    opis:
    Ustawia nowy status zgłoszenia, o ile status jest dozwolony, a zgłoszenie istnieje.

    parametry:
    command, ChangeTicketStatusCommand, Id zgłoszenia i nowy status

    zwraca:
    CommandResult, sukces albo komunikat błędu
    */
    public CommandResult Handle(ChangeTicketStatusCommand command)
    {
        if (!TicketStatuses.All.Contains(command.NewStatus))
        {
            return CommandResult.Fail("Niedozwolony status zgłoszenia.");
        }

        var ticket = _repository.GetById(command.Id);
        if (ticket is null)
        {
            return CommandResult.Fail("Nie znaleziono zgłoszenia.");
        }

        ticket.Status = command.NewStatus;
        return CommandResult.Ok(ticket.Id);
    }
}

/*
klasa: EditTicketHandler

opis:
Obsługuje EditTicketCommand: po walidacji zmienia nazwę, opis i priorytet istniejącego
zgłoszenia. Przy błędnych danych zgłoszenie pozostaje bez zmian.

pola / właściwości:
_repository, ITicketRepository, repozytorium zgłoszeń
*/
public class EditTicketHandler : ICommandHandler<EditTicketCommand>
{
    private readonly ITicketRepository _repository;

    public EditTicketHandler(ITicketRepository repository)
    {
        _repository = repository;
    }

    /*
    funkcja: Handle

    opis:
    Waliduje nowe dane i aktualizuje zgłoszenie (nazwa i opis bez spacji na brzegach).

    parametry:
    command, EditTicketCommand, Id zgłoszenia oraz nowe dane

    zwraca:
    CommandResult, sukces, błędy walidacji albo błąd braku zgłoszenia
    */
    public CommandResult Handle(EditTicketCommand command)
    {
        var validation = TicketValidator.Validate(command.Name, command.Description, command.Priority);
        if (!validation.IsValid)
        {
            return CommandResult.Invalid(validation);
        }

        var ticket = _repository.GetById(command.Id);
        if (ticket is null)
        {
            return CommandResult.Fail("Nie znaleziono zgłoszenia.");
        }

        ticket.Name = command.Name.Trim();
        ticket.Description = command.Description.Trim();
        ticket.Priority = command.Priority!;
        return CommandResult.Ok(ticket.Id);
    }
}
