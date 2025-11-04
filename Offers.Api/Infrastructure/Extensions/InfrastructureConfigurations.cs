using Microsoft.EntityFrameworkCore;
using Offers.Api.Infrastructure.Data;
using System;

namespace Offers.Api.Infrastructure.Extensions
{
    public static class InfrastructureConfigurations
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services,IConfiguration config) {

            services.AddDbContext<AppdbContext>(options =>
                options.UseSqlServer(config.GetConnectionString("connection")));

            //services.AddDbContext<AppdbContext>(options =>
            //    options.UseInMemoryDatabase("MyDb"));


            services.AddOfferRepository();
            services.AddSectionRepository();
            return services;
        }
    }
}
