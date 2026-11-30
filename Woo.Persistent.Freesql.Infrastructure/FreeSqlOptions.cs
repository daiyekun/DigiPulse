using System;
using System.Collections.Generic;
using System.Text;

namespace Woo.Persistent.Freesql.Infrastructure
{
    public class FreeSqlOptions
    {
        public string Server { get; set; }

        public int Port { get; set; }

        public string UserId { get; set; }

        public string Password { get; set; }

        public string DbName { get; set; }

        public string DbType { get; set; }
    }
}
