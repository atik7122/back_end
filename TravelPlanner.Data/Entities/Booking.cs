using System;


namespace TravelPlanner.Data.Entities;

public enum BookingType { Flight, Hotel, Transport, Other }
public enum BookingStatus { Pending, Confirmed, Cancelled, Expired }

public class Booking
{
    public int Id { get; set; }
    public int TravelPlanId { get; set; }
    public TravelPlan? TravelPlan { get; set; }
    public BookingType BookingType { get; set; }
    public string Provider { get; set; } = null!;
    public decimal Price { get; set; }
    public BookingStatus Status { get; set; } = BookingStatus.Pending;
}
