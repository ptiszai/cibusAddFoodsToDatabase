using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cibusAddFoodsToDatabase.core.db_mysql.models
{
    public class cGyarto_Forgalmazo
    {
        [Key]
        public int Idgyarto { get; set; }
        public string? Gyartonev { get; set; }
        public string? Gyartocim { get; set; }
        public string? GyartoURL { get; set; }
        public string? Forgalmazonev { get; set; }
        public string? ForgalmazoURL { get; set; }
        public string? Gyartoadoszam { get; set; }
        public string? Engedelyszam { get; set; }
        public string? FELIR { get; set; }
        [ForeignKey("cusers_uid")]
        public cUser? cuser { get; set; }
        public cGyarto_Forgalmazo() { }

    }
}
