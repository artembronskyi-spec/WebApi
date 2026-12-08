using Domain.Amenities;
using Domain.Rooms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class RoomAmenityConfiguration : IEntityTypeConfiguration<RoomAmenity>
{
    public void Configure(EntityTypeBuilder<RoomAmenity> builder)
    {
        builder.ToTable("room_amenities");

        builder.HasKey(x => new { x.RoomId, x.AmenityId });

        builder.Property(x => x.RoomId)
            .HasConversion(x => x.Value, x => new RoomId(x));

        builder.Property(x => x.AmenityId)
            .HasConversion(x => x.Value, x => new AmenityId(x));

        builder.HasOne(x => x.Room)
            .WithMany(x => x.Amenities)
            .HasForeignKey(x => x.RoomId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Amenity)
            .WithMany(x => x.Rooms)
            .HasForeignKey(x => x.AmenityId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}