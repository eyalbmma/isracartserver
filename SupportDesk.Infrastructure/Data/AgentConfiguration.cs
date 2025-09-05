using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SupportDesk.Domain.Entities;

namespace SupportDesk.Infrastructure.Data;

public class AgentConfiguration : IEntityTypeConfiguration<Agent>
{
    public void Configure(EntityTypeBuilder<Agent> builder)
    {
        builder.HasKey(a => a.Id);
        
        builder.Property(a => a.Name)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(a => a.Email)
            .IsRequired()
            .HasMaxLength(200);
            
        builder.Property(a => a.IsActive)
            .IsRequired();
            
        builder.Property(a => a.CreatedAt)
            .IsRequired();

        builder.HasIndex(a => a.Email)
            .IsUnique();
    }
}