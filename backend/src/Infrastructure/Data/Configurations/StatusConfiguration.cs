using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class StatusConfiguration : IEntityTypeConfiguration<Status>
{
    public void Configure(EntityTypeBuilder<Status> builder)
    {
        builder.HasKey(s => s.Id);

        builder.Property(s => s.Name)
            .IsRequired()
            .HasMaxLength(32);

        builder.HasIndex(s => s.Name).IsUnique();

        builder.HasData(
            new Status { Id = 1, Name = "ToDo" },
            new Status { Id = 2, Name = "InProgress" },
            new Status { Id = 3, Name = "Done" }
        );
    }
}
