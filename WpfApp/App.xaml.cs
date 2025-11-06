using System;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using WpfApp.Data;
using WpfApp.Services;
using WpfApp.ViewModels;

namespace WpfApp
{
    public partial class App : Application
    {
        public IServiceProvider ServiceProvider { get; private set; } = default!;

        protected override void OnStartup(StartupEventArgs e)
        {
            var services = new ServiceCollection();

            // register dependencies
            services.AddSingleton<IProductRepository, SqlProductRepository>();
            services.AddSingleton<IProductService, ProductService>();
            services.AddSingleton<MainViewModel>();
            services.AddSingleton<MainWindow>();

            ServiceProvider = services.BuildServiceProvider();

            var main = ServiceProvider.GetRequiredService<MainWindow>();
            main.Show();
            base.OnStartup(e);
        }
    }
}
