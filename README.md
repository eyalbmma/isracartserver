# Live Support Ticket Dashboard - Backend

A production-ready .NET 8 Web API for a Live Support Ticket Dashboard with real-time updates via SignalR.

## 🏗️ Architecture Overview

This project follows **Clean Architecture** principles with clear separation of concerns:

```
SupportDesk/
├── SupportDesk.Domain/          # Domain entities, value objects, and events
├── SupportDesk.Contracts/       # DTOs and API contracts
├── SupportDesk.Application/     # Business logic and interfaces
├── SupportDesk.Infrastructure/  # Data access and external services
├── SupportDesk.WebApi/         # API controllers and configuration
├── SupportDesk.Tests/          # Unit tests
└── docs/                       # Documentation and ADRs
```

## 🚀 Features

### Core Functionality
- ✅ **REST API** with full CRUD operations for tickets
- ✅ **Real-time updates** via SignalR
- ✅ **Ticket lifecycle management** (Open → In Progress → Resolved)
- ✅ **Priority levels** (Low, Medium, High, Critical)
- ✅ **Agent assignment** system
- ✅ **Filtering and pagination** support

### Technical Features
- ✅ **Clean Architecture** with Domain-Driven Design
- ✅ **SQLite database** with Entity Framework Core
- ✅ **FluentValidation** for request validation
- ✅ **AutoMapper** for object mapping
- ✅ **Health checks** for monitoring
- ✅ **Swagger documentation**
- ✅ **CORS support** for frontend integration
- ✅ **Unit tests** with xUnit

## 🛠️ Technology Stack

### Backend Stack
- **.NET 8** - Latest LTS version for performance and features
- **ASP.NET Core Web API** - RESTful API framework
- **Entity Framework Core** - ORM for data access
- **SQLite** - Lightweight database for development
- **SignalR** - Real-time communication
- **FluentValidation** - Input validation
- **AutoMapper** - Object-to-object mapping
- **xUnit** - Unit testing framework

### Architecture Patterns
- **Clean Architecture** - Separation of concerns
- **Repository Pattern** - Data access abstraction
- **Unit of Work** - Transaction management
- **Domain Events** - Decoupled event handling
- **CQRS principles** - Command/Query separation

## 🚦 Quick Start

### Prerequisites
- .NET 8 SDK
- Visual Studio 2022 or VS Code

### Installation & Setup

1. **Clone the repository**
   ```bash
   git clone https://github.com/eyalbmma/isracartserver.git
   cd isracartserver
   ```

2. **Restore packages**
   ```bash
   dotnet restore
   ```

3. **Run the application**
   ```bash
   dotnet run --project SupportDesk.WebApi
   ```

4. **Access the application**
   - API: `https://localhost:7001` or `http://localhost:5001`
   - Swagger UI: `https://localhost:7001/swagger`
   - Health Check: `https://localhost:7001/health`

### Database Setup
The application uses SQLite with automatic database creation. On first run:
- Database file (`app.db`) is created automatically
- Sample agents are seeded (John Doe, Jane Smith)

## 📡 API Endpoints

### Tickets
```http
POST   /api/tickets              # Create a new ticket
GET    /api/tickets              # Get paginated tickets with filtering
GET    /api/tickets/{id}         # Get specific ticket
PATCH  /api/tickets/{id}/status  # Update ticket status
PATCH  /api/tickets/{id}/assign  # Assign ticket to agent
```

### Agents
```http
GET    /api/agents               # Get all active agents
```

### Authentication (Mock)
```http
POST   /api/auth/login           # Mock login endpoint
```

### Health & Monitoring
```http
GET    /health                   # Application health check
```

## 🔄 Real-time Updates

### SignalR Hub
Connect to: `https://localhost:7001/hubs/tickets`

**Events:**
- `TicketCreated` - New ticket created
- `TicketUpdated` - Ticket status updated
- `TicketAssigned` - Ticket assigned to agent

## 📝 API Examples

