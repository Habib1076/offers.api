using Offers.Api.Application.Services;

namespace Offers.Api.Application.Extensions
{
    public static class SectionServiceExtension
    {
        public static IServiceCollection AddSectionService(this IServiceCollection services) { 
            services.AddScoped<ISectionService, SectionService>();
            return services;
        }
    }
}
