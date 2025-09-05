# ADR-0002: Status Enum Values

## Status
Accepted

## Context
The ticket status system needed to align with frontend expectations and provide a clear, zero-based enumeration that matches common programming conventions.

## Decision
We decided to use zero-based enum values for ticket status:

```csharp
public enum Status
{
    Open = 0,
    InProgress = 1,
    Resolved = 2
}
```

## Rationale

### Technical Alignment
- **Frontend Compatibility**: Frontend systems commonly use zero-based indexing
- **Default Value**: Open (0) serves as the natural default state for new tickets
- **Database Efficiency**: Integer storage with meaningful zero value

### Business Logic
- **Open (0)**: Initial state for all new tickets
- **InProgress (1)**: Ticket is being actively worked on
- **Resolved (2)**: Ticket has been completed

### Implementation Benefits
- **Automatic Defaults**: New tickets automatically get Status = Open without explicit assignment
- **Validation Simplicity**: Range validation becomes 0-2 instead of 1-3
- **API Consistency**: REST API returns consistent zero-based values

## Consequences

### Positive
- Clear semantic meaning with zero as the starting state
- Consistent with frontend expectations
- Simplified validation logic
- Natural default behavior for new entities

### Negative
- Required database migration to update existing data
- Needed updates to validation rules and documentation

### Migration Impact
- Updated `UpdateStatusValidator` to accept range 0-2
- Modified EF Core configuration to use `Status.Open` as default value
- Required database recreation to align with new enum values

## Implementation Details

### Entity Framework Configuration
```csharp
builder.Property(t => t.Status)
    .HasConversion<int>()
    .HasDefaultValue(Status.Open)
    .IsRequired();
```

### Validation Updates
```csharp
RuleFor(x => x.Status)
    .InclusiveBetween(0, 2)
    .WithMessage("Status must be between 0 (Open), 1 (InProgress), or 2 (Resolved)");
```

### Domain Logic
```csharp
public Ticket(string title, string description, Priority priority)
{
    // ... other initialization
    Status = Status.Open; // Explicitly set to 0
}
```

## Alternatives Considered

### Option 1: Keep 1-based values (1, 2, 3)
- **Pros**: No migration needed
- **Cons**: Inconsistent with frontend, requires explicit default handling

### Option 2: Use string enums
- **Pros**: More readable in database
- **Cons**: Larger storage, potential case sensitivity issues

### Option 3: Separate display values from storage values
- **Pros**: Flexibility in presentation
- **Cons**: Added complexity, potential mapping errors

## Related Decisions
- [ADR-0001: Architecture](0001-architecture.md) - Overall system architecture
- Future: Status workflow rules and transitions