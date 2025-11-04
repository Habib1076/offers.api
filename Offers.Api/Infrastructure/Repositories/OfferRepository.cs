using Microsoft.EntityFrameworkCore;
using Offers.Api.Domain.Entities;
using Offers.Api.Domain.Repositories;
using Offers.Api.Infrastructure.Data;

namespace Offers.Api.Infrastructure.Repositories
{
    public class OfferRepository : IOfferRepository
    {
        private readonly AppdbContext _db;
        public OfferRepository(AppdbContext db)
        {
            _db = db;
        }
        public async Task<IEnumerable<Offer>> GetAllAsync()
        {
            return await _db.Offers.Include(o=>o.Section).ToListAsync();
        }

        public async Task<Offer> GetByIdAsync(int id)
        {
            return await _db.Offers.Include(o => o.Section).FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task AddOfferAsync(Offer offer)
        {
            await _db.Offers.AddAsync(offer);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateOfferAsync(Offer offer)
        {
            _db.Offers.Update(offer);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteOfferAsync(Offer offer)
        {
            _db.Offers.Remove(offer);
            await _db.SaveChangesAsync();
        }
    }
}
