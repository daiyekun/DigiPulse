using Woo.DigiPulse.Models;

namespace Woo.DigiPulse.IDataAccess
{
    /// <summary>
    /// 登录结果
    /// </summary>
    public sealed class LoginResult
    {
        private LoginResult(bool success, string message, UserModel? user)
        {
            Success = success;
            Message = message;
            User = user;
        }

        /// <summary>
        /// 是否登录成功
        /// </summary>
        public bool Success { get; }

        /// <summary>
        /// 提示信息（失败原因 / 成功提示）
        /// </summary>
        public string Message { get; }

        /// <summary>
        /// 登录成功后的用户信息
        /// </summary>
        public UserModel? User { get; }

        /// <summary>
        /// 登录成功
        /// </summary>
        public static LoginResult Ok(UserModel user) => new(true, "登录成功", user);

        /// <summary>
        /// 登录失败
        /// </summary>
        public static LoginResult Fail(string message) => new(false, message, null);
    }
}
