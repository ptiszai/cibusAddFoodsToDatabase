using cibusAddFoodsToDatabase.core.db_mysql.models;

namespace cibusAddFoodsToDatabase.core
{
    public interface cAllergiaInterface
    {
        List<cAllergia> GetAllergiaList(string Neve_a);
        List<cAllergia> GetAllergiaAllList();
        List<cAllergia> GetAllergiaOrderList();
        cAllergia GetAllergiaSingle(string? Neve_a);
       
    }
}
