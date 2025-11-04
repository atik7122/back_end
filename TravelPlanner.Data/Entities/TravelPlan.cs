using System;
using System.Collections.Generic;


namespace TravelPlanner.Data.Entities;

public class TravelPlan
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }
    public string Title { get; set; } = null!;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal Budget { get; set; }
    public ICollection<ItineraryItem> ItineraryItems { get; set; } = new List<ItineraryItem>();
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
