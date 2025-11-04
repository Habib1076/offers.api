using Offers.Api.Application.Services;

namespace Offers.Api.Application.Extensions
{
    public static class OfferServiceExtension
    {
        public static IServiceCollection AddOfferService(this IServiceCollection services)
        {
            services.AddScoped<IOfferService, OfferService>();
            return services;
        }
    }
}
