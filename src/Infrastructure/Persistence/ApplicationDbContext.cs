using System.Reflection;
using Domain.Amenities;
using Domain.Bookings;
using Domain.Guests;
using Domain.Rooms;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : DbContext(options)
{
    public DbSet<Room> Rooms { get; init; }
    public DbSet<Amenity> Amenities { get; init; }
    public DbSet<RoomImage> RoomImages { get; init; }
    public DbSet<RoomAmenity> RoomAmenities { get; init; }
    public DbSet<Guest> Guests { get; init; }
    public DbSet<Booking> Bookings { get; init; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(modelBuilder);
    }
}