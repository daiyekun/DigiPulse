using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Text;
using Woo.DigiPulse.Models;

namespace Woo.DigiPulse.ViewModels
{
    public partial class LoginViewModel: ObservableObject
    {
        // 绑定账号密码，放到 UserModel 里面
        [ObservableProperty]
        private UserModel _user = new();

        [ObservableProperty]
        public string _failedMsg= string.Empty;

        // 登录中标记，防止重复点击
        [ObservableProperty]
        private bool _isLogging;

        /// <summary>
        /// 登录命令
        /// </summary>
        /// <returns></returns>
        [RelayCommand(CanExecute = nameof(CanLogin))]
        private async Task LoginAsync()
        {
            IsLogging = true;
            FailedMsg = string.Empty;
            try
            {
                // ========== 这里替换成你的登录逻辑 ==========
                bool ok = await DoLoginCheck(User.UserName, User.Password);
                if (ok)
                {
                    // 登录成功，比如跳转主窗口、保存token
                    FailedMsg = "登录成功";
                }
                else
                {
                    FailedMsg = "账号或密码错误";
                }
            }
            catch (System.Exception ex)
            {
                FailedMsg = $"登录异常：{ex.Message}";
            }
            finally
            {
                IsLogging = false;
            }
        }

        // 控制登录按钮是否可用：不在登录中，并且用户名密码不为空
        private bool CanLogin()
        {
            if (IsLogging) return false;
            if (User == null) return false;
            return !string.IsNullOrWhiteSpace(User.UserName) && !string.IsNullOrWhiteSpace(User.Password);
        }

        // 模拟登录校验方法，你替换成真实接口/数据库校验
        private Task<bool> DoLoginCheck(string userName, string pwd)
        {
            return Task.FromResult(userName == "admin" && pwd == "123456");
        }

    }
}
