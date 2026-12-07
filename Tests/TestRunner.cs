using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MiniHelpDesk.Tests;

/*
klasa: TestRunResult

opis:
Wynik uruchomienia pojedynczego testu przez własny runner.

pola / właściwości:
Name, string, nazwa testu w formie Klasa.Metoda
Passed, bool, true gdy test zakończył się powodzeniem
Message, string, komunikat błędu asercji lub wyjątku (pusty dla testu zaliczonego)
Display, string, tekst do wyświetlenia na liście (znacznik i nazwa)
HasMessage, bool, true gdy istnieje komunikat do pokazania
*/
public record TestRunResult(string Name, bool Passed, string Message)
{
    public string Display => (Passed ? "✔ " : "✘ ") + Name;
    public bool HasMessage => !string.IsNullOrEmpty(Message);
}

/*
klasa: TestRunner

opis:
Prosty własny runner testów MSTest uruchamiany z aplikacji (zamiast dotnet test).
Przy pomocy refleksji znajduje klasy z atrybutem [TestClass] oraz metody z [TestMethod],
tworzy nową instancję klasy dla każdego testu, wywołuje metodę i zbiera wyniki.
Nieudana asercja MSTest (AssertFailedException) oznacza test niezaliczony.

pola / właściwości:
brak
*/
public static class TestRunner
{
    /*
    funkcja: RunAll

    opis:
    Uruchamia wszystkie testy MSTest z asemblera aplikacji.

    parametry:
    brak

    zwraca:
    IReadOnlyList<TestRunResult>, wyniki wszystkich testów
    */
    public static IReadOnlyList<TestRunResult> RunAll()
    {
        return RunAll(typeof(TestRunner).Assembly);
    }

    /*
    funkcja: RunAll

    opis:
    Uruchamia wszystkie testy MSTest z podanego asemblera.

    parametry:
    assembly, Assembly, asembler przeszukiwany w poszukiwaniu klas [TestClass]

    zwraca:
    IReadOnlyList<TestRunResult>, wyniki wszystkich testów
    */
    public static IReadOnlyList<TestRunResult> RunAll(Assembly assembly)
    {
        var results = new List<TestRunResult>();

        var testClasses = assembly.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && t.GetCustomAttribute<TestClassAttribute>() is not null)
            .OrderBy(t => t.Name);

        foreach (var type in testClasses)
        {
            var methods = type.GetMethods(BindingFlags.Public | BindingFlags.Instance)
                .Where(m => m.GetCustomAttribute<TestMethodAttribute>() is not null)
                .OrderBy(m => m.Name);

            foreach (var method in methods)
            {
                results.Add(RunSingle(type, method));
            }
        }

        return results;
    }

    /*
    funkcja: RunSingle

    opis:
    Uruchamia jeden test: tworzy instancję klasy testowej i wywołuje metodę testową.
    Wyjątek zgłoszony przez test (np. AssertFailedException) zamienia na wynik niezaliczony.

    parametry:
    type, Type, klasa testowa
    method, MethodInfo, metoda testowa

    zwraca:
    TestRunResult, wynik tego testu
    */
    private static TestRunResult RunSingle(Type type, MethodInfo method)
    {
        var name = $"{type.Name}.{method.Name}";

        try
        {
            var instance = Activator.CreateInstance(type);
            method.Invoke(instance, null);
            return new TestRunResult(name, true, "");
        }
        catch (TargetInvocationException ex) when (ex.InnerException is not null)
        {
            return new TestRunResult(name, false, ex.InnerException.Message);
        }
        catch (Exception ex)
        {
            return new TestRunResult(name, false, ex.Message);
        }
    }
}
