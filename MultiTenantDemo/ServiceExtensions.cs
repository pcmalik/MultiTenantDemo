using Microsoft.EntityFrameworkCore;

namespace MultiTenantDemo
{
    public static class ServiceExtensions
    {
        public static void AddMultiTenantInfrastructure(this IServiceCollection services, IConfiguration config)
        {
            services.AddHttpContextAccessor();
            services.AddScoped<ITenantService, TenantService>();

            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(config.GetConnectionString("DefaultConnection")));

            services.AddMultiTenantSwagger();
        }
    }
}
