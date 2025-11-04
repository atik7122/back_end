using System;

namespace TravelPlanner.Data.Entities;

public class ItineraryItem
{
    public int Id { get; set; }
    public int TravelPlanId { get; set; }
    public TravelPlan? TravelPlan { get; set; }
    public DateTime Date { get; set; }
    public string Activity { get; set; } = null!;
    public string Location { get; set; } = null!;
    public decimal Cost { get; set; }
}
