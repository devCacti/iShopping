using iShopping.Data;
using iShopping.Extentions;
using iShopping.Forms;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace iShopping
{
    public static class Program
    {
        [STAThread]
        static void Main()
        {
            // Garantir que todas as exceções não tratadas sejam capturadas e exibidas de forma amigável
            Application.ThreadException += OnThreadException;
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;

            ServiceCollection services = new();

            services.AddSingleton<ApplicationContext>();    // Serviço da AppContext
            services.AddSingleton<SessionState>();          // Serviço do SessionState, gere quem está "Logged In"
            services.AddDbContext<AppDbContext>();          // Serviço da AppDbContext, para gerir a base de dados
            services.AddTransient<CsvExporter>();           // Serviço do exportador CSV

            services.AddControllers();  // Adiciona todos os Controllers existentes
            services.AddForms();        // Adiciona todos os Forms existentes (User Controls não contam)

            // Inicializar o service provider
            ServiceProvider provider = services.BuildServiceProvider();

            // Configurar a aplicação
            ApplicationConfiguration.Initialize();

            // Configurar contextos da aplicação
            ApplicationContext context = provider.GetRequiredService<ApplicationContext>();

            // Configurar o "MainForm" para ser o primeiro a ser mostrado ao iniciar a aplicação
            context.MainForm = provider.GetRequiredService<MainForm>();

            // Aplicar Migrações quando o utilizador iniciar a aplicação
            using (var dbContext = new AppDbContext())
            {
                dbContext.Database.Migrate();
            }

            // Iniciar a aplicação
            Application.Run(context);
        }


        /// <summary>
        /// Função para navegar entre forms, facilita a transição entre páginas.
        /// Ao usar o IServiceProvider "provider" podemos ter todos os serviços configurados em todos os forms incluindo o AppDbContext
        /// </summary>
        /// <typeparam name="TForm">Form de destino pretendido</typeparam>
        /// <param name="provider">Permite que a transição entre forms não requira mais do que um parametro</param>
        public static void NavigateTo<TForm>(IServiceProvider provider) where TForm : Form
        {
            // Obter o contexto da aplicação
            ApplicationContext context = provider.GetRequiredService<ApplicationContext>();

            // Qual o form anterior
            Form? previous = context.MainForm;

            // Criar o form de destino e mostrar
            TForm next = provider.GetRequiredService<TForm>();
            context.MainForm = next;
            next.Show();

            // Fechar o form anterior, se existir
            previous?.Close();
        }

        private static void OnThreadException(object sender, ThreadExceptionEventArgs e)
        {
            MessageBox.Show(
                $"Ocorreu um erro inesperado:\n\n{e.Exception.Message}",
                "Erro",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }

        private static void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            MessageBox.Show(
                $"Ocorreu um erro fatal:\n\n{(e.ExceptionObject as Exception)?.Message}",
                "Erro Fatal",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }
}