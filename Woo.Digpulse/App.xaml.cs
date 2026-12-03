using Microsoft.Extensions.DependencyInjection;
using System;
using System.Windows;
using FreeSql;
using Woo.DigiPulse.DataAccess;
using Woo.DigiPulse.IDataAccess;
using Woo.DigiPulse.Models;
using Woo.DigiPulse.ViewModels;
using Woo.DigiPulse.Views;
using Woo.Persistent.Freesql.Domain;
using Woo.Persistent.Freesql.Infrastructure;

namespace Woo.Digpulse
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static IServiceProvider ServiceProvider { get; private set; } = null!;

        public PgSqlOptions PgSqlConfig { get; private set; } = null!;

        protected override  void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var services = new ServiceCollection();
            ConfigService(services);
            ServiceProvider = services.BuildServiceProvider();
            PgSqlConfig = ServiceProvider.GetRequiredService<PgSqlOptions>();

            // 确保实体所在程序集已加载，并触发上下文初始化（开发环境扫描并创建不存在的表）
            _ = typeof(UserModel);
            ServiceProvider.GetRequiredService<IFreeSqlDbContext>();

            // 开发环境补入内置账号；生产环境不写入任何初始数据
            if (PgSqlConfig.IsDevelopment)
            {
                ServiceProvider.GetRequiredService<DemoDataInitializer>().Initialize();
            }

            // 登录窗口是模态窗口，关闭时不能直接退出程序，所以先使用显式退出模式
            ShutdownMode = ShutdownMode.OnExplicitShutdown;

            // 1. 先显示登录窗口，View 及其 ViewModel 均由 IOC 容器创建
            var loginView = ServiceProvider.GetRequiredService<LoginView>();
            if (loginView.ShowDialog() != true)
            {
                // 登录未通过（取消或关闭），退出程序
                Shutdown();
                return;
            }

            // 2. 登录成功后显示主窗口
            var mainView = ServiceProvider.GetRequiredService<MainView>();
            ShutdownMode = ShutdownMode.OnLastWindowClose;
            MainWindow = mainView;
            mainView.Show();
        }

        private void ConfigService(ServiceCollection services)
        {
            // 配置（从 App.config 的 connectionStrings / appSettings 读取）
            var pgSqlConfig = PgSqlOptions.Load();
            services.AddSingleton(pgSqlConfig);

            // FreeSql 上下文（数据访问层可直接注入 IFreeSqlDbContext）
            services.AddFreeSqlDbContext(new FreeSqlOptions
            {
                ConnectionString = pgSqlConfig.ConnectionString,
                DbType = DataType.PostgreSQL,
                IsDevelopment = pgSqlConfig.IsDevelopment
            });

            // 数据 / 服务层
            services.AddSingleton<ILoginService, DemoLoginService>();
            services.AddSingleton<DemoDataInitializer>();

            // ViewModel 层
            services.AddTransient<LoginViewModel>();
            services.AddSingleton<MainViewModel>();

            // View 层
            services.AddTransient<LoginView>();
            services.AddTransient<MainView>();
        }
    }

}
