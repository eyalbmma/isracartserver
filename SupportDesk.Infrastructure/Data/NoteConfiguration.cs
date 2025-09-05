using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SupportDesk.Domain.Entities;

namespace SupportDesk.Infrastructure.Data;

public class NoteConfiguration : IEntityTypeConfiguration<Note>
{
    public void Configure(EntityTypeBuilder<Note> builder)
    {
        builder.HasKey(n => n.Id);
        
        builder.Property(n => n.Content)
            .IsRequired()
            .HasMaxLength(1000);
            
        builder.Property(n => n.AuthorId)
            .IsRequired();
            
        builder.Property(n => n.CreatedAt)
            .IsRequired();
    }
}