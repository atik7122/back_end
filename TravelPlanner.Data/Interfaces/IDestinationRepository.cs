using TravelPlanner.Data.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace TravelPlanner.Data.Interfaces
{
    public interface IDestinationRepository : IRepository<Destination>
    {
        Task<(IEnumerable<Destination> Items, int Total)> SearchAsync(
            string? name,
            string? country,
            string? city,
            double? minRating,
            decimal? maxCost,
            int page,
            int pageSize
        );
    }
}
