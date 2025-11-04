using Offers.Api.Application.DTOs.SectionsDTOs;
using Offers.Api.Domain.Entities;

namespace Offers.Api.Application.Converters
{
    public static class SectionConverter
    {
        public static Section ToSectionEntity(this SectionRequestDTO requestDTO) => new()
        {
            Name = requestDTO.SectionName,
            Description = requestDTO.SectionDescription,
            
        };

        public static void MapToUpdateEntity(this SectionRequestDTO requestDTO,Section entity)
        {
            entity.Name = requestDTO.SectionName;
            entity.Description = requestDTO.SectionDescription;
        }

        public static SectionResponseDTO ToSectionResponseDTO(this Section s) => new()
        {
            Id = s.Id,
            SectionName = s.Name,
            SectionDescription = s.Description,
            CreatedAt = s.CreatedAt,
        };

        public static GetSectionsDTO ToGetSectionResponse(this Section s) => new GetSectionsDTO()
        {
            Id = s.Id,
            SectionName = s.Name,
            SectionDescription = s.Description,
            //Offers = s.Offers.Select(o=>o.ToGetOffersResponse()).ToList(),
            OffersCount = s.Offers.Count(),
            CreatedAt = s.CreatedAt,
        };
    }
}
