using System;


namespace TravelPlanner.Data.Entities;

public class Destination
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Country { get; set; } = null!;
    public string City { get; set; } = null!;
    public string? Description { get; set; }
    public decimal AvgCost { get; set; }
    public double Rating { get; set; }
    public bool IsActive { get; set; } = true;
}
