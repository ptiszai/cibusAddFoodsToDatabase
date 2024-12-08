using cibusAddFoodsToDatabase.core.db_mysql.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cibusAddFoodsToDatabase.core.db_mysql
{
    public interface cVitaminokInterface
    {
        cVitaminasvany? GetVitaminokSingle(string? Neve_a);
        cVitaminasvany? GetVitaminokSingleFromTermekId(int? termekid_a);
        List<cVitaminasvany> GetVitaminokAllList();
    }
}
