using TicketCatalog.Api;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<CatalogService>();
var app = builder.Build();
app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));
app.MapGet("/api/tickets", (CatalogService catalog) => catalog.GetAll());
app.MapGet("/api/tickets/{id:int}", IResult (int id, CatalogService catalog) =>
    catalog.Find(id) is { } ticket ? Results.Ok(ticket) : Results.NotFound());
app.MapGet("/api/tickets/{id:int}/availability", IResult (int id, int quantity, CatalogService catalog) =>
{
    if (quantity <= 0) return Results.BadRequest(new { error = "Quantity must be positive" });
    var ticket = catalog.Find(id);
    if (ticket is null) return Results.NotFound();
    return Results.Ok(new { available = catalog.IsAvailable(id, quantity), totalPrice = catalog.CalculateTotalPrice(id, quantity) });
});
app.Run();
