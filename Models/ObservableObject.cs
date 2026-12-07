using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MiniHelpDesk.Models;

/*
klasa: ObservableObject

opis:
Klasa bazowa wzorca Observer dla właściwości. Implementuje INotifyPropertyChanged
i powiadamia widok (Binding) o zmianie wartości właściwości, bez odświeżania całej listy.

pola / właściwości:
PropertyChanged, PropertyChangedEventHandler?, zdarzenie wywoływane po zmianie wartości właściwości
*/
public abstract class ObservableObject : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    /*
    funkcja: OnPropertyChanged

    opis:
    Wywołuje zdarzenie PropertyChanged dla wskazanej właściwości.

    parametry:
    propertyName, string?, nazwa zmienionej właściwości (uzupełniana automatycznie przez kompilator)

    zwraca:
    void, nic nie zwraca
    */
    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    /*
    funkcja: SetProperty

    opis:
    Zapisuje nową wartość w polu prywatnym i, jeśli wartość faktycznie się zmieniła,
    powiadamia obserwatorów przez PropertyChanged.

    parametry:
    field, ref T, referencja do pola przechowującego wartość
    value, T, nowa wartość
    propertyName, string?, nazwa właściwości (uzupełniana automatycznie)

    zwraca:
    bool, true gdy wartość się zmieniła, false gdy była taka sama
    */
    protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return false;
        }

        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }
}
