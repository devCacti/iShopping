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
            services.AddTransient<ProductTypesForm>();
            services.AddTransient<ProductsForm>();
            services.AddTransient<BudgetsForm>();
            services.AddTransient<ReportsForm>();
            services.AddTransient<ShoppingListForm>();
            services.AddTransient<UsersManagementForm>();

            return services;
        }

        public static IServiceCollection AddControllers(this IServiceCollection services)
        {
            services.AddScoped<UserController>();
            services.AddScoped<ProductTypeController>();
            services.AddScoped<ProductController>();
            services.AddScoped<BudgetController>();
            services.AddScoped<ShoppingListController>();

            return services;
        }
    }
}
