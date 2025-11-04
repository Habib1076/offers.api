using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Offers.Api.Application.DTOs;
using Offers.Api.Application.Services;
using Offers.Api.Domain.Entities;

namespace Offers.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OffersController : ControllerBase
    {
        private readonly IOfferService _offerService;
        public OffersController(IOfferService serviceService) {
            _offerService = serviceService;
        }
        [HttpPost]
        public async Task<IActionResult> AddOffer(OfferRequestDTO addOfferRequestDTO)
        {
            var result = await _offerService.AddOffer(addOfferRequestDTO);
            return Ok(result);
        }
        [HttpGet]
        public async Task<IActionResult> GetAllOffers()
        {
            var result = await _offerService.GetAllOffers();
            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOfferById(int id)
        {
            var result = await _offerService.GetOfferById(id);
            return Ok(result);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOffer(OfferRequestDTO updateOfferRequestDTO, int id)
        {
            var result = await _offerService.UpdateOffer(updateOfferRequestDTO, id);
            return Ok(result);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOffer(int id)
        {
            var result = await _offerService.DeleteOffer(id);
            return Ok(result);
        }
    }
    
}
