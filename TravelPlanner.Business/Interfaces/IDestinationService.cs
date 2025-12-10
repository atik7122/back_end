using TravelPlanner.Business.DTOs;

namespace TravelPlanner.Business.Interfaces
{
    public interface IDestinationService
    {
        Task<IEnumerable<DestinationDto>> GetAllAsync();
        Task<DestinationDto?> GetByIdAsync(int id);
        Task<DestinationDto> AddAsync(DestinationCreateDto dto);
        Task<DestinationDto?> UpdateAsync(int id, DestinationCreateDto dto);
        Task<bool> DeleteAsync(int id);
        Task<(IEnumerable<DestinationDto> Items, int Total)> SearchAsync(
            string? name,
            string? country,
            string? city,
            int page,
            int pageSize
        );
    }
}
