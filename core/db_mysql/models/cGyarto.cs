using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cibusAddFoodsToDatabase.core.db_mysql.models
{
    public class cGyarto
    {
        [Key]
        public int id { get; set; }
        public string? gyarnev { get; set; }
        public string? gyarcim { get; set; }
        public string? gyarURL { get; set; }       
        public string? gyaradoszam { get; set; }
        public string? gyarEngedelyszam { get; set; }
        public string? gyarFELIR { get; set; }        
        [ForeignKey("cusers_uid")]
        public int cusers_uid { get; set; }
        public cUser? cuser { get; set; }        
        public ICollection<cTermek> cTermek { get; set; }
        public cGyarto() 
        { 
          //  cuser = new cUser();
          //  cuser.uid = 4;
           // idgyarto = 1;
        }
        //public int cusers_uid { get; set; }
    }
}
