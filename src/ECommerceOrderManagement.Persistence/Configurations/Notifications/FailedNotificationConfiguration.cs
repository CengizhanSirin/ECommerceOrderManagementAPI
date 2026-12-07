using ECommerceOrderManagement.Persistence.Notifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerceOrderManagement.Persistence.Configurations.Notifications;

internal sealed class FailedNotificationConfiguration : IEntityTypeConfiguration<FailedNotification>
{
    public void Configure(EntityTypeBuilder<FailedNotification> builder)
    {
        builder.ToTable("FailedNotifications", "notifications");

        builder.HasKey(notification => notification.Id);

        builder.Property(notification => notification.Id)
            .ValueGeneratedNever();

        builder.Property(notification => notification.Type)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(notification => notification.ReferenceId)
            .IsRequired();

        builder.Property(notification => notification.OrderId)
            .IsRequired();

        builder.Property(notification => notification.OrderNumber)
            .HasMaxLength(50);

        builder.Property(notification => notification.RecipientEmail)
            .HasMaxLength(256);

        builder.Property(notification => notification.Payload)
            .IsRequired();

        builder.Property(notification => notification.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(notification => notification.FailureCount)
            .IsRequired();

        builder.Property(notification => notification.LastError)
            .HasMaxLength(2000)
            .IsRequired();

        builder.Property(notification => notification.FirstFailedAtUtc)
            .IsRequired();

        builder.Property(notification => notification.LastFailedAtUtc)
            .IsRequired();

        builder.Property<byte[]>("RowVersion").IsRequired().IsRowVersion();

        builder.HasIndex(notification => new { notification.Type, notification.ReferenceId })
           .IsUnique();

        builder.HasIndex(notification => new { notification.Status, notification.LastFailedAtUtc });
    }
}