using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SupportDesk.Domain.Entities;
using SupportDesk.Domain.ValueObjects;

namespace SupportDesk.Infrastructure.Data;

public class TicketConfiguration : IEntityTypeConfiguration<Ticket>
{
    public void Configure(EntityTypeBuilder<Ticket> builder)
    {
        builder.HasKey(t => t.Id);
        
        builder.Property(t => t.Title)
            .IsRequired()
            .HasMaxLength(200);
            
        builder.Property(t => t.Description)
            .IsRequired()
            .HasMaxLength(2000);
            
        builder.Property(t => t.Priority)
            .HasConversion<int>()
            .IsRequired();
            
        builder.Property(t => t.Status)
            .HasConversion<int>()
            .HasDefaultValue(Status.Open)
            .IsRequired();
            
        builder.Property(t => t.CreatedAt)
            .IsRequired();
            
        builder.Property(t => t.UpdatedAt)
            .IsRequired();

        builder.HasOne(t => t.Agent)
            .WithMany(a => a.Tickets)
            .HasForeignKey(t => t.AgentId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(t => t.Notes)
            .WithOne(n => n.Ticket)
            .HasForeignKey(n => n.TicketId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}