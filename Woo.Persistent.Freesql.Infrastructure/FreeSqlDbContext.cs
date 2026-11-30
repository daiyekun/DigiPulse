using System;
using System.Collections.Generic;
using System.Text;
using Woo.Persistent.Freesql.Domain;

namespace Woo.Persistent.Freesql.Infrastructure
{
    internal class FreeSqlDbContext : IFreeSqlDbContext
    {
        private readonly IFreeSql _freeSql;
        public IFreeSql FreeSql => _freeSql;
    }
}
