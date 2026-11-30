using System.Configuration;

namespace Woo.Digpulse;

public sealed class PgSqlOptions
{
    public string ConnectionString { get; init; } = string.Empty;

    public bool IsDevelopment { get; init; }

    public static PgSqlOptions Load()
    {
        var connectionString = ConfigurationManager.ConnectionStrings["PgSql"]?.ConnectionString
            ?? throw new InvalidOperationException("App.config 中未配置名为 PgSql 的数据库连接字符串。");

        var isDevelopment = bool.TryParse(ConfigurationManager.AppSettings["IsDevelopment"], out var value) && value;

        return new PgSqlOptions
        {
            ConnectionString = connectionString,
            IsDevelopment = isDevelopment
        };
    }
}
