using iShopping.Controllers;
using iShopping.Data;
using iShopping.Forms;
using Microsoft.Extensions.DependencyInjection;

namespace iShopping
{
    public static class Program
    {
        [STAThread]
        static void Main()
        {
            ServiceCollection services = new();

            services.AddSingleton<ApplicationContext>();
            services.AddSingleton<SessionState>();

            // Database
            services.AddDbContext<AppDbContext>();

            // Controllers
            services.AddScoped<UserController>();
            services.AddScoped<ItemTypeController>();
            services.AddScoped<ItemController>();
            services.AddScoped<BudgetController>();

            // Forms
            services.AddTransient<MainForm>();
            services.AddTransient<LoginForm>();
            services.AddTransient<RegisterForm>();
            services.AddTransient<ItemTypesForm>();
            services.AddTransient<ItemsForm>();
            services.AddTransient<BudgetsForm>();

            ServiceProvider provider = services.BuildServiceProvider();

            ApplicationConfiguration.Initialize();

            ApplicationContext context = provider.GetRequiredService<ApplicationContext>();
            context.MainForm = provider.GetRequiredService<ItemsForm>();

            Application.Run(context);
        }

        public static void NavigateTo<TForm>(IServiceProvider provider) where TForm : Form
        {
            ApplicationContext context = provider.GetRequiredService<ApplicationContext>();

            Form? previous = context.MainForm;

            TForm next = provider.GetRequiredService<TForm>();
            context.MainForm = next;
            next.Show();

            previous?.Close();
        }
    }
}