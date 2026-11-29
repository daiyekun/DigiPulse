using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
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
            _viewModel.LoginFailed += ViewModel_LoginFailed;
            _viewModel.PropertyChanged += ViewModel_PropertyChanged;
            Closed += LoginView_Closed;
        }

        /// <summary>
        /// 打开窗口后自动聚焦到账号输入框
        /// </summary>
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            UserNameInput.Focus();
            Keyboard.Focus(UserNameInput);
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

        /// <summary>
        /// 登录失败：清空密码框（保留账号，方便重新输入）
        /// </summary>
        private void ViewModel_LoginFailed(object? sender, EventArgs e)
        {
            PasswordInput.Clear();
        }

        /// <summary>
        /// 登录中状态变化时，启动 / 停止加载动画
        /// </summary>
        private void ViewModel_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName != nameof(LoginViewModel.IsLogging)) return;

            if (_viewModel.IsLogging)
            {
                SpinnerTransform.BeginAnimation(
                    RotateTransform.AngleProperty,
                    new DoubleAnimation(0, 360, TimeSpan.FromMilliseconds(900))
                    {
                        RepeatBehavior = RepeatBehavior.Forever
                    });
            }
            else
            {
                SpinnerTransform.BeginAnimation(RotateTransform.AngleProperty, null);
            }
        }

        private void LoginView_Closed(object? sender, EventArgs e)
        {
            _viewModel.LoginSucceeded -= ViewModel_LoginSucceeded;
            _viewModel.LoginFailed -= ViewModel_LoginFailed;
            _viewModel.PropertyChanged -= ViewModel_PropertyChanged;
            Closed -= LoginView_Closed;
        }

        //因为简单，没有数据对接就采用这种方式
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
