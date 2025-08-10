using LAE_MMV.Services;
using LAE_MMV.Services.Calculation;
using LAE_MMV.Services.Data;
using LAE_MMV.Services.Export;
using LAE_MMV.Services.Visualization;
using LAE_MMV.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace LAE_MMV
{
    public partial class App : Application
    {
        public static IServiceProvider ServiceProvider { get; private set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var services = new ServiceCollection();
            ConfigureServices(services);
            ServiceProvider = services.BuildServiceProvider();
        }

        private void ConfigureServices(IServiceCollection services)
        {
            // Регистрация сервисов
            services.AddSingleton<IMineDataService, MineDataService>();
            services.AddSingleton<IConfigCryptoService>(_ =>
                new ConfigCryptoService("secret_key_12345", "init_vector_123"));

            // Сервисы расчетов
            services.AddTransient<IAirflowCalculator, AirflowCalculator>();
            services.AddTransient<IFireStabilityCalculator, FireStabilityCalculator>();

            // Сервисы визуализации
            services.AddSingleton<IMineVisualizer, MineVisualizer>();
            services.AddSingleton<IGraphBuilder, GraphBuilder>();

            // Сервисы экспорта
            services.AddSingleton<IReportGenerator, ReportGenerator>();

            // ViewModels
            services.AddTransient<MainViewModel>();
        }
    }
}