
using System.ComponentModel.DataAnnotations;

namespace cibusAddFoodsToDatabase.core.db_mysql.models
{
    public class cKategoria
    {
        [Key]
        public int Idkategoria { get; set; }
        public string? Neve { get; set; }
        public cKategoria() { }
    }
}
