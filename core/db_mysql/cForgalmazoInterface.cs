using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cibusAddFoodsToDatabase.core.db_mysql.models
{
    public interface cForgalmazoInterface
    {
        List<cForgalmazo> GetForgalmazoList(string Neve_a);
        List<cForgalmazo> GetForgalmazoAllList();
        cForgalmazo GetForgalmazoSingle(string? Neve_a);
        void PrintForgalmazoData(string conn_info_a);
    }
}
