using Offers.Api.Application.Extensions;
using Offers.Api.Domain.Repositories;
using Offers.Api.Infrastructure.Repositories;

namespace Offers.Api.Infrastructure.Extensions
{
    public static class OfferRepositoryExtension
    {
        public static IServiceCollection AddOfferRepository(this IServiceCollection services) {
            services.AddScoped<IOfferRepository, OfferRepository>();
            return services;
        }
    }
}
