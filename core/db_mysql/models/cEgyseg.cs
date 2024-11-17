using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
//https://dotnettutorials.net/lesson/one-to-many-relationships-in-entity-framework-core/
namespace cibusAddFoodsToDatabase.core.db_mysql.models
{// Order = Egyseg, OrderItem = Termek
    public class cEgyseg //book
    {
        [Key]
        public int id { get; set; }
        public string? egyneve { get; set; }
        public string? leiras { get; set; }
        [ForeignKey("cusers_uid")]
        public int cusers_uid { get; set; }  // FK, Required Relationship
        public cUser? cuser { get; set; }
        public ICollection<cTermek>? cTermek { get; set; }
        public cEgyseg() { }
    }
}
