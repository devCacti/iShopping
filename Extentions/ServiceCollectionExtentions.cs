using iShopping.Controllers;
using iShopping.Forms;
using Microsoft.Extensions.DependencyInjection;

namespace iShopping.Extentions
{
    public static class ServiceCollectionExtentions
    {
        public static IServiceCollection AddForms(this IServiceCollection services)
        {
            services.AddTransient<MainForm>();
            services.AddTransient<LoginForm>();
            services.AddTransient<RegisterForm>();
            services.AddTransient<ItemTypesForm>();
            services.AddTransient<ItemsForm>();
            services.AddTransient<BudgetsForm>();

            return services;
        }

        public static IServiceCollection AddControllers(this IServiceCollection services)
        {
            services.AddScoped<UserController>();
            services.AddScoped<ItemTypeController>();
            services.AddScoped<ItemController>();
            services.AddScoped<BudgetController>();

            return services;
        }
    }
}
