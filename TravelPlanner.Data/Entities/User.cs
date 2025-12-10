using System;
using System.Collections.Generic;

namespace TravelPlanner.Data.Entities;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public ICollection<TravelPlan> TravelPlans { get; set; } = new List<TravelPlan>();
}
