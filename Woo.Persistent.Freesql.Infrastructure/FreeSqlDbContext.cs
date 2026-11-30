using System.Reflection;
using FreeSql;
using Woo.Persistent.Freesql.Domain;

namespace Woo.Persistent.Freesql.Infrastructure
{
    /// <summary>
    /// FreeSql 上下文实现。非开发环境只建立连接，不执行任何建表操作。
    /// </summary>
    public sealed class FreeSqlDbContext : IFreeSqlDbContext, IDisposable
    {
        public IFreeSql FreeSql { get; }

        public FreeSqlDbContext(FreeSqlOptions options)
        {
            ArgumentNullException.ThrowIfNull(options);

            if (string.IsNullOrWhiteSpace(options.ConnectionString))
            {
                throw new InvalidOperationException("FreeSql 连接字符串不能为空。");
            }

            FreeSql = new FreeSqlBuilder()
                .UseConnectionString(options.DbType, options.ConnectionString)
                .UseAutoSyncStructure(false)
                .Build();

            if (options.IsDevelopment)
            {
                CreateMissingTables();
            }
        }

        private void CreateMissingTables()
        {
            foreach (var entityType in GetPersistentEntityTypes())
            {
                var tableName = FreeSql.CodeFirst.GetTableByEntity(entityType)?.DbName;
                if (string.IsNullOrWhiteSpace(tableName))
                {
                    continue;
                }

                if (!FreeSql.DbFirst.ExistsTable(tableName, true))
                {
                    FreeSql.CodeFirst.SyncStructure(entityType);
                }
            }
        }

        private static IEnumerable<Type> GetPersistentEntityTypes()
        {
            var markerType = typeof(IPersistentFreeSqlObject);

            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                if (assembly.IsDynamic)
                {
                    continue;
                }

                Type[] types;
                try
                {
                    types = assembly.GetTypes();
                }
                catch (ReflectionTypeLoadException ex)
                {
                    types = ex.Types.Where(t => t is not null).Cast<Type>().ToArray();
                }
                catch
                {
                    continue;
                }

                foreach (var type in types)
                {
                    if (type.IsClass && !type.IsAbstract && !type.IsGenericTypeDefinition &&
                        markerType.IsAssignableFrom(type))
                    {
                        yield return type;
                    }
                }
            }
        }

        public void Dispose()
        {
            FreeSql.Dispose();
        }
    }
}
