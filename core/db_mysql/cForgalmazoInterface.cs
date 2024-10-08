using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cibusAddFoodsToDatabase.core.db_mysql.models
{
    public interface cForgalmazoInterface
    {
        bool CountForgalmazo(out int sumTotal_a);
        bool CreateForgalmazo(string nev_a, string cim_a, string url_a, string adoszam_a, int uid_a);
        bool DeleteForgalmazo(string nev_a);
        bool UpdateForgalmazo(string nev_a, string cim_a, string url_a, string adoszam_a);
        List<cForgalmazo> GetForgalmazoList(string Neve_a);
        List<cForgalmazo> GetForgalmazoAllList();
        cForgalmazo GetForgalmazoSingle(string? Neve_a);
        public bool ForgalmazosingleOrDefaultRecordExists(string? Neve_a);
        void PrintForgalmazoData(string conn_info_a);
    }
}
