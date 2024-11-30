using cibusAddFoodsToDatabase.core.db_mysql.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cibusAddFoodsToDatabase.core.db_mysql
{
    public interface cOsszetevokInterface
    {
        void PrintOsszetevokData(string conn_info_a);
        cOsszetevok? GetOsszetevokSingle(string? Neve_a);
        List<cOsszetevok> GetOsszetevokAllList();
    }
}
