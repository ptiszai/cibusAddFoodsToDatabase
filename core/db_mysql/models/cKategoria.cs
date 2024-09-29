
using System.ComponentModel.DataAnnotations;

namespace cibusAddFoodsToDatabase.core.db_mysql.models
{
    public class cKategoria
    {
        [Key]
        public int idkategoria { get; set; }
        public string? neve { get; set; }
        public ICollection<cTermek>? cTermek { get; set; }
        public cKategoria() { }
    }
}
