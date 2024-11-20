using Core.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Adapters.Postgres;

public class DataContext : DbContext
{
    public DataContext(DbContextOptions<DataContext> options) : base(options) { }
    
    public DbSet<FailedEmail> FailedEmails { get; set; }
    
    public DbSet<SentEmail> SentEmails { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new SentEmailConfiguration());
        modelBuilder.ApplyConfiguration(new FailedEmailConfiguration());
        modelBuilder.ApplyConfiguration(new EmailConfiguration());
    }
}

public class FailedEmailConfiguration : IEntityTypeConfiguration<FailedEmail>
{
    public void Configure(EntityTypeBuilder<FailedEmail> builder)
    {
        builder
            .ToTable("failed_emails")
            .HasKey(x => x.Id);

        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.CreationTime).HasColumnName("creation_time");
        builder.Property(x => x.FailureEmailId).HasColumnName("failure_email_id");
        builder.OwnsOne<Email>(x => x.FailureEmail);
    }
}

public class SentEmailConfiguration : IEntityTypeConfiguration<SentEmail>
{
    public void Configure(EntityTypeBuilder<SentEmail> builder)
    {
        builder
            .ToTable("sent_emails")
            .HasKey(x => x.Id);
        
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.CreationTime).HasColumnName("creation_time");
        builder.Property(x => x.ToAddress).HasColumnName("to_address");
        builder.Property(x => x.TypeOfMessage).HasColumnName("type_of_message");
    }
}

public class EmailConfiguration : IEntityTypeConfiguration<Email>
{
    public void Configure(EntityTypeBuilder<Email> builder)
    {
        builder.Property(x => x.FromAddress).HasColumnName("from_address");
        builder.Property(x => x.ToAddress).HasColumnName("to_address");
        builder.Property(x => x.Subject).HasColumnName("subject");
        builder.Property(x => x.Body).HasColumnName("body");
        builder.Property(x => x.Html).HasColumnName("html");
        builder.Property(x => x.Raw).HasColumnName("raw");
    }
}