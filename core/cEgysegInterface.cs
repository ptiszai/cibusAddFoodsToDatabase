using cibusAddFoodsToDatabase.core.db_mysql.models;

namespace cibusAddFoodsToDatabase.core
{
    public interface cEgysegInterface
    {
        List<cEgyseg> GetEgysegList(string Neve_a);
        List<cEgyseg> GetcEgysegAllList();
        cEgyseg GetEgysegSingle(string? Neve_a);
    }
}
