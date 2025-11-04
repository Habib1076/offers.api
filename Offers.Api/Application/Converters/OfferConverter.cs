using Offers.Api.Application.DTOs;
using Offers.Api.Domain.Entities;

namespace Offers.Api.Application;

internal static class OfferConverter
{
    public static Offer ToOfferEntity(this OfferRequestDTO dto) => new() 
    { 
            Name = dto.OfferName,
            Description = dto.OfferDescription,
            SectionId = dto.SectionId,
        
    };

    public static void MapToUpdateEntity(this OfferRequestDTO dto, Offer entity)
    {
        entity.Name = dto.OfferName;
        entity.Description = dto.OfferDescription;
        entity.SectionId = dto.SectionId;
    }

    public static OfferResponseDTO ToOfferResponseDto(this Offer o) => new()
    {
        Id = o.Id,
        OfferName = o.Name,
        OfferDescription = o.Description,
        SectionId = o.SectionId,
        CreatedAt = o.CreatedAt,
    };

    public static GetOffersDTO ToGetOffersResponse(this Offer offer) => new() 
    { 
            Id = offer.Id,
            OfferName = offer.Name,
            OfferDescription = offer.Description,
            SectionName = offer.Section.Name,
            CreatedAt = offer.CreatedAt,
    };

}