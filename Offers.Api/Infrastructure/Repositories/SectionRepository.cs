using Microsoft.EntityFrameworkCore;
using Offers.Api.Domain.Entities;
using Offers.Api.Domain.Repositories;
using Offers.Api.Infrastructure.Data;

namespace Offers.Api.Infrastructure.Repositories
{
    public class SectionRepository : ISectionRepository
    {
        AppdbContext _db;
        public SectionRepository(AppdbContext db)
        {
            _db = db;
        }
        public async Task<IEnumerable<Section>> GetAllAsync()
        {
            return await _db.Sections.Include(o=>o.Offers).ToListAsync();
        }
        public async Task AddSectionAsync(Section section)
        {
            await _db.Sections.AddAsync(section);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteSectionAsync(int id)
        {
            var section = await _db.Sections.FindAsync(id);
            _db.Remove(section);
            await _db.SaveChangesAsync();
        }

        public async Task<Section> GetByIdAsync(int id)
        {
            return await _db.Sections.Include(o => o.Offers).FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task UpdateSectionAsync(Section section)
        {
            _db.Sections.Update(section);
            await _db.SaveChangesAsync();
        }

        public async Task<IEnumerable<Offer>> GetOffersBySectionIdAsync(int sectionId)
        {
            return await _db.Offers
                .Where(o => o.SectionId == sectionId)
                .ToListAsync();
        }

    }
}
