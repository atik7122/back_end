using Microsoft.EntityFrameworkCore;
using TravelPlanner.Data.Entities;

namespace TravelPlanner.Data;

public class TravelPlannerDbContext : DbContext
{
    public TravelPlannerDbContext(DbContextOptions<TravelPlannerDbContext> options) : base(options) { }

    public DbSet<User> Users { get; set; } = null!;
    public DbSet<Destination> Destinations { get; set; } = null!;
    public DbSet<TravelPlan> TravelPlans { get; set; } = null!;
    public DbSet<ItineraryItem> ItineraryItems { get; set; } = null!;
    public DbSet<Booking> Bookings { get; set; } = null!;
}
