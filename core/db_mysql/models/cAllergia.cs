using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
//https://dotnettutorials.net/lesson/one-to-many-relationships-in-entity-framework-core/
namespace cibusAddFoodsToDatabase.core.db_mysql.models
{// Order = Egyseg, OrderItem = Termek
    public class cAllergia //book
    {
        [Key]
        public int id { get; set; }
        public string? allergianev { get; set; }
        public string? allergialeiras { get; set; }        
        public ICollection<cTermek>? cTermek { get; set; }
        public cAllergia() { }
    }
}
