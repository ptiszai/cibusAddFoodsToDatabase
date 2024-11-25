using cibusAddFoodsToDatabase.core.db_mysql.models;

namespace cibusAddFoodsToDatabase.core
{
    public interface cEgysegInterface
    {
        List<cEgyseg> GetEgysegList(string Neve_a);
        List<cEgyseg> GetEgysegAllList();
        List<cEgyseg> GetEgysegOrderList();
        cEgyseg GetEgysegSingle(string? Neve_a);
        void PrintEgysegData(string conn_info_a);
    }
}
