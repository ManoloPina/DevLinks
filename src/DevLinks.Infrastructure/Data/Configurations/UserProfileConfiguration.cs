using DevLinks.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DevLinks.Infrastructure.Data.Configurations;

public sealed class UserProfileConfiguration : IEntityTypeConfiguration<UserProfile>
{
    public void Configure(EntityTypeBuilder<UserProfile> builder)
    {
        builder.ToTable("Profiles");

        builder.HasKey(profile => profile.Id);

        builder.Property(profile => profile.UserId)
        .IsRequired();

        builder.Property(profile => profile.FirstName)
        .IsRequired()
        .HasMaxLength(100);

        builder.Property(profile => profile.LastName)
        .IsRequired()
        .HasMaxLength(100);

        builder.Property(profile => profile.DisplayEmail)
        .HasMaxLength(256)
        .IsRequired(false);


        builder.Property(profile => profile.AvatarUrl)
        .HasMaxLength(1024)
        .IsRequired(false);

        builder.Property(profile => profile.UpdatedAtUtc)
        .IsRequired();

        builder.HasOne(profile => profile.User)
        .WithOne(user => user.Profile)
        .HasForeignKey<UserProfile>(profile => profile.UserId)
        .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(profile => profile.UserId)
        .IsUnique()
        .HasDatabaseName("IX_Profiles_UserId");


    }
}
