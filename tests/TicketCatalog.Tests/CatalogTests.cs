using TicketCatalog.Api;
using Xunit;
namespace TicketCatalog.Tests;
public class CatalogTests
{
    private readonly CatalogService catalog = new();
    [Fact] public void ReturnsThreeTickets() => Assert.Equal(3, catalog.GetAll().Count);
    [Fact] public void JazzPriceIsCorrect() => Assert.Equal(50m, catalog.Find(1)!.Price);
    [Fact] public void UnknownTicketIsMissing() => Assert.Null(catalog.Find(999));
    [Theory]
    [InlineData(1, 1, true)]
    [InlineData(1, 10, true)]
    [InlineData(1, 11, false)]
    [InlineData(2, 1, false)]
    [InlineData(1, 0, false)]
    [InlineData(1, -1, false)]
    [InlineData(999, 1, false)]
    public void AvailabilityRules(int id, int quantity, bool expected) => Assert.Equal(expected, catalog.IsAvailable(id, quantity));
}
