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
        public int Idgyarto { get; set; }
        public string? nev { get; set; }
        public string? cim { get; set; }
        public string? URL { get; set; }       
        public string? adoszam { get; set; }
        public string? Engedelyszam { get; set; }
        public string? FELIR { get; set; }
        [ForeignKey("cusers_uid")]
        public cUser? cuser { get; set; }
        public cGyarto() { }

    }
}
