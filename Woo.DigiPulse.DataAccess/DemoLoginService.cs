using System.Threading;
using System.Threading.Tasks;
using Woo.DigiPulse.IDataAccess;
using Woo.DigiPulse.Models;
using Woo.Persistent.Freesql.Domain;

namespace Woo.DigiPulse.DataAccess
{
    /// <summary>
    /// 基于 FreeSql 的数据库登录校验实现。
    /// 内置初始账号：admin，密码：123456（仅开发环境由 DemoDataInitializer 插入）。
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

        private readonly IFreeSqlDbContext _dbContext;

        public DemoLoginService(IFreeSqlDbContext dbContext)
        {
            _dbContext = dbContext ?? throw new System.ArgumentNullException(nameof(dbContext));
        }

        /// <inheritdoc/>
        public async Task<LoginResult> LoginAsync(UserModel user, CancellationToken cancellationToken = default)
        {
            if (user is null)
            {
                return LoginResult.Fail("登录信息为空");
            }

            if (string.IsNullOrWhiteSpace(user.UserName) || string.IsNullOrWhiteSpace(user.Password))
            {
                return LoginResult.Fail("请输入账号和密码");
            }

            var userName = user.UserName.Trim();
            var dbUser = await _dbContext.FreeSql.Select<UserModel>()
                .Where(u => u.UserName == userName)
                .FirstAsync(cancellationToken);

            if (dbUser is null || !PasswordHasher.Verify(user.Password, dbUser.PasswordHash))
            {
                return LoginResult.Fail("账号或密码错误");
            }

            user.Id = dbUser.Id;
            user.RealName = dbUser.RealName;
            user.EmployNum = dbUser.EmployNum;
            user.PhoneNumber = dbUser.PhoneNumber;

            return LoginResult.Ok(user);
        }
    }
}
