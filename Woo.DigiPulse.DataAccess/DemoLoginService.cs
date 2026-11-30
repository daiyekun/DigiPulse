using System;
using System.Threading;
using System.Threading.Tasks;
using Woo.DigiPulse.IDataAccess;
using Woo.DigiPulse.Models;

namespace Woo.DigiPulse.DataAccess
{
    /// <summary>
    /// 演示用的本地登录实现（后续替换为真实接口 / 数据库实现）。
    /// 内置账号：admin，密码：123456
    /// </summary>
    public sealed class DemoLoginService : ILoginService
    {
        /// <summary>
        /// 演示账号
        /// </summary>
        public const string DemoUserName = "admin";

        /// <summary>
        /// 演示密码
        /// </summary>
        public const string DemoPassword = "123456";

        /// <inheritdoc/>
        public async Task<LoginResult> LoginAsync(UserModel user, CancellationToken cancellationToken = default)
        {
            if (user is null)
            {
                return LoginResult.Fail("登录信息为空");
            }

            // 模拟网络 / 数据库耗时
            await Task.Delay(300, cancellationToken);

            if (string.IsNullOrWhiteSpace(user.UserName) || string.IsNullOrWhiteSpace(user.Password))
            {
                return LoginResult.Fail("请输入账号和密码");
            }

            bool userNameMatched = string.Equals(user.UserName, DemoUserName, StringComparison.OrdinalIgnoreCase);
            bool passwordMatched = string.Equals(user.Password, DemoPassword, StringComparison.Ordinal);
            if (!userNameMatched || !passwordMatched)
            {
                return LoginResult.Fail("账号或密码错误");
            }

            user.RealName = string.IsNullOrWhiteSpace(user.RealName) ? "管理员" : user.RealName;
            user.EmployNum = string.IsNullOrWhiteSpace(user.EmployNum) ? "0001" : user.EmployNum;
            return LoginResult.Ok(user);
        }
    }
}