### Create Ticket
```bash
curl -X POST https://localhost:7001/api/tickets \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Login Issue",
    "description": "Cannot access the system",
    "priority": 2
  }'
```

### Get Tickets with Filtering
```bash
curl "https://localhost:7001/api/tickets?status=0&priority=2&page=1&pageSize=10"
```

### Update Ticket Status
```bash
curl -X PATCH https://localhost:7001/api/tickets/{id}/status \
  -H "Content-Type: application/json" \
  -d '{"status": 1}'
```

## 🧪 Testing

Run all tests:
```bash
dotnet test
```

Run specific test project:
```bash
dotnet test SupportDesk.Tests
```

## 🏛️ Architecture Decisions

### Database Choice: SQLite
- **Rationale**: Lightweight, zero-configuration, perfect for development
- **Production**: Easily replaceable with SQL Server/PostgreSQL
- **Benefits**: No external dependencies, version control friendly

### Clean Architecture
- **Domain Layer**: Business entities and rules
- **Application Layer**: Use cases and business logic
- **Infrastructure Layer**: Data access and external services
- **Presentation Layer**: API controllers and DTOs

### SignalR for Real-time
- **Rationale**: Native .NET solution, excellent performance
- **Alternative**: WebSockets, but SignalR provides higher-level abstractions
- **Benefits**: Automatic fallback, connection management, scaling support

## 🔧 Configuration

### Environment Variables
```bash
ASPNETCORE_ENVIRONMENT=Development
ConnectionStrings__DefaultConnection="Data Source=app.db"
```

### CORS Configuration
Configured for frontend at `http://localhost:5173`

## 🚀 Deployment Considerations

### Production Readiness
- Health checks implemented
- Structured logging ready
- Error handling with ProblemDetails
- Input validation with FluentValidation
- Database migrations support

### Scaling Considerations
- Repository pattern allows easy database switching
- SignalR supports Redis backplane for scaling
- Clean architecture supports microservices extraction

## 📊 Performance

### Optimizations Implemented
- Entity Framework query optimization
- Pagination for large datasets
- Async/await throughout
- Minimal API surface with DTOs

## 🔒 Security

### Current Implementation
- Input validation with FluentValidation
- CORS configuration
- Basic error handling

### Production Recommendations
- JWT authentication
- Rate limiting
- HTTPS enforcement
- Input sanitization

## 🤝 Contributing

### Code Standards
- Follow Clean Architecture principles
- Use async/await for I/O operations
- Implement proper error handling
- Add unit tests for new features

### Development Workflow
1. Create feature branch
2. Implement changes with tests
3. Update documentation
4. Submit pull request

## 📚 Documentation

- [Architecture Decision Records](docs/adr/)
- [API Documentation](https://localhost:7001/swagger)
- [Postman Collection](docs/postman/)

## 🐛 Troubleshooting

### Common Issues

**Build Errors**
```bash
dotnet clean
dotnet restore
dotnet build
```

**Database Issues**
```bash
# Delete and recreate database
rm SupportDesk.WebApi/app.db*
dotnet run --project SupportDesk.WebApi
```

**CORS Issues**
- Ensure frontend runs on `http://localhost:5173`
- Check CORS configuration in `Program.cs`

## 📈 Future Enhancements

### Planned Features
- [ ] Advanced search and filtering
- [ ] SLA tracking and alerts
- [ ] Multi-tenant support
- [ ] Advanced reporting
- [ ] File attachments
- [ ] Email notifications

### Technical Improvements
- [ ] Redis caching
- [ ] Background job processing
- [ ] Advanced logging with Serilog
- [ ] Metrics and monitoring
- [ ] Docker containerization

## 📄 License

This project is part of a technical assessment and is not licensed for commercial use.

## 👥 Team

**Senior Tech Lead Assessment Project**
- Architecture: Clean Architecture with DDD
- Backend: .NET 8 Web API
- Real-time: SignalR
- Database: Entity Framework Core with SQLite

---

**Built with ❤️ for Isracart Technical Assessment**