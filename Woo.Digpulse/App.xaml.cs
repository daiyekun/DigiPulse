using Microsoft.Extensions.DependencyInjection;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Windows;
using Woo.DigiPulse.ViewModels;

namespace Woo.Digpulse
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static IServiceProvider ServiceProvider { get; private set; } = null!;
        protected override  void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);


            var services = new ServiceCollection();
            ConfigService(services);
            ServiceProvider = services.BuildServiceProvider();
        }

        private void ConfigService(ServiceCollection services)
        {
            services.AddTransient<LoginViewModel>();
        }
    }

}
