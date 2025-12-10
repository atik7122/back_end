namespace TravelPlanner.Business.DTOs
{
    public class DestinationCreateDto
    {
        public string Name { get; set; } = null!;
        public string Country { get; set; } = null!;
        public string City { get; set; } = null!;
        public string? Description { get; set; }
        public decimal AvgCost { get; set; }
        public double Rating { get; set; }
    }
}
