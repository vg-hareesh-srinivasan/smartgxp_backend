using CalendarService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CalendarService.Infrastructure.Persistence.Configurations;

public sealed class CalendarConfiguration : IEntityTypeConfiguration<Calendar>
{
    public void Configure(EntityTypeBuilder<Calendar> builder)
    {
        builder.ToTable("calendar", CalendarDbContext.SchemaName);

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).HasColumnName("id").ValueGeneratedOnAdd();

        builder.Property(c => c.TenantId).HasColumnName("tenant_id").IsRequired();
        builder.Property(c => c.SiteId).HasColumnName("site_id").IsRequired();

        builder.Property(c => c.Name)
            .HasColumnName("name")
            .HasColumnType("citext")
            .IsRequired();

        builder.Property(c => c.UniqueId)
            .HasColumnName("unique_id")
            .HasColumnType("citext")
            .IsRequired();

        builder.HasIndex(c => c.UniqueId).IsUnique();

        builder.Property(c => c.IsInherited).HasColumnName("is_inherited").IsRequired();
        builder.Property(c => c.InheritedFromId).HasColumnName("inherited_from_id");

        builder.Property(c => c.Description)
            .HasColumnName("description")
            .HasColumnType("citext");

        builder.Property(c => c.Year).HasColumnName("year").IsRequired();

        builder.Property(c => c.WorkingDays)
            .HasColumnName("working_days")
            .HasColumnType("citext[]")
            .IsRequired();

        builder.Property(c => c.FirstDayOfWeek)
            .HasColumnName("first_day_of_week")
            .HasColumnType("citext");

        builder.Property(c => c.StartTime)
            .HasColumnName("start_time")
            .HasColumnType("time")
            .IsRequired();

        builder.Property(c => c.EndTime)
            .HasColumnName("end_time")
            .HasColumnType("time")
            .IsRequired();

        builder.Property(c => c.IsAlertUser).HasColumnName("is_alert_user").IsRequired();

        builder.Property(c => c.AlertRecipientId)
            .HasColumnName("alert_recipient_id")
            .HasColumnType("integer[]");

        builder.Property(c => c.AlertBeforeDays).HasColumnName("alert_before_days");
        builder.Property(c => c.AlertFrequency).HasColumnName("alert_frequency");
        builder.Property(c => c.IsApprovalRequired).HasColumnName("is_approval_required").IsRequired();
        builder.Property(c => c.WorkflowId).HasColumnName("workflow_id");

        builder.Property(c => c.StatusKey)
            .HasColumnName("status_key")
            .HasColumnType("citext")
            .IsRequired();

        builder.Property(c => c.Comments)
            .HasColumnName("comments")
            .HasColumnType("citext");

        builder.Property(c => c.IsRevised).HasColumnName("is_revised").IsRequired();
        builder.Property(c => c.RevisedFromId).HasColumnName("revised_from_id");
        builder.Property(c => c.VersionNo).HasColumnName("version_no");
        builder.Property(c => c.SearchText).HasColumnName("search_text");

        builder.Property(c => c.CreatedOn).HasColumnName("created_on").IsRequired();
        builder.Property(c => c.CreatedBy).HasColumnName("created_by").IsRequired();
        builder.Property(c => c.ModifiedOn).HasColumnName("modified_on").IsRequired();
        builder.Property(c => c.ModifiedBy).HasColumnName("modified_by").IsRequired();

        builder.Property(c => c.RevisionEffectiveType).HasColumnName("revision_effective_type");
        builder.Property(c => c.RevisionEffectiveFrom).HasColumnName("revision_effective_from");
        builder.Property(c => c.IsRevisionWip).HasColumnName("is_revision_wip").IsRequired();

        builder.Property(c => c.WorkflowStatusKey)
            .HasColumnName("workflow_status_key")
            .HasColumnType("citext");

        builder.Property(c => c.Attachments)
            .HasColumnName("attachments")
            .HasColumnType("jsonb")
            .IsRequired();

        builder.Property(c => c.VersionNoLength).HasColumnName("version_no_length").IsRequired();
        builder.Property(c => c.DraftTransferToUserId).HasColumnName("draft_transfer_to_user_id");
        builder.Property(c => c.DraftTransferFromUserId).HasColumnName("draft_transfer_from_user_id");
        builder.Property(c => c.DraftTransferAlertedOn).HasColumnName("draft_transfer_alerted_on");
        builder.Property(c => c.CreatedOnTimezoneId).HasColumnName("created_on_timezone_id");

        builder.HasMany(c => c.Holidays)
            .WithOne()
            .HasPrincipalKey(c => c.UniqueId)
            .HasForeignKey(h => h.CalendarUniqueId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(c => c.Holidays).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
