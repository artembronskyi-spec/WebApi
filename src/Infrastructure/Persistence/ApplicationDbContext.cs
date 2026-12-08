using System.Reflection;
using Domain.Rooms;
using Domain.Amenities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : DbContext(options)
{
    public DbSet<Room> Rooms { get; init; }
    public DbSet<Amenity> Amenities { get; init; }
    public DbSet<RoomImage> RoomImages { get; init; }
    public DbSet<RoomAmenity> RoomAmenities { get; init; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(modelBuilder);
    }
}