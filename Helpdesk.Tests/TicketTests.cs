using Helpdesk.Models;

namespace Helpdesk.Tests;

public class TicketTests
{
    
    [Fact]
    public void NewTicket_StartsWithOpenStatus()
    {
        var ticket = new Ticket(1, "VPN bozuk", "Bağlanmıyor", TicketPriority.High);

        Assert.Equal(TicketStatus.Open, ticket.Status);
        Assert.Equal("VPN bozuk", ticket.Title);
    }

    [Fact]
    public void EmptyTitle_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
            new Ticket(1, "  ", "Açıklama", TicketPriority.Low));
    }

    [Fact]
    public void OpenToClosed_Diretly_ThrowsInvalidOperationException()
    {
        var ticket = new Ticket(1, "Yazıcı", "Kağıt sıkıştı", TicketPriority.Medium);

        Assert.Throws<InvalidOperationException>(() =>
            ticket.ChangeStatus(TicketStatus.Closed));
    }

    [Fact]
    public void ValifFlow_ReachesClosed_AndBlockFurtherChanges()
    {
        var ticket = new Ticket(1, "Mail", "Gitmiyor", TicketPriority.Critical);

        ticket.ChangeStatus(TicketStatus.InProgress);
        ticket.ChangeStatus(TicketStatus.Resolved);
        ticket.ChangeStatus(TicketStatus.Closed);

        Assert.Equal(TicketStatus.Closed, ticket.Status);
        Assert.Throws<InvalidOperationException>(() =>
            ticket.ChangeStatus(TicketStatus.Open));
    }
}