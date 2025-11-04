using Offers.Api.Application.Common.Exceptions;
using Offers.Api.Application.Converters;
using Offers.Api.Application.DTOs;
using Offers.Api.Application.DTOs.SectionsDTOs;
using Offers.Api.Domain.Entities;
using Offers.Api.Domain.Repositories;

namespace Offers.Api.Application.Services
{
    public interface ISectionService
    {
        Task<IEnumerable<GetSectionsDTO>> GetAllSections();
        Task<GetSectionsDTO> GetSectionById(int id);
        Task<SectionResponseDTO> AddSection(SectionRequestDTO AddRequestDTO);
        Task<SectionResponseDTO> UpdateSection(SectionRequestDTO updateRequestDTO, int Id);
        Task<SectionResponseDTO> DeleteSection(int id);
        Task<IEnumerable<GetOffersDTO>> GetOffersBySectionId(int sectionId);
    }
    public class SectionService : ISectionService
    {
        private readonly ISectionRepository _sectionRepository;
        public SectionService(ISectionRepository sectionRepository)
        {
            _sectionRepository = sectionRepository;
        }
        public async Task<IEnumerable<GetSectionsDTO>> GetAllSections()
        {
            var sections = await _sectionRepository.GetAllAsync();
            var response = sections.Select(s => s.ToGetSectionResponse());
            return response;
        }
        public async Task<GetSectionsDTO> GetSectionById(int id)
        {
            var section = await _sectionRepository.GetByIdAsync(id);
            var response = section.ToGetSectionResponse();
            return response;
        }
        public async Task<SectionResponseDTO> AddSection(SectionRequestDTO AddRequestDTO)
        {
            if (AddRequestDTO == null || !AddRequestDTO.IsValid()) { 
                throw new BadRequestException("Invalid offer payload.");
            }

            var sectionEntity = AddRequestDTO.ToSectionEntity();
            await _sectionRepository.AddSectionAsync(sectionEntity);
            var response = sectionEntity.ToSectionResponseDTO();
            return response;
        }

        public async Task<SectionResponseDTO> UpdateSection(SectionRequestDTO updateRequestDTO, int Id)
        {
            if (updateRequestDTO == null || !updateRequestDTO.IsValid()) { 
                throw new BadRequestException("Invalid Section payload.");
            }

            var section = await _sectionRepository.GetByIdAsync(Id);
            if (section is null)
                throw new NotFoundException($"Section {Id} not found.");

            updateRequestDTO.MapToUpdateEntity(section);
            await _sectionRepository.UpdateSectionAsync(section);
            var response = section.ToSectionResponseDTO();
            return response;
        }

        public async Task<SectionResponseDTO> DeleteSection(int id)
        {
            if(id<= 0) throw new NotFoundException($"Section {id} not found.");

            var section = await _sectionRepository.GetByIdAsync(id);
            if(section is null) new NotFoundException($"Section {id} not found.");

            var response = section.ToSectionResponseDTO();
            await _sectionRepository.DeleteSectionAsync(id);
            return response;

        }

        public async Task<IEnumerable<GetOffersDTO>> GetOffersBySectionId(int sectionId)
        {
            if (sectionId <= 0)
                throw new NotFoundException($"Section {sectionId} not found.");

            var section = await _sectionRepository.GetByIdAsync(sectionId);
            if (section is null)
                throw new NotFoundException($"Section {sectionId} not found.");

            var offers = await _sectionRepository.GetOffersBySectionIdAsync(sectionId);

            return offers.Select(o => o.ToGetOffersResponse());
        }

    }
}
