
using System.ComponentModel.DataAnnotations;

namespace cibusAddFoodsToDatabase.core.db_mysql.models
{
    public class cKategoria
    {
        [Key]
        public int id { get; set; }
        public string? katneve { get; set; }
        public ICollection<cTermek>? cTermek { get; set; }
        public cKategoria() { }
    }
}
