using Microsoft.VisualStudio.TestTools.UnitTesting;
using MiniHelpDesk.Models;

namespace MiniHelpDesk.Tests;

/*
klasa: ObservableTests

opis:
Testy MSTest wzorca Observer: powiadomienia INotifyPropertyChanged zgłoszenia, aktualizacja
ObservableCollection, liczników oraz walidacji w trakcie wpisywania w MainViewModel.

pola / właściwości:
brak
*/
[TestClass]
public class ObservableTests
{
    [TestMethod]
    public void Ticket_StatusChange_RaisesPropertyChangedOnlyWhenValueChanges()
    {
        var ticket = new Ticket();
        var raised = new List<string?>();
        ticket.PropertyChanged += (_, e) => raised.Add(e.PropertyName);

        ticket.Status = TicketStatuses.Closed;
        ticket.Status = TicketStatuses.Closed;

        Assert.AreEqual(1, raised.Count);
        Assert.AreEqual(nameof(Ticket.Status), raised[0]);
    }

    [TestMethod]
    public void ViewModel_SaveValidForm_AddsTicketToCollectionAndUpdatesCounters()
    {
        var vm = TestFactory.CreateViewModel();
        TestFactory.FillValidForm(vm);

        vm.SaveCommand.Execute(null);

        Assert.AreEqual(1, vm.Tickets.Count);
        Assert.AreEqual(TicketStatuses.New, vm.Tickets[0].Status);
        Assert.AreEqual(1, vm.TotalCount);
        Assert.AreEqual(1, vm.OpenCount);
        Assert.AreEqual("", vm.FormName);
    }

    [TestMethod]
    public void ViewModel_SaveInvalidForm_ShowsErrorsAndDoesNotAdd()
    {
        var vm = TestFactory.CreateViewModel();

        vm.SaveCommand.Execute(null);

        Assert.AreEqual(0, vm.Tickets.Count);
        Assert.IsTrue(vm.HasNameError);
        Assert.IsTrue(vm.HasDescriptionError);
        Assert.IsTrue(vm.HasPriorityError);
    }

    [TestMethod]
    public void ViewModel_TypingTooShortName_ShowsErrorImmediatelyAndClearsItWhenFixed()
    {
        var vm = TestFactory.CreateViewModel();
        Assert.IsFalse(vm.HasNameError);

        vm.FormName = "ab";
        Assert.IsTrue(vm.HasNameError);

        vm.FormName = "abc";
        Assert.IsFalse(vm.HasNameError);
    }

    [TestMethod]
    public void ViewModel_ChangeStatus_NotifiesTicketWithoutRebuildingList()
    {
        var vm = TestFactory.CreateViewModel();
        TestFactory.FillValidForm(vm);
        vm.SaveCommand.Execute(null);
        var ticket = vm.Tickets[0];

        var collectionChanges = 0;
        var statusNotifications = 0;
        vm.Tickets.CollectionChanged += (_, _) => collectionChanges++;
        ticket.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(Ticket.Status))
            {
                statusNotifications++;
            }
        };

        vm.MarkClosedCommand.Execute(ticket);

        Assert.AreEqual(0, collectionChanges);
        Assert.AreEqual(1, statusNotifications);
        Assert.AreSame(ticket, vm.Tickets[0]);
        Assert.AreEqual(TicketStatuses.Closed, ticket.Status);
        Assert.AreEqual(1, vm.TotalCount);
        Assert.AreEqual(0, vm.OpenCount);
    }

    [TestMethod]
    public void ViewModel_Delete_RemovesTicketAndUpdatesCounters()
    {
        var vm = TestFactory.CreateViewModel();
        TestFactory.FillValidForm(vm, "Pierwsze");
        vm.SaveCommand.Execute(null);
        TestFactory.FillValidForm(vm, "Drugie");
        vm.SaveCommand.Execute(null);

        vm.DeleteCommand.Execute(vm.Tickets[0]);

        Assert.AreEqual(1, vm.Tickets.Count);
        Assert.AreEqual("Drugie", vm.Tickets[0].Name);
        Assert.AreEqual(1, vm.TotalCount);
    }

    [TestMethod]
    public void ViewModel_EditTicket_UpdatesSameInstanceAndLeavesEditMode()
    {
        var vm = TestFactory.CreateViewModel();
        TestFactory.FillValidForm(vm, "Stara nazwa");
        vm.SaveCommand.Execute(null);
        var ticket = vm.Tickets[0];

        vm.EditCommand.Execute(ticket);
        Assert.IsTrue(vm.IsEditing);
        Assert.AreEqual("Stara nazwa", vm.FormName);

        vm.FormName = "Nowa nazwa";
        vm.SaveCommand.Execute(null);

        Assert.IsFalse(vm.IsEditing);
        Assert.AreEqual(1, vm.Tickets.Count);
        Assert.AreSame(ticket, vm.Tickets[0]);
        Assert.AreEqual("Nowa nazwa", ticket.Name);
    }

    [TestMethod]
    public void ViewModel_EditWithInvalidName_DoesNotChangeTicket()
    {
        var vm = TestFactory.CreateViewModel();
        TestFactory.FillValidForm(vm, "Stara nazwa");
        vm.SaveCommand.Execute(null);
        var ticket = vm.Tickets[0];

        vm.EditCommand.Execute(ticket);
        vm.FormName = "x";
        vm.SaveCommand.Execute(null);

        Assert.IsTrue(vm.IsEditing);
        Assert.IsTrue(vm.HasNameError);
        Assert.AreEqual("Stara nazwa", ticket.Name);
    }
}
