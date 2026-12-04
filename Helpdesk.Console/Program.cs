using Helpdesk.Models;

var ticket = new Ticket(1, "VPN bağlanmıyor", "Evden şirket ağına girilemiyor", TicketPriority.High);
Console.WriteLine($"[#{ticket.Id}] {ticket.Title} | {ticket.Priority} | {ticket.Status}");

// 1) Yasak geçiş testi: Open -> Closed
try
{
    ticket.ChangeStatus(TicketStatus.Closed);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Beklenen hata yakalandı: {ex.Message}");
}

// 2) Geçerli akış: Open -> InProgress -> Resolved -> Closed
ticket.ChangeStatus(TicketStatus.InProgress);
Console.WriteLine($"Yeni durum: {ticket.Status}");

ticket.ChangeStatus(TicketStatus.Resolved);
ticket.ChangeStatus(TicketStatus.Closed);
Console.WriteLine($"Son durum: {ticket.Status}");

// 3) Kapanmış talebi değiştirme testi
try
{
    ticket.ChangeStatus(TicketStatus.Open);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Beklenen hata yakalandı: {ex.Message}");
}




