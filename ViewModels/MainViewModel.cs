using System.Collections.ObjectModel;
using System.Windows.Input;
using MiniHelpDesk.Cqrs;
using MiniHelpDesk.Models;
using MiniHelpDesk.Validation;

namespace MiniHelpDesk.ViewModels;

/*
klasa: MainViewModel

opis:
ViewModel głównego ekranu, wspólny dla Windows i Androida. Przechowuje stan formularza,
listę zgłoszeń (ObservableCollection) i liczniki. Wszystkie zmiany danych wysyła jako komendy
przez CommandBus, a odczyt wykonuje przez QueryBus. Waliduje pola w trakcie wpisywania.

pola / właściwości:
Tickets, ObservableCollection<Ticket>, lista zgłoszeń widoczna w CollectionView
Priorities, IList<string>, priorytety do wyboru w formularzu
FormName, string, wpisywana nazwa zgłoszenia
FormDescription, string, wpisywany opis zgłoszenia
FormPriority, string?, wybrany priorytet (null gdy niewybrany)
NameError, string, komunikat błędu pola nazwy (pusty gdy brak błędu)
DescriptionError, string, komunikat błędu pola opisu
PriorityError, string, komunikat błędu pola priorytetu
Feedback, string, komunikat o wyniku ostatniej operacji
TotalCount, int, liczba wszystkich zgłoszeń
OpenCount, int, liczba zgłoszeń niezakończonych
IsEditing, bool, true gdy formularz edytuje istniejące zgłoszenie
FormTitle, string, nagłówek formularza (dodawanie lub edycja)
SaveButtonText, string, tekst przycisku zapisu
SaveCommand, ICommand, dodaje zgłoszenie lub zapisuje edycję
CancelEditCommand, ICommand, anuluje edycję i czyści formularz
EditCommand, ICommand, wczytuje zgłoszenie do formularza w celu edycji
DeleteCommand, ICommand, usuwa zgłoszenie
MarkNewCommand, ICommand, ustawia status "Nowe"
MarkInProgressCommand, ICommand, ustawia status "W trakcie"
MarkClosedCommand, ICommand, ustawia status "Zamknięte"
*/
public class MainViewModel : ObservableObject
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;

    private string _formName = "";
    private string _formDescription = "";
    private string? _formPriority;
    private bool _nameTouched;
    private bool _descriptionTouched;
    private bool _priorityTouched;
    private string _nameError = "";
    private string _descriptionError = "";
    private string _priorityError = "";
    private string _feedback = "";
    private int _totalCount;
    private int _openCount;
    private Ticket? _editingTicket;

    public ObservableCollection<Ticket> Tickets { get; } = new();

    public IList<string> Priorities { get; } = TicketPriorities.All.ToList();

    public ICommand SaveCommand { get; }
    public ICommand CancelEditCommand { get; }
    public ICommand EditCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand MarkNewCommand { get; }
    public ICommand MarkInProgressCommand { get; }
    public ICommand MarkClosedCommand { get; }

    public MainViewModel(ICommandBus commandBus, IQueryBus queryBus)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;

        SaveCommand = new Command(Save);
        CancelEditCommand = new Command(CancelEdit);
        EditCommand = new Command<Ticket>(StartEdit);
        DeleteCommand = new Command<Ticket>(Delete);
        MarkNewCommand = new Command<Ticket>(t => ChangeStatus(t, TicketStatuses.New));
        MarkInProgressCommand = new Command<Ticket>(t => ChangeStatus(t, TicketStatuses.InProgress));
        MarkClosedCommand = new Command<Ticket>(t => ChangeStatus(t, TicketStatuses.Closed));

        foreach (var ticket in _queryBus.Ask(new GetAllTicketsQuery()))
        {
            Tickets.Add(ticket);
        }

        RefreshCounts();
    }

    public string FormName
    {
        get => _formName;
        set
        {
            if (SetProperty(ref _formName, value))
            {
                _nameTouched = true;
                UpdateValidation();
            }
        }
    }

    public string FormDescription
    {
        get => _formDescription;
        set
        {
            if (SetProperty(ref _formDescription, value))
            {
                _descriptionTouched = true;
                UpdateValidation();
            }
        }
    }

    public string? FormPriority
    {
        get => _formPriority;
        set
        {
            if (SetProperty(ref _formPriority, value))
            {
                _priorityTouched = true;
                UpdateValidation();
            }
        }
    }

    public string NameError
    {
        get => _nameError;
        private set
        {
            if (SetProperty(ref _nameError, value))
            {
                OnPropertyChanged(nameof(HasNameError));
            }
        }
    }

    public string DescriptionError
    {
        get => _descriptionError;
        private set
        {
            if (SetProperty(ref _descriptionError, value))
            {
                OnPropertyChanged(nameof(HasDescriptionError));
            }
        }
    }

    public string PriorityError
    {
        get => _priorityError;
        private set
        {
            if (SetProperty(ref _priorityError, value))
            {
                OnPropertyChanged(nameof(HasPriorityError));
            }
        }
    }

    public bool HasNameError => !string.IsNullOrEmpty(_nameError);
    public bool HasDescriptionError => !string.IsNullOrEmpty(_descriptionError);
    public bool HasPriorityError => !string.IsNullOrEmpty(_priorityError);

    public string Feedback
    {
        get => _feedback;
        private set => SetProperty(ref _feedback, value);
    }

    public int TotalCount
    {
        get => _totalCount;
        private set => SetProperty(ref _totalCount, value);
    }

    public int OpenCount
    {
        get => _openCount;
        private set => SetProperty(ref _openCount, value);
    }

    public bool IsEditing => _editingTicket is not null;
    public string FormTitle => IsEditing ? "Edytuj zgłoszenie" : "Nowe zgłoszenie";
    public string SaveButtonText => IsEditing ? "Zapisz zmiany" : "Dodaj zgłoszenie";

    /*
    funkcja: Save

    opis:
    Wysyła komendę dodania (AddTicketCommand) albo edycji (EditTicketCommand), zależnie od trybu
    formularza. Przy błędnych danych pokazuje komunikaty przy polach i niczego nie zapisuje.
    Po sukcesie aktualizuje listę bez jej przebudowy, czyści formularz i odświeża liczniki.

    parametry:
    brak

    zwraca:
    void, nic nie zwraca
    */
    private void Save()
    {
        _nameTouched = _descriptionTouched = _priorityTouched = true;
        UpdateValidation();

        if (_editingTicket is null)
        {
            var result = _commandBus.Send(new AddTicketCommand(FormName, FormDescription, FormPriority));
            if (!result.Success)
            {
                ShowErrors(result);
                return;
            }

            var created = _queryBus.Ask(new GetTicketByIdQuery(result.TicketId!.Value));
            if (created is not null)
            {
                Tickets.Add(created);
            }

            Feedback = "Dodano zgłoszenie.";
        }
        else
        {
            var result = _commandBus.Send(
                new EditTicketCommand(_editingTicket.Id, FormName, FormDescription, FormPriority));
            if (!result.Success)
            {
                ShowErrors(result);
                return;
            }

            Feedback = "Zapisano zmiany.";
        }

        ResetForm();
        RefreshCounts();
    }

    /*
    funkcja: StartEdit

    opis:
    Przełącza formularz w tryb edycji i wczytuje do niego dane wybranego zgłoszenia.

    parametry:
    ticket, Ticket?, zgłoszenie wybrane do edycji

    zwraca:
    void, nic nie zwraca
    */
    private void StartEdit(Ticket? ticket)
    {
        if (ticket is null)
        {
            return;
        }

        _editingTicket = ticket;
        _formName = ticket.Name;
        _formDescription = ticket.Description;
        _formPriority = ticket.Priority;
        _nameTouched = _descriptionTouched = _priorityTouched = false;
        Feedback = "";
        NotifyFormChanged();
    }

    /*
    funkcja: CancelEdit

    opis:
    Anuluje edycję i przywraca pusty formularz dodawania.

    parametry:
    brak

    zwraca:
    void, nic nie zwraca
    */
    private void CancelEdit()
    {
        ResetForm();
        Feedback = "";
    }

    /*
    funkcja: Delete

    opis:
    Wysyła DeleteTicketCommand i po sukcesie usuwa zgłoszenie z listy oraz odświeża liczniki.

    parametry:
    ticket, Ticket?, zgłoszenie do usunięcia

    zwraca:
    void, nic nie zwraca
    */
    private void Delete(Ticket? ticket)
    {
        if (ticket is null)
        {
            return;
        }

        var result = _commandBus.Send(new DeleteTicketCommand(ticket.Id));
        if (!result.Success)
        {
            Feedback = result.Error ?? "Nie udało się usunąć zgłoszenia.";
            return;
        }

        Tickets.Remove(ticket);
        if (ReferenceEquals(_editingTicket, ticket))
        {
            ResetForm();
        }

        Feedback = "Usunięto zgłoszenie.";
        RefreshCounts();
    }

    /*
    funkcja: ChangeStatus

    opis:
    Wysyła ChangeTicketStatusCommand. Lista nie jest czyszczona ani wypełniana ponownie:
    widok zmienia się dzięki PropertyChanged zgłoszenia. Odświeżane są tylko liczniki.

    parametry:
    ticket, Ticket?, zgłoszenie, którego status się zmienia
    status, string, nowy status

    zwraca:
    void, nic nie zwraca
    */
    private void ChangeStatus(Ticket? ticket, string status)
    {
        if (ticket is null)
        {
            return;
        }

        var result = _commandBus.Send(new ChangeTicketStatusCommand(ticket.Id, status));
        if (!result.Success)
        {
            Feedback = result.Error ?? "Nie udało się zmienić statusu.";
            return;
        }

        RefreshCounts();
    }

    /*
    funkcja: RefreshCounts

    opis:
    Pobiera liczniki przez GetTicketCountsQuery i aktualizuje TotalCount oraz OpenCount.

    parametry:
    brak

    zwraca:
    void, nic nie zwraca
    */
    private void RefreshCounts()
    {
        var counts = _queryBus.Ask(new GetTicketCountsQuery());
        TotalCount = counts.Total;
        OpenCount = counts.Open;
    }

    /*
    funkcja: UpdateValidation

    opis:
    Aktualizuje komunikaty błędów pól. Błąd pojawia się dopiero po pierwszej zmianie
    danego pola (lub po próbie zapisu), a znika od razu po poprawieniu wartości.

    parametry:
    brak

    zwraca:
    void, nic nie zwraca
    */
    private void UpdateValidation()
    {
        NameError = _nameTouched ? TicketValidator.ValidateName(_formName) ?? "" : "";
        DescriptionError = _descriptionTouched ? TicketValidator.ValidateDescription(_formDescription) ?? "" : "";
        PriorityError = _priorityTouched ? TicketValidator.ValidatePriority(_formPriority) ?? "" : "";
    }

    /*
    funkcja: ShowErrors

    opis:
    Pokazuje błędy zwrócone przez handler komendy przy odpowiednich polach formularza.

    parametry:
    result, CommandResult, wynik niepoprawnie zakończonej komendy

    zwraca:
    void, nic nie zwraca
    */
    private void ShowErrors(CommandResult result)
    {
        if (result.Validation is { } validation)
        {
            NameError = validation.NameError ?? "";
            DescriptionError = validation.DescriptionError ?? "";
            PriorityError = validation.PriorityError ?? "";
            Feedback = "Popraw błędy w formularzu.";
        }
        else
        {
            Feedback = result.Error ?? "Operacja nie powiodła się.";
        }
    }

    /*
    funkcja: ResetForm

    opis:
    Czyści formularz, wychodzi z trybu edycji i usuwa komunikaty błędów.

    parametry:
    brak

    zwraca:
    void, nic nie zwraca
    */
    private void ResetForm()
    {
        _editingTicket = null;
        _formName = "";
        _formDescription = "";
        _formPriority = null;
        _nameTouched = _descriptionTouched = _priorityTouched = false;
        NotifyFormChanged();
    }

    /*
    funkcja: NotifyFormChanged

    opis:
    Powiadamia widok o zmianie wszystkich właściwości formularza po ustawieniu pól prywatnych.

    parametry:
    brak

    zwraca:
    void, nic nie zwraca
    */
    private void NotifyFormChanged()
    {
        OnPropertyChanged(nameof(FormName));
        OnPropertyChanged(nameof(FormDescription));
        OnPropertyChanged(nameof(FormPriority));
        OnPropertyChanged(nameof(IsEditing));
        OnPropertyChanged(nameof(FormTitle));
        OnPropertyChanged(nameof(SaveButtonText));
        UpdateValidation();
    }
}
