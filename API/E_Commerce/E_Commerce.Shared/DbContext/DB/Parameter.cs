using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Shared.DbContext.DB
{
    public class Parameter
    {
        public string? Name { get; set; }
        public DbType? dbType { get; set; }
    }
}
