using cibusAddFoodsToDatabase.core.db_mysql.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cibusAddFoodsToDatabase.core.db_mysql
{
    public interface cSystemInterface
    {
        //List<cEgyseg> GetSystemList(string Neve_a);
        List<cSystem> GetSystemAllList();
      //  List<cSystem> GetSystemAllList();
       // List<cEgyseg> GetEgysegOrderList();
        //cEgyseg GetEgysegSingle(string? Neve_a);
        void PrintSystemData(string conn_info_a);
    }
}
