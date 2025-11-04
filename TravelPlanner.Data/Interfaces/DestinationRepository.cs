using Microsoft.EntityFrameworkCore;
using TravelPlanner.Data.Entities;
using TravelPlanner.Data.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TravelPlanner.Data.Repositories
{
    public class DestinationRepository : Repository<Destination>, IDestinationRepository
    {
        public DestinationRepository(TravelPlannerDbContext context) : base(context) { }

        public async Task<(IEnumerable<Destination> Items, int Total)> SearchAsync(
            string? name, string? country, string? city,
            double? minRating, decimal? maxCost, int page, int pageSize)
        {
            var query = _context.Destinations.AsQueryable();

            if (!string.IsNullOrEmpty(name))
                query = query.Where(d => d.Name.Contains(name));

            if (!string.IsNullOrEmpty(country))
                query = query.Where(d => d.Country.Contains(country));

            if (!string.IsNullOrEmpty(city))
                query = query.Where(d => d.City.Contains(city));

            if (minRating.HasValue)
                query = query.Where(d => d.Rating >= minRating.Value);

            if (maxCost.HasValue)
                query = query.Where(d => d.AvgCost <= maxCost.Value);

            var total = await query.CountAsync();
            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, total);
        }
    }
}
