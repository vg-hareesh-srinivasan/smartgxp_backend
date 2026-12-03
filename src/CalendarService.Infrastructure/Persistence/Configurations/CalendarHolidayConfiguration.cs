using CalendarService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CalendarService.Infrastructure.Persistence.Configurations;

public sealed class CalendarHolidayConfiguration : IEntityTypeConfiguration<CalendarHoliday>
{
    public void Configure(EntityTypeBuilder<CalendarHoliday> builder)
    {
        builder.ToTable("calendar_holiday", CalendarDbContext.SchemaName);

        builder.HasKey(h => h.Id);
        builder.Property(h => h.Id).HasColumnName("id").ValueGeneratedOnAdd();

        builder.Property(h => h.TenantId).HasColumnName("tenant_id").IsRequired();
        builder.Property(h => h.SiteId).HasColumnName("site_id").IsRequired();

        builder.Property(h => h.CalendarUniqueId)
            .HasColumnName("calendar_unique_id")
            .HasColumnType("citext")
            .IsRequired();

        builder.Property(h => h.HolidayName)
            .HasColumnName("holiday_name")
            .HasColumnType("citext")
            .IsRequired();

        builder.Property(h => h.StartDate)
            .HasColumnName("start_date")
            .HasColumnType("date")
            .IsRequired();

        builder.Property(h => h.EndDate)
            .HasColumnName("end_date")
            .HasColumnType("date")
            .IsRequired();

        builder.Property(h => h.Remarks)
            .HasColumnName("remarks")
            .HasColumnType("citext");

        builder.Property(h => h.CreatedOn).HasColumnName("created_on").IsRequired();
        builder.Property(h => h.CreatedBy).HasColumnName("created_by").IsRequired();
        builder.Property(h => h.ModifiedOn).HasColumnName("modified_on").IsRequired();
        builder.Property(h => h.ModifiedBy).HasColumnName("modified_by").IsRequired();
    }
}
