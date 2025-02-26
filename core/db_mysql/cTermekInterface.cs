using cibusAddFoodsToDatabase.core.db_mysql.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cibusAddFoodsToDatabase.core.db_mysql
{
    public interface cTermekInterface
    {
        bool GetTermekCount(out int sumTotal_a);     
        List<cTermek> GetTermekList(string Neve_a);
        public List<cTermek> GetTermekOrderList();
        public List<cTermek> GetTermekOrderIdList();
        public List<cTermek> GetTermekOrderKategoriaList();
        public List<cTermek> GetTermekOrderForgalmazoList();
        public List<cTermek> GetTermekOrderGyartoList();
        cTermek GetTermekSingle(string? Neve_a);
        bool TermeksingleOrDefaultRecordExists(string? Neve_a);
        bool DeleteTermek(string? Neve_a);
        bool DeleteKep(ref cTermek termek_a);
        bool DeleteOsszetevok(ref cTermek termek_a);
        void PrintTermekData(string conn_info_a);
    }
}
