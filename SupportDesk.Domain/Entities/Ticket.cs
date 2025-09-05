using SupportDesk.Domain.ValueObjects;

namespace SupportDesk.Domain.Entities;

public class Ticket
{
    public Guid Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public Priority Priority { get; private set; }
    public Status Status { get; private set; }
    public Guid? AgentId { get; private set; }
    public Agent? Agent { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    public List<Note> Notes { get; private set; } = new();

    private Ticket() { } // EF Constructor

    public Ticket(string title, string description, Priority priority)
    {
        Id = Guid.NewGuid();
        Title = title ?? throw new ArgumentNullException(nameof(title));
        Description = description ?? throw new ArgumentNullException(nameof(description));
        Priority = priority;
        Status = Status.Open;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateStatus(Status status)
    {
        Status = status;
        UpdatedAt = DateTime.UtcNow;
    }

    public void AssignToAgent(Guid agentId)
    {
        AgentId = agentId;
        UpdatedAt = DateTime.UtcNow;
    }

    public void AddNote(string content, Guid authorId)
    {
        var note = new Note(content, authorId, Id);
        Notes.Add(note);
        UpdatedAt = DateTime.UtcNow;
    }
}