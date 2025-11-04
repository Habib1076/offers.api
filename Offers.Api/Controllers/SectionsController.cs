using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Offers.Api.Application.DTOs.SectionsDTOs;
using Offers.Api.Application.Services;

namespace Offers.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SectionsController : ControllerBase
    {
        private readonly ISectionService _sectionService;
        public SectionsController(ISectionService sectionService)
        {
            _sectionService = sectionService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllSections()
        {
            var result = await _sectionService.GetAllSections();
            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetSectionById(int id)
        {
            var result = await _sectionService.GetSectionById(id);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> AddSection(SectionRequestDTO addRequestDTO) { 
            var result = await _sectionService.AddSection(addRequestDTO);
            return Ok(result);
        }
        [HttpPut("{Id}")]
        public async Task<IActionResult> UpdateSection(SectionRequestDTO updateRequestDTO,int Id)
        {
            var result = await _sectionService.UpdateSection(updateRequestDTO, Id);
            return Ok(result);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSection(int id)
        {
            var result = await _sectionService.DeleteSection(id);
            return Ok(result);
        }
        [HttpGet("{id}/offers")]
        public async Task<IActionResult> GetOffersBySectionId(int id)
        {
            var result = await _sectionService.GetOffersBySectionId(id);
            return Ok(result);
        }


    }
}
