using System;
using System.Windows;
using Woo.DigiPulse.ViewModels;

namespace Woo.DigiPulse.Views
{
    /// <summary>
    /// LoginView.xaml 的交互逻辑
    /// </summary>
    public partial class LoginView : Window
    {
        private readonly LoginViewModel _viewModel;

        /// <summary>
        /// 构造函数，ViewModel 由 IOC 容器注入
        /// </summary>
        public LoginView(LoginViewModel viewModel)
        {
            InitializeComponent();

            _viewModel = viewModel ?? throw new ArgumentNullException(nameof(viewModel));
            DataContext = _viewModel;

            _viewModel.LoginSucceeded += ViewModel_LoginSucceeded;
            Closed += LoginView_Closed;
        }

        /// <summary>
        /// 登录成功：关闭登录窗口并返回 true，调用方据此显示主窗口
        /// </summary>
        private void ViewModel_LoginSucceeded(object? sender, EventArgs e)
        {
            try
            {
                // 模态窗口：设置 DialogResult = true，调用方据此继续流程（并自动关闭窗口）
                DialogResult = true;
            }
            catch (InvalidOperationException)
            {
                // 非模态窗口不支持 DialogResult，直接关闭
                Close();
            }
        }

        private void LoginView_Closed(object? sender, EventArgs e)
        {
            _viewModel.LoginSucceeded -= ViewModel_LoginSucceeded;
            Closed -= LoginView_Closed;
        }

        //因为简单，没有数据对接就采用这种方式
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
