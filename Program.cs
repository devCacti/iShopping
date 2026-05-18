using iShopping.Data;
using iShopping.Extentions;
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
            services.AddDbContext<AppDbContext>();
            services.AddTransient<CsvExporter>();

            services.AddControllers();
            services.AddForms();

            ServiceProvider provider = services.BuildServiceProvider();

            ApplicationConfiguration.Initialize();

            ApplicationContext context = provider.GetRequiredService<ApplicationContext>();
            context.MainForm = provider.GetRequiredService<ProductsForm>();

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