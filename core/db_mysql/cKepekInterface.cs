using cibusAddFoodsToDatabase.core.db_mysql.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cibusAddFoodsToDatabase.core.db_mysql
{
    internal interface cKepekInterface
    {
        public cKepek? GetKepekSingle(int? id_a);
        public List<cKepek> GetKepekAllList();
        public bool DeleteKepek(ref cTermek termek_a, cKepek kepek_a);
        public void PrintKepekData(string conn_info_a);
    }
}
