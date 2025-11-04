namespace Offers.Api.Application.Extensions
{
    public static class AddDependencyInjection
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddOfferService();
            services.AddSectionService();
            return services;
        }
    }
}
