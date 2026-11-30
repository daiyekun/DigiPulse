using System.Threading;
using System.Threading.Tasks;
using Woo.DigiPulse.Models;

namespace Woo.DigiPulse.IDataAccess
{
    /// <summary>
    /// 登录校验服务抽象。
    /// 后续接入真实接口 / 数据库时，只需新增实现并在 App 的 IOC 容器里替换注册即可，
    /// ViewModel 与界面无需改动。
    /// </summary>
    public interface ILoginService
    {
        /// <summary>
        /// 校验账号密码
        /// </summary>
        /// <param name="user">登录信息</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>登录结果</returns>
        Task<LoginResult> LoginAsync(UserModel user, CancellationToken cancellationToken = default);
    }
}
