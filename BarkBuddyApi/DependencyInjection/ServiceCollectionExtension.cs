using BarkBuddyApi.Data;
using BarkBuddyApi.Mappers;
using Microsoft.EntityFrameworkCore;
using BarkBuddyApi.Services.AccountService;
using BarkBuddyApi.Services.DogService;
using BarkBuddyApi.Services.UserService;

namespace BarkBuddyApi.DependencyInjection
{
    public static class ServiceCollectionExtension
    {
        public static IServiceCollection AddApiServices(this IServiceCollection services)
        {
            services.AddDbContext<BarkBuddyDbContext>(options =>
                options.UseSqlServer(ConnectionString.GetConnectionString));

            services.AddScoped<IAccountService, AccountService>();
            services.AddScoped<IDogService, DogService>();
            services.AddScoped<IUserService, UserService>();

            return services;
        }
    }
}
