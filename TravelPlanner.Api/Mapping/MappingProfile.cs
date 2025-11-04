using AutoMapper;
using TravelPlanner.Business.DTOs;
using TravelPlanner.Data.Entities;

namespace TravelPlanner.Api.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // From DTO -> Entity
            CreateMap<DestinationCreateDto, Destination>();

            // From Entity -> DTO
            CreateMap<Destination, DestinationDto>();
        }
    }
}
