# ADR-0003: Agent Assignment and Status Separation

## Status
Accepted

## Context
The initial implementation automatically changed ticket status to "InProgress" when assigning an agent. This created tight coupling between assignment and status management, reducing flexibility in ticket workflow management.

## Decision
We decided to separate agent assignment from status management, making them independent operations.

## Rationale

### Business Flexibility
- **Independent Operations**: Agents can be assigned to tickets in any status
- **Workflow Freedom**: Status changes are explicit business decisions
- **Future Extensibility**: Supports complex workflows where assignment doesn't imply status change

### API Design
- **Single Responsibility**: Each endpoint has one clear purpose
- **Predictable Behavior**: Assignment only changes AgentId, not Status
- **Explicit Control**: Status changes require deliberate action

### Use Cases Supported
- Assign agent to resolved ticket for follow-up
- Pre-assign tickets before they become active
- Change agents without affecting workflow status
- Separate assignment from work commencement

## Implementation

### Domain Entity Changes
```csharp
// Before: Automatic status change
public void AssignToAgent(Guid agentId)
{
    AgentId = agentId;
    if (Status == Status.Open)
        Status = Status.InProgress; // ❌ Removed this logic
    UpdatedAt = DateTime.UtcNow;
}

// After: Pure assignment
public void AssignToAgent(Guid agentId)
{
    AgentId = agentId;
    UpdatedAt = DateTime.UtcNow;
}
```

### API Endpoints
```http
PATCH /api/tickets/{id}/assign   # Only changes AgentId
PATCH /api/tickets/{id}/status   # Only changes Status
```

### Workflow Examples
```csharp
// Assign agent without changing status
await ticketService.AssignAsync(ticketId, new AssignAgentRequest { AgentId = agentId });
// Status remains: Open

// Separately update status when work begins
await ticketService.UpdateStatusAsync(ticketId, new UpdateStatusRequest { Status = Status.InProgress });
```

## Consequences

### Positive
- **Flexibility**: Supports various business workflows
- **Clarity**: Each operation has single, clear responsibility
- **Testability**: Easier to test assignment and status changes independently
- **Future-Proof**: Supports complex workflow requirements

### Negative
- **Additional API Calls**: May require two calls for assign + status change
- **Client Complexity**: Frontend needs to handle two separate operations

### Migration Impact
- Updated domain entity to remove automatic status change
- No API contract changes required
- Existing tests needed updates to reflect new behavior

## API Examples

### Assign Agent (Status Unchanged)
```bash
# Before: Status would change to InProgress
# After: Status remains as it was
PATCH /api/tickets/123/assign
{
  "agentId": "agent-guid"
}
```

### Explicit Status Change
```bash
# Separate operation to change status
PATCH /api/tickets/123/status
{
  "status": 1  # InProgress
}
```

## Future Considerations

### Potential Enhancements
- **Workflow Rules**: Define which status transitions are valid
- **Batch Operations**: Single API call for assign + status change
- **Business Rules**: Configurable automatic status changes
- **Audit Trail**: Track assignment and status changes separately

### Frontend Integration
- **UI Patterns**: Separate controls for assignment and status
- **Bulk Operations**: Multi-select for batch assignment
- **Workflow Guidance**: Visual indicators for recommended next steps

## Alternatives Considered

### Option 1: Keep Automatic Status Change
- **Pros**: Simpler client implementation
- **Cons**: Inflexible, assumes specific workflow

### Option 2: Configurable Behavior
- **Pros**: Supports both patterns
- **Cons**: Added complexity, configuration overhead

### Option 3: Composite Operations
- **Pros**: Single API call for common scenarios
- **Cons**: Multiple responsibilities in one endpoint

## Related Decisions
- [ADR-0001: Architecture](0001-architecture.md) - Clean Architecture principles
- [ADR-0002: Status Enum Values](0002-status-enum-values.md) - Status value definitions