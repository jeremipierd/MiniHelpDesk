using Microsoft.VisualStudio.TestTools.UnitTesting;
using MiniHelpDesk.Cqrs;
using MiniHelpDesk.Models;

namespace MiniHelpDesk.Tests;

/*
klasa: HandlerTests

opis:
Testy MSTest przepływu CQRS: komenda -> CommandBus -> handler -> repozytorium oraz zapytania.

pola / właściwości:
brak
*/
[TestClass]
public class HandlerTests
{
    [TestMethod]
    public void AddTicket_ValidData_SavesTrimmedTicketWithStatusNew()
    {
        var ctx = TestFactory.CreateContext();

        var result = ctx.CommandBus.Send(
            new AddTicketCommand("  Drukarka  ", "  Drukarka nie drukuje  ", TicketPriorities.High));

        Assert.IsTrue(result.Success);
        var ticket = ctx.QueryBus.Ask(new GetTicketByIdQuery(result.TicketId!.Value));
        Assert.IsNotNull(ticket);
        Assert.AreEqual("Drukarka", ticket.Name);
        Assert.AreEqual("Drukarka nie drukuje", ticket.Description);
        Assert.AreEqual(TicketStatuses.New, ticket.Status);
    }

    [TestMethod]
    public void AddTicket_InvalidData_IsRejectedAndNotSaved()
    {
        var ctx = TestFactory.CreateContext();

        var result = ctx.CommandBus.Send(new AddTicketCommand("ab", "krótki", null));

        Assert.IsFalse(result.Success);
        Assert.IsNotNull(result.Validation);
        Assert.IsNotNull(result.Validation.NameError);
        Assert.AreEqual(0, ctx.QueryBus.Ask(new GetAllTicketsQuery()).Count);
    }

    [TestMethod]
    public void AddTicket_AssignsUniqueIds()
    {
        var ctx = TestFactory.CreateContext();

        var first = ctx.CommandBus.Send(new AddTicketCommand("Pierwsze", "Opis pierwszego zgłoszenia", TicketPriorities.Low));
        var second = ctx.CommandBus.Send(new AddTicketCommand("Drugie", "Opis drugiego zgłoszenia", TicketPriorities.Low));

        Assert.AreNotEqual(first.TicketId, second.TicketId);
    }

    [TestMethod]
    public void DeleteTicket_RemovesItFromRepository()
    {
        var ctx = TestFactory.CreateContext();
        var id = ctx.CommandBus.Send(new AddTicketCommand("Monitor", "Monitor się nie włącza", TicketPriorities.Medium)).TicketId!.Value;

        var result = ctx.CommandBus.Send(new DeleteTicketCommand(id));

        Assert.IsTrue(result.Success);
        Assert.IsNull(ctx.QueryBus.Ask(new GetTicketByIdQuery(id)));
        Assert.IsFalse(ctx.CommandBus.Send(new DeleteTicketCommand(id)).Success);
    }

    [TestMethod]
    public void ChangeStatus_AllowedStatus_UpdatesTicket()
    {
        var ctx = TestFactory.CreateContext();
        var id = ctx.CommandBus.Send(new AddTicketCommand("Sieć", "Brak dostępu do sieci Wi-Fi", TicketPriorities.High)).TicketId!.Value;

        var result = ctx.CommandBus.Send(new ChangeTicketStatusCommand(id, TicketStatuses.InProgress));

        Assert.IsTrue(result.Success);
        Assert.AreEqual(TicketStatuses.InProgress, ctx.QueryBus.Ask(new GetTicketByIdQuery(id))!.Status);
    }

    [TestMethod]
    public void ChangeStatus_UnknownStatus_IsRejected()
    {
        var ctx = TestFactory.CreateContext();
        var id = ctx.CommandBus.Send(new AddTicketCommand("Sieć", "Brak dostępu do sieci Wi-Fi", TicketPriorities.High)).TicketId!.Value;

        var result = ctx.CommandBus.Send(new ChangeTicketStatusCommand(id, "Wstrzymane"));

        Assert.IsFalse(result.Success);
        Assert.AreEqual(TicketStatuses.New, ctx.QueryBus.Ask(new GetTicketByIdQuery(id))!.Status);
    }

    [TestMethod]
    public void EditTicket_ValidData_UpdatesNameDescriptionAndPriority()
    {
        var ctx = TestFactory.CreateContext();
        var id = ctx.CommandBus.Send(new AddTicketCommand("Stara nazwa", "Stary opis zgłoszenia", TicketPriorities.Low)).TicketId!.Value;

        var result = ctx.CommandBus.Send(new EditTicketCommand(id, " Nowa nazwa ", "Nowy opis zgłoszenia", TicketPriorities.High));

        Assert.IsTrue(result.Success);
        var ticket = ctx.QueryBus.Ask(new GetTicketByIdQuery(id))!;
        Assert.AreEqual("Nowa nazwa", ticket.Name);
        Assert.AreEqual("Nowy opis zgłoszenia", ticket.Description);
        Assert.AreEqual(TicketPriorities.High, ticket.Priority);
    }

    [TestMethod]
    public void EditTicket_InvalidData_KeepsOldValues()
    {
        var ctx = TestFactory.CreateContext();
        var id = ctx.CommandBus.Send(new AddTicketCommand("Stara nazwa", "Stary opis zgłoszenia", TicketPriorities.Low)).TicketId!.Value;

        var result = ctx.CommandBus.Send(new EditTicketCommand(id, "x", "y", null));

        Assert.IsFalse(result.Success);
        var ticket = ctx.QueryBus.Ask(new GetTicketByIdQuery(id))!;
        Assert.AreEqual("Stara nazwa", ticket.Name);
        Assert.AreEqual(TicketPriorities.Low, ticket.Priority);
    }

    [TestMethod]
    public void CountsQuery_CountsAllAndNotClosedTickets()
    {
        var ctx = TestFactory.CreateContext();
        var first = ctx.CommandBus.Send(new AddTicketCommand("Pierwsze", "Opis pierwszego zgłoszenia", TicketPriorities.Low)).TicketId!.Value;
        ctx.CommandBus.Send(new AddTicketCommand("Drugie", "Opis drugiego zgłoszenia", TicketPriorities.Low));
        ctx.CommandBus.Send(new ChangeTicketStatusCommand(first, TicketStatuses.Closed));

        var counts = ctx.QueryBus.Ask(new GetTicketCountsQuery());

        Assert.AreEqual(2, counts.Total);
        Assert.AreEqual(1, counts.Open);
    }

    [TestMethod]
    public void CommandBus_CommandWithoutHandler_Throws()
    {
        var bus = new CommandBus();
        var thrown = false;

        try
        {
            bus.Send(new DeleteTicketCommand(1));
        }
        catch (InvalidOperationException)
        {
            thrown = true;
        }

        Assert.IsTrue(thrown);
    }
}
