using Helpdesk.Models;

namespace Helpdesk.Services;

public interface ITicketService
{
    Ticket Create(string title, string description, TicketPriority priority);
    List<Ticket> GetAll();
    Ticket? GetById(int id);
    void UpdateStatus(int id, TicketStatus newStatus);
    List<Ticket> GetByStatus(TicketStatus status);
}
