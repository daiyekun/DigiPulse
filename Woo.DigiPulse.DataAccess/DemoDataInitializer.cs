using Woo.DigiPulse.Models;
using Woo.Persistent.Freesql.Domain;

namespace Woo.DigiPulse.DataAccess
{
    /// <summary>
    /// 开发环境初始数据：在没有内置账号时插入 admin / 123456。
    /// </summary>
    public sealed class DemoDataInitializer
    {
        private readonly IFreeSqlDbContext _dbContext;

        public DemoDataInitializer(IFreeSqlDbContext dbContext)
        {
            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        }

        public void Initialize()
        {
            var exists = _dbContext.FreeSql.Select<UserModel>()
                .Where(u => u.UserName == DemoLoginService.DemoUserName)
                .First();

            if (exists is not null)
            {
                return;
            }

            _dbContext.FreeSql.Insert(new UserModel
            {
                UserName = DemoLoginService.DemoUserName,
                PasswordHash = PasswordHasher.Hash(DemoLoginService.DemoPassword),
                RealName = "管理员",
                EmployNum = "0001"
            }).ExecuteAffrows();
        }
    }
}
