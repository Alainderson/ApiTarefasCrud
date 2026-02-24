using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MinhaApiCrud.Models;

namespace MinhaApiCrud.Data.Mappings;

public class TarefaMap : IEntityTypeConfiguration<Tarefa>
{
    public void Configure(EntityTypeBuilder<Tarefa> builder)
    {
            builder.ToTable("Tarefa");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id)
                .HasColumnName("Id")
                .ValueGeneratedOnAdd();
            
            builder.Property(x => x.Title)
                .HasColumnName("Title")
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.Description)
                .HasColumnName("Description")
                .HasMaxLength(500);
            
            builder.Property(x => x.CreatedAt)
            .HasColumnName("CreatedAt")
            .HasDefaultValueSql("DATETIME('now')")
            .ValueGeneratedOnAdd();

            builder.Property(x => x.UpdatedAt)
                .HasColumnName("UpdatedAt");
            
            builder.Property(x => x.Done)
                .HasColumnName("Done")
                .IsRequired();
            



    }
}