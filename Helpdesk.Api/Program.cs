using System.Text.Json.Serialization;
using Helpdesk.Models;
using Helpdesk.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

var dataPath = Environment.GetEnvironmentVariable("HELPDESK_DATA_PATH") ?? "tickets.json";
builder.Services.AddSingleton(new TicketService(dataPath));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/api/health", () => Results.Ok(new { status = "ok" }));

app.MapGet("/api/tickets", (TicketService service, TicketStatus? status) =>
{
    var tickets = status.HasValue
        ? service.GetByStatus(status.Value)
        : service.GetAll();
    return Results.Ok(tickets);
});

app.MapGet("/api/tickets/{id:int}", (int id, TicketService service) =>
{
    var ticket = service.GetById(id);
    if (ticket is null)
        return Results.NotFound(new { error = $"#{id} numaralı talep bulunamadı." });

    return Results.Ok(ticket);
});

app.MapPost("/api/tickets", (CreateTicketRequest req, TicketService service) =>
{
    try
    {
        var created = service.Create(req.Title, req.Description, req.Priority);
        return Results.Created($"/api/tickets/{created.Id}", created);
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

app.MapPatch("/api/tickets/{id:int}/status", (int id, UpdateStatusRequest req, TicketService service) =>
{
    try
    {
        service.UpdateStatus(id, req.Status);
        var updated = service.GetById(id);
        return Results.Ok(updated);
    }
    catch (KeyNotFoundException ex)
    {
        return Results.NotFound(new { error = ex.Message });
    }
    catch (InvalidOperationException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

app.Run();

record CreateTicketRequest(string Title, string Description, TicketPriority Priority);
record UpdateStatusRequest(TicketStatus Status);