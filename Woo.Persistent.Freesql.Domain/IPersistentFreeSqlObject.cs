namespace Woo.Persistent.Freesql.Domain
{
    /// <summary>
    /// 标识需要由 FreeSql 管理的数据库实体对象。
    /// 开发环境启动时扫描实现该接口的类型，并按其映射创建不存在的表。
    /// </summary>
    public interface IPersistentFreeSqlObject
    {
    }
}
