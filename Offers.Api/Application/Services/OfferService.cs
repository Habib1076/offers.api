using Azure;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Offers.Api.Application.Common.Exceptions;
using Offers.Api.Application.DTOs;
using Offers.Api.Domain.Repositories;

namespace Offers.Api.Application.Services;

public interface IOfferService
{
    Task<OfferResponseDTO> AddOffer(OfferRequestDTO addOfferRequestDTO);
    Task<IEnumerable<GetOffersDTO>> GetAllOffers();
    Task<GetOffersDTO> GetOfferById(int id);
    Task<OfferResponseDTO> UpdateOffer(OfferRequestDTO addOfferRequestDTO, int id);
    Task<OfferResponseDTO> DeleteOffer(int id);
}
internal sealed class OfferService : IOfferService
{
    private readonly IOfferRepository _servicesRepository;
    public OfferService(IOfferRepository servicesRepository) {
        _servicesRepository = servicesRepository;
    }
    public async Task<OfferResponseDTO> AddOffer(OfferRequestDTO addOfferRequestDTO)
    {
            if (addOfferRequestDTO == null || !addOfferRequestDTO.IsValid())
            {
                    throw new BadRequestException("Invalid offer payload.");
            }

            var OfferEntity = addOfferRequestDTO.ToOfferEntity();
            await _servicesRepository.AddOfferAsync(OfferEntity);
            var response = OfferEntity.ToOfferResponseDto();

            return response;
    }

    public async Task<IEnumerable<GetOffersDTO>> GetAllOffers()
    {

        var offers = await _servicesRepository.GetAllAsync();
        var response = offers.Select(o => o.ToGetOffersResponse());
        return response;
    }

    public async Task<GetOffersDTO> GetOfferById(int id)
    {
        var offer = await _servicesRepository.GetByIdAsync(id);

        if (offer == null) throw new NotFoundException($"Offer with id {id} was not found.");

        var response = offer.ToGetOffersResponse();
        return response;
    }
    public async Task<OfferResponseDTO> UpdateOffer(OfferRequestDTO updateOfferRequestDTO,int id)
    {
        if(updateOfferRequestDTO == null || !updateOfferRequestDTO.IsValid())
        {
            throw new BadRequestException("Invalid offer payload.");
        }

        var offer = await _servicesRepository.GetByIdAsync(id);
        if (offer is null)
            throw new NotFoundException($"Offer {id} not found.");

        //offer.Name = updateOfferRequestDTO.OfferName;
        //offer.Description = updateOfferRequestDTO.OfferDescription;

        updateOfferRequestDTO.MapToUpdateEntity(offer);

        await _servicesRepository.UpdateOfferAsync(offer);


        var response = offer.ToOfferResponseDto();
        return response;
    }
    public async Task<OfferResponseDTO> DeleteOffer(int id) { 
        if (id <= 0)
        {
            throw new BadRequestException("Invalid offer id.");
        }
        var offer = await _servicesRepository.GetByIdAsync(id);
        if (offer is null)
            throw new NotFoundException($"Offer {id} not found.");
        var response = offer.ToOfferResponseDto();
        await _servicesRepository.DeleteOfferAsync(offer);
        return response;
    }
}
