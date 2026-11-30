using FreeSql;

namespace Woo.Persistent.Freesql.Infrastructure
{
    /// <summary>
    /// FreeSql 上下文配置。
    /// </summary>
    public sealed class FreeSqlOptions
    {
        /// <summary>
        /// 数据库连接字符串。
        /// </summary>
        public string ConnectionString { get; init; } = string.Empty;

        /// <summary>
        /// 数据库类型，默认为 PostgreSQL。
        /// </summary>
        public DataType DbType { get; init; } = DataType.PostgreSQL;

        /// <summary>
        /// 是否为开发环境。仅开发环境会在启动时扫描实体并创建不存在的表。
        /// </summary>
        public bool IsDevelopment { get; init; }
    }
}
