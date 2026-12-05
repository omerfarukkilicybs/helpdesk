using Helpdesk.Models;
using Helpdesk.Services;

var service = new TicketService();

while (true)
{
    Console.WriteLine("\n=== IT HELPDESK ===");
    Console.WriteLine("1) Yeni talep aç");
    Console.WriteLine("2) Tüm talepleri listele");
    Console.WriteLine("3) Talep durumunu güncelle");
    Console.WriteLine("4) Duruma göre filtrele");
    Console.WriteLine("0) Çıkış");
    Console.Write("Seçim: ");

    var choice = Console.ReadLine();

    if (choice == "0")
        break;

    try
    {
        switch (choice)
        {
            case "1":
                Console.Write("Başlık: ");
                var title = Console.ReadLine() ?? "";

                Console.Write("Açıklama: ");
                var desc = Console.ReadLine() ?? "";

                Console.Write("Öncelik (1:Low, 2:Medium, 3:High, 4:Critical): ");
                if (!int.TryParse(Console.ReadLine(), out int p) || p < 1 || p > 4)
                {
                    Console.WriteLine("Geçersiz öncelik seçimi.");
                    break;
                }

                var created = service.Create(title, desc, (TicketPriority)(p - 1));
                Console.WriteLine($"Talep oluşturuldu: [#{created.Id}] {created.Title}");
                break;

            case "2":
                PrintTickets(service.GetAll());
                break;

            case "3":
                Console.Write("Talep ID: ");
                if (!int.TryParse(Console.ReadLine(), out int id))
                {
                    Console.WriteLine("Geçersiz ID.");
                    break;
                }

                Console.Write("Yeni durum (1:Open, 2:InProgress, 3:Resolved, 4:Closed): ");
                if (!int.TryParse(Console.ReadLine(), out int s) || s < 1 || s > 4)
                {
                    Console.WriteLine("Geçersiz durum seçimi.");
                    break;
                }

                service.UpdateStatus(id, (TicketStatus)(s - 1));
                Console.WriteLine($"#{id} güncellendi.");
                break;

            case "4":
                Console.Write("Filtrelenecek durum (1:Open, 2:InProgress, 3:Resolved, 4:Closed): ");
                if (!int.TryParse(Console.ReadLine(), out int fs) || fs < 1 || fs > 4)
                {
                    Console.WriteLine("Geçersiz durum seçimi.");
                    break;
                }

                PrintTickets(service.GetByStatus((TicketStatus)(fs - 1)));
                break;

            default:
                Console.WriteLine("Geçersiz seçim.");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Hata: {ex.Message}");
    }
}

static void PrintTickets(List<Ticket> tickets)
{
    if (tickets.Count == 0)
    {
        Console.WriteLine("Gösterilecek talep yok.");
        return;
    }

    foreach (var t in tickets)
        Console.WriteLine($"[#{t.Id}] {t.Title} | {t.Priority} | {t.Status} | {t.CreatedAt:dd.MM HH:mm}");
}