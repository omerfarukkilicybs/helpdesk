using System.Text.Json;
using System.Text.Json.Serialization;
using Helpdesk.Models;

namespace Helpdesk.Services;

public class TicketService : ITicketService
{
    private readonly string _filePath;
    private readonly List<Ticket> _tickets = new();
    private int _nextId = 1;

    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public TicketService(string filePath = "tickets.json")
    {
        _filePath = filePath;
        Load();
    }

    public Ticket Create(string title, string description, TicketPriority priority)
    {
        var ticket = new Ticket(_nextId, title, description, priority);
        _nextId++;
        _tickets.Add(ticket);
        Save();
        return ticket;
    }

    public List<Ticket> GetAll()
    {
        return new List<Ticket>(_tickets);
    }

    public Ticket? GetById(int id)
    {
        foreach (var ticket in _tickets)
        {
            if (ticket.Id == id)
                return ticket;
        }
        return null;
    }

    public void UpdateStatus(int id, TicketStatus newStatus)
    {
        var ticket = GetById(id);
        if (ticket is null)
            throw new KeyNotFoundException($"#{id} numaralı talep bulunamadı.");

        ticket.ChangeStatus(newStatus);
        Save();
    }

    public List<Ticket> GetByStatus(TicketStatus status)
    {
        var result = new List<Ticket>();
        foreach (var ticket in _tickets)
        {
            if (ticket.Status == status)
                result.Add(ticket);
        }
        return result;
    }

    private void Save()
    {
        var json = JsonSerializer.Serialize(_tickets, _jsonOptions);
        File.WriteAllText(_filePath, json);
    }

    private void Load()
    {
        if (!File.Exists(_filePath))
            return;

        var json = File.ReadAllText(_filePath);
        var loaded = JsonSerializer.Deserialize<List<Ticket>>(json, _jsonOptions);
        if (loaded is null)
            return;

        _tickets.AddRange(loaded);

        int maxId = 0;
        foreach ( var t in _tickets)
        {
            if (t.Id > maxId)
                maxId = t.Id;
        }
        _nextId = maxId + 1;
    }
}