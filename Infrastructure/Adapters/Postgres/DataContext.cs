using Core.Domain.AccountContacts;
using Infrastructure.Adapters.Postgres.Inbox;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Adapters.Postgres;

public class DataContext(DbContextOptions<DataContext> options) : DbContext(options)
{
    public DbSet<AccountContacts> AccountContacts { get; set; }
    public DbSet<InboxEvent> Inbox { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new AccountContactsConfiguration());
        modelBuilder.ApplyConfiguration(new InboxConfiguration());
        
    }
}

public class AccountContactsConfiguration : IEntityTypeConfiguration<AccountContacts>
{
    public void Configure(EntityTypeBuilder<AccountContacts> builder)
    {
        builder.ToTable("account_contacts");

        builder.HasKey(x => x.AccountId);
        
        builder.Property(x => x.AccountId).HasColumnName("account_id").IsRequired();

        builder.OwnsOne(x => x.EmailAddress, cfg =>
        {
            cfg.Property(x => x.Value).HasColumnName("email_address");
        });

        builder.OwnsOne(x => x.Phone, cfg =>
        {
            cfg.Property(x => x.Number).HasColumnName("phone");
        });
    }
}

public class InboxConfiguration : IEntityTypeConfiguration<InboxEvent>
{
    public void Configure(EntityTypeBuilder<InboxEvent> builder)
    {
        builder.ToTable("inbox");

        builder.HasKey(x => x.EventId);

        builder.Property(x => x.EventId).HasColumnName("event_id").IsRequired();
        builder.Property(x => x.Type).HasColumnName("type").IsRequired();
        builder.Property(x => x.Content).HasColumnName("content").IsRequired();
        builder.Property(x => x.OccurredOnUtc).HasColumnName("occurred_on_utc").IsRequired();
        builder.Property(x => x.ProcessedOnUtc).HasColumnName("processed_on_utc").IsRequired(false);
    }
}