using cibusAddFoodsToDatabase.core.db_mysql.models;


namespace cibusAddFoodsToDatabase.core
{
    public interface cGyartoInterface
    {
        bool CountGyarto(out int sumTotal_a, out int countRow_a);
        bool CreateGyarto(string nev_a, string cim_a, string url_a, string adoszam_a, string engedelyszam_a, string felir_a, int uid_a);
        bool DeleteGyarto(string nev_a);
        //bool DeleteGyarto(string? Neve_a);
        bool UpdateGyarto(string nev_a, string cim_a, string url_a, string adoszam_a, string engedelyszam_a, string felir_a, int uid_a);
        List<cGyarto> GetGyartoList(string Neve_a);
        List<cGyarto> GetGyartoAllList();       
        cGyarto GetGyartoSingle(string? Neve_a);        
        void PrintGyartoData(string conn_info_a);
    }
}
