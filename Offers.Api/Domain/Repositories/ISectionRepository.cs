using Offers.Api.Domain.Entities;

namespace Offers.Api.Domain.Repositories
{
    public interface ISectionRepository
    {
        Task<IEnumerable<Section>> GetAllAsync(); 
        Task<Section> GetByIdAsync(int id);
        Task AddSectionAsync(Section section);
        Task UpdateSectionAsync(Section section);
        Task DeleteSectionAsync(int id);
        Task<IEnumerable<Offer>> GetOffersBySectionIdAsync(int sectionId);
    }
}
