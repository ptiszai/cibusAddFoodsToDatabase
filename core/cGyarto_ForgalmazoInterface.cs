using cibusAddFoodsToDatabase.core.db_mysql.models;


namespace cibusAddFoodsToDatabase.core
{
    public interface cGyarto_ForgalmazoInterface
    {
        List<cGyarto_Forgalmazo> GetGyarto_ForgalmazoList(string Neve_a);
        List<cGyarto_Forgalmazo> GetGyarto_ForgalmazoAllList();
        List<cGyarto_Forgalmazo> GetonlyForgalmazoList(string? Neve_a);
        cGyarto_Forgalmazo GetGyarto_ForgalmazoSingle(string? Neve_a);
        cGyarto_Forgalmazo GetonlyForgalmazoSingle(string? Neve_a);
        void PrintGyarto_ForgalmazoData(string conn_info_a);
    }
}
