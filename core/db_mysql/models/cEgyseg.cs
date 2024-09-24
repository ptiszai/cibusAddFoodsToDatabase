using Mysqlx.Crud;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cibusAddFoodsToDatabase.core.db_mysql.models
{
    public class cEgyseg //book
    {
        [Key]
        public int Idegyseg { get; set; }
        public string? Neve { get; set; }
        public string? Leiras { get; set; }
        [ForeignKey("cusers_uid")]
     //   public int cusers_uid { get; set; }  // FK, Required Relationship
        public cUser? cuser { get; set; }
      //  public ICollection<cUser>? cUseres { get; set; }
        public cEgyseg() { }
    }
}
