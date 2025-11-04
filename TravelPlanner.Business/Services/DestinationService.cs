using AutoMapper;
using TravelPlanner.Business.DTOs;
using TravelPlanner.Business.Interfaces;
using TravelPlanner.Data.Entities;
using TravelPlanner.Data.Interfaces;

namespace TravelPlanner.Business.Services
{
    public class DestinationService : IDestinationService
    {
        private readonly IDestinationRepository _repo;
        private readonly IMapper _mapper;

        public DestinationService(IDestinationRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<DestinationDto>> GetAllAsync()
        {
            var entities = await _repo.GetAllAsync();
            return _mapper.Map<IEnumerable<DestinationDto>>(entities);
        }

        public async Task<DestinationDto?> GetByIdAsync(int id)
        {
            var entity = await _repo.GetByIdAsync(id);
            return entity == null ? null : _mapper.Map<DestinationDto>(entity);
        }

        public async Task<DestinationDto> AddAsync(DestinationCreateDto dto)
        {
            var entity = _mapper.Map<Destination>(dto);
            await _repo.AddAsync(entity);
            await _repo.SaveChangesAsync();
            return _mapper.Map<DestinationDto>(entity);
        }

        public async Task<DestinationDto?> UpdateAsync(int id, DestinationCreateDto dto)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return null;

            _mapper.Map(dto, entity);
            await _repo.UpdateAsync(entity);
            await _repo.SaveChangesAsync();

            return _mapper.Map<DestinationDto>(entity);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return false;

            await _repo.DeleteAsync(entity);
            await _repo.SaveChangesAsync();
            return true;
        }

        public async Task<(IEnumerable<DestinationDto> Items, int Total)> SearchAsync(
            string? name,
            string? country,
            string? city,
            int page,
            int pageSize)
        {
            var (entities, total) = await _repo.SearchAsync(
                name, country, city, null, null, page, pageSize);

            var dtos = _mapper.Map<IEnumerable<DestinationDto>>(entities);
            return (dtos, total);
        }
    }
}
