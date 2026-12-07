using Microsoft.VisualStudio.TestTools.UnitTesting;
using MiniHelpDesk.Models;
using MiniHelpDesk.Validation;

namespace MiniHelpDesk.Tests;

/*
klasa: ValidationTests

opis:
Testy MSTest reguł walidacji zgłoszenia: nazwa (min. 3), opis (min. 10), priorytet (wymagany).

pola / właściwości:
brak
*/
[TestClass]
public class ValidationTests
{
    [TestMethod]
    public void Name_TooShortAfterTrim_ReturnsError()
    {
        Assert.IsNotNull(TicketValidator.ValidateName("  ab  "));
        Assert.IsNotNull(TicketValidator.ValidateName(null));
    }

    [TestMethod]
    public void Name_ThreeCharsAfterTrim_IsValid()
    {
        Assert.IsNull(TicketValidator.ValidateName("  abc "));
    }

    [TestMethod]
    public void Description_BoundaryLengthAfterTrim()
    {
        Assert.IsNotNull(TicketValidator.ValidateDescription("   123456789   "));
        Assert.IsNull(TicketValidator.ValidateDescription("   1234567890   "));
    }

    [TestMethod]
    public void Priority_IsRequiredAndMustBeKnown()
    {
        Assert.IsNotNull(TicketValidator.ValidatePriority(null));
        Assert.IsNotNull(TicketValidator.ValidatePriority(""));
        Assert.IsNotNull(TicketValidator.ValidatePriority("Krytyczny"));
        Assert.IsNull(TicketValidator.ValidatePriority(TicketPriorities.Low));
    }

    [TestMethod]
    public void Validate_AllFieldsWrong_ReportsEachFieldSeparately()
    {
        var result = TicketValidator.Validate("a", "krótki", null);

        Assert.IsFalse(result.IsValid);
        Assert.IsNotNull(result.NameError);
        Assert.IsNotNull(result.DescriptionError);
        Assert.IsNotNull(result.PriorityError);
    }
}
