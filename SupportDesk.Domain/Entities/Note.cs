namespace SupportDesk.Domain.Entities;

public class Note
{
    public Guid Id { get; private set; }
    public string Content { get; private set; } = string.Empty;
    public Guid AuthorId { get; private set; }
    public Guid TicketId { get; private set; }
    public Ticket Ticket { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }

    private Note() { } // EF Constructor

    public Note(string content, Guid authorId, Guid ticketId)
    {
        Id = Guid.NewGuid();
        Content = content ?? throw new ArgumentNullException(nameof(content));
        AuthorId = authorId;
        TicketId = ticketId;
        CreatedAt = DateTime.UtcNow;
    }
}