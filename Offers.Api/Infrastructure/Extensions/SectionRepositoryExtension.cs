using Offers.Api.Domain.Repositories;
using Offers.Api.Infrastructure.Repositories;

namespace Offers.Api.Infrastructure.Extensions
{
    public static class SectionRepositoryExtension
    {
        public static IServiceCollection AddSectionRepository(this IServiceCollection services) { 
            services.AddScoped<ISectionRepository,SectionRepository>();
            return services;
        }
    }
}
