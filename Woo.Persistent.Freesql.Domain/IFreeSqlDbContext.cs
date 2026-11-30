using FreeSql;

namespace Woo.Persistent.Freesql.Domain
{
    /// <summary>
    /// FreeSql 数据库上下文，供数据访问层通过 IOC 注入使用。
    /// </summary>
    public interface IFreeSqlDbContext
    {
        IFreeSql FreeSql { get; }
    }
}
