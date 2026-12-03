using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.ComponentModel;
using System.Threading.Tasks;
using Woo.DigiPulse.IDataAccess;
using Woo.DigiPulse.Models;

namespace Woo.DigiPulse.ViewModels
{
    /// <summary>
    /// 登录界面 ViewModel。
    /// 依赖 <see cref="ILoginService"/> 与 <see cref="MainViewModel"/>，由 IOC 容器注入。
    /// </summary>
    public partial class LoginViewModel : ObservableObject
    {
        private readonly ILoginService _loginService;
        private readonly MainViewModel _mainViewModel;

        public LoginViewModel(ILoginService loginService, MainViewModel mainViewModel)
        {
            _loginService = loginService ?? throw new ArgumentNullException(nameof(loginService));
            _mainViewModel = mainViewModel ?? throw new ArgumentNullException(nameof(mainViewModel));

            // User 为嵌套对象，需要单独订阅其属性变化，用于刷新登录按钮的可用状态
            User.PropertyChanged += User_PropertyChanged;
        }

        /// <summary>
        /// 绑定账号密码，放到 UserModel 里面
        /// </summary>
        [ObservableProperty]
        private UserModel _user = new();

        /// <summary>
        /// 登录失败 / 异常提示
        /// </summary>
        [ObservableProperty]
        private string _failedMsg = string.Empty;

        /// <summary>
        /// 登录中标记，防止重复点击
        /// </summary>
        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(LoginCommand))]
        private bool _isLogging;

        /// <summary>
        /// 登录成功后触发。视图收到该事件后自行关闭窗口并返回结果，
        /// ViewModel 不直接依赖任何窗口类型。
        /// </summary>
        public event EventHandler? LoginSucceeded;

        /// <summary>
        /// 登录失败后触发。视图收到该事件后可清空密码框等界面处理。
        /// </summary>
        public event EventHandler? LoginFailed;

        /// <summary>
        /// 登录命令
        /// </summary>
        [RelayCommand(CanExecute = nameof(CanLogin))]
        private async Task LoginAsync()
        {
            IsLogging = true;
            FailedMsg = string.Empty;
            try
            {
                LoginResult result = await _loginService.LoginAsync(User);

                if (result.Success)
                {
                    FailedMsg = string.Empty;

                    // 登录成功后先写入主窗口 ViewModel 的全局用户信息，再通知视图关闭登录窗口
                    _mainViewModel.GlobalUserInfo = result.User ?? User;

                    LoginSucceeded?.Invoke(this, EventArgs.Empty);
                }
                else
                {
                    FailedMsg = result.Message;
                    // 密码框由视图自行清空（PasswordBox 需要用 Clear() 保证内部状态同步）
                    LoginFailed?.Invoke(this, EventArgs.Empty);
                }
            }
            catch (OperationCanceledException)
            {
                FailedMsg = "登录已取消";
            }
            catch (Exception ex)
            {
                FailedMsg = $"登录异常：{ex.Message}";
            }
            finally
            {
                IsLogging = false;
            }
        }

        /// <summary>
        /// 控制登录按钮是否可用：不在登录中，并且用户名密码不为空
        /// </summary>
        private bool CanLogin()
        {
            if (IsLogging) return false;
            if (User == null) return false;
            return !string.IsNullOrWhiteSpace(User.UserName) && !string.IsNullOrWhiteSpace(User.Password);
        }

        /// <summary>
        /// User 被替换时，重新挂接属性变化订阅
        /// </summary>
        partial void OnUserChanged(UserModel? oldValue, UserModel newValue)
        {
            if (oldValue is not null)
            {
                oldValue.PropertyChanged -= User_PropertyChanged;
            }

            if (newValue is not null)
            {
                newValue.PropertyChanged += User_PropertyChanged;
            }

            LoginCommand.NotifyCanExecuteChanged();
        }

        /// <summary>
        /// 账号或密码变化时，刷新登录命令的可用状态
        /// </summary>
        private void User_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName is nameof(UserModel.UserName) or nameof(UserModel.Password))
            {
                LoginCommand.NotifyCanExecuteChanged();
            }
        }
    }
}
