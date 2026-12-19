namespace TicketCatalog.Api;
public sealed record Ticket(int Id, string Name, decimal Price, int Stock);
public sealed class CatalogService
{
    private readonly Ticket[] tickets = [new(1, "Jazz Night", 50m, 10), new(2, "Rock Festival", 80m, 0), new(3, "Classical Concert", 30m, 5)];
    public IReadOnlyList<Ticket> GetAll() => Array.AsReadOnly(tickets);
    public Ticket? Find(int id) => tickets.FirstOrDefault(t => t.Id == id);
    public bool IsAvailable(int id, int quantity) => quantity > 0 && Find(id) is { } ticket && ticket.Stock >= quantity;
    public decimal CalculateTotalPrice(int id, int quantity)
    {
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be positive");
        var ticket = Find(id) ?? throw new KeyNotFoundException($"Ticket {id} not found");

        var subtotal = ticket.Price * quantity;

        var discountRate = quantity >= 5
            ? 0.10m
            : 0m;

        var totalPrice = subtotal * (1m - discountRate);
        return totalPrice;
    }
}
