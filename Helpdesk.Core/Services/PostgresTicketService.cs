using Helpdesk.Models;
using Npgsql;

namespace Helpdesk.Services;

public class PostgresTicketService : ITicketService
{
    private readonly string _connectionString;

    public PostgresTicketService(string connectionString)
    {
        _connectionString = connectionString;
        EnsureSchema();
    }

    private void EnsureSchema()
    {
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        using var cmd = new NpgsqlCommand("""
            CREATE TABLE IF NOT EXISTS tickets (
                id SERIAL PRIMARY KEY,
                title TEXT NOT NULL,
                description TEXT NOT NULL DEFAULT '',
                priority TEXT NOT NULL,
                status TEXT NOT NULL DEFAULT 'Open',
                created_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
            );

        """, conn);
        cmd.ExecuteNonQuery();
    }

    public Ticket Create(string title, string description, TicketPriority priority)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Başlık boş olamaz.");

        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        using var cmd = new NpgsqlCommand("""
            INSERT INTO tickets (title, description, priority, status)
            VALUES (@title, @description, @priority, @status)
            RETURNING id, title, description, priority, status, created_at;
            """, conn);

        cmd.Parameters.AddWithValue("title", title.Trim());
        cmd.Parameters.AddWithValue("description", description.Trim());
        cmd.Parameters.AddWithValue("priority", priority.ToString());
        cmd.Parameters.AddWithValue("status", TicketStatus.Open.ToString());

        using var reader = cmd.ExecuteReader();
        reader.Read();
        return ReadTicket(reader);
    }

    public List<Ticket> GetAll()
    {
        var list = new List<Ticket>();
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        using var cmd = new NpgsqlCommand(
            "SELECT id, title, description, priority, status, created_at FROM tickets ORDER BY id;", conn);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            list.Add(ReadTicket(reader));

        return list;
    }

    public Ticket? GetById(int id)
    {
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        using var cmd = new NpgsqlCommand(
            "SELECT id, title, description, priority, status, created_at FROM tickets WHERE id = @id;", conn);
        cmd.Parameters.AddWithValue("id", id);

        using var reader = cmd.ExecuteReader();
        return reader.Read() ? ReadTicket(reader) : null;
    }

    public void UpdateStatus(int id, TicketStatus newStatus)
    {
        var ticket = GetById(id);
        if (ticket is null)
            throw new KeyNotFoundException($"#{id} numaralı talep bulunamadı.");

        ticket.ChangeStatus(newStatus);

        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        using var cmd = new NpgsqlCommand(
            "UPDATE tickets SET status = @status WHERE id = @id;",conn);
        cmd.Parameters.AddWithValue("status", ticket.Status.ToString());
        cmd.Parameters.AddWithValue("id",id);
        cmd.ExecuteNonQuery();
    }

    public List<Ticket> GetByStatus(TicketStatus status)
    {
        
        var list = new List<Ticket>();
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        using var cmd = new NpgsqlCommand(
            "SELECT id, title, description, priority, status, created_at FROM tickets WHERE status = @status ORDER BY id;", conn);
        cmd.Parameters.AddWithValue("status", status.ToString());

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            list.Add(ReadTicket(reader));
        
        return list;
    }

    private static Ticket ReadTicket(NpgsqlDataReader r)
    {
        return new Ticket(
            id: r.GetInt32(0),
            title: r.GetString(1),
            description: r.GetString(2),
            priority: Enum.Parse<TicketPriority>(r.GetString(3)),
            status: Enum.Parse<TicketStatus>(r.GetString(4)),
            createdAt: r.GetDateTime(5)
        );
    }
}