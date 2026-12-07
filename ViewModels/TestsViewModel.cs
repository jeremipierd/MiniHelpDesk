using System.Collections.ObjectModel;
using System.Windows.Input;
using MiniHelpDesk.Models;
using MiniHelpDesk.Tests;

namespace MiniHelpDesk.ViewModels;

/*
klasa: TestsViewModel

opis:
ViewModel strony "Testy". Uruchamia własny runner testów MSTest wbudowany w aplikację
i udostępnia wyniki do wyświetlenia.

pola / właściwości:
Results, ObservableCollection<TestRunResult>, wyniki pojedynczych testów
Summary, string, podsumowanie (ile testów zaliczonych)
RunTestsCommand, ICommand, uruchamia wszystkie testy
*/
public class TestsViewModel : ObservableObject
{
    private string _summary = "Naciśnij przycisk, aby uruchomić testy.";

    public ObservableCollection<TestRunResult> Results { get; } = new();

    public string Summary
    {
        get => _summary;
        private set => SetProperty(ref _summary, value);
    }

    public ICommand RunTestsCommand { get; }

    public TestsViewModel()
    {
        RunTestsCommand = new Command(RunTests);
    }

    /*
    funkcja: RunTests

    opis:
    Uruchamia wszystkie testy przez TestRunner, wypełnia listę wyników i buduje podsumowanie.

    parametry:
    brak

    zwraca:
    void, nic nie zwraca
    */
    private void RunTests()
    {
        Results.Clear();
        foreach (var result in TestRunner.RunAll())
        {
            Results.Add(result);
        }

        var passed = Results.Count(r => r.Passed);
        Summary = $"Zaliczone: {passed} / {Results.Count}";
    }
}
