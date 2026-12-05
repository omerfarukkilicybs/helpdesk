using System.Text.Json.Serialization;

namespace Helpdesk.Models;

public class Ticket
{
    public int Id { get; private set; }
    public string Title { get; private set; }
    public string Description { get; private set; }
    public TicketPriority Priority { get; private set; }
    public TicketStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public Ticket(int id, string title, string description, TicketPriority priority)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Başlık boş olamaz.");
        Id = id;
        Title = title.Trim();
        Description = description.Trim();
        Priority = priority;
        Status = TicketStatus.Open;
        CreatedAt = DateTime.Now;
    }

    [JsonConstructor]
    public Ticket(int id, string title, string description, TicketPriority priority, TicketStatus status, DateTime createdAt)
    {
        Id = id;
        Title = title;
        Description = description;
        Priority = priority;
        Status = status;
        CreatedAt = createdAt;
    }
    public void ChangeStatus(TicketStatus newStatus)
    {
        if (Status == TicketStatus.Closed)
            throw new InvalidOperationException("Kapanmış talebin durumu değiştirilemez.");
        if (Status == TicketStatus.Open && newStatus == TicketStatus.Closed)
            throw new InvalidOperationException("Açık talep doğrudan kapatılamaz.");
        Status = newStatus;
    }
}
