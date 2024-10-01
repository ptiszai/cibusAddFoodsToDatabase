using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace cibusAddFoodsToDatabase.core.db_mysql.models
{
    public class cLogisztika
    {
        [Key]
        public int Idlogisztika { get; set; }
        [Key]
        public string? EAN { get; set; }
        [Key]
        public string? VTSZ { get; set; }
        [Key]
        public int AFA { get; set; }
        [Key]
        public int MinRendeles { get; set; }
        [Key]
        public int RendelesIdoTimestamp { get; set; }
        [Key]
        public int MinosegMegorziTimeStamp { get; set; }        
        [Key]
        public int TeljesIdotartamNap { get; set; }
        [Key]
        public int AtadasGarantaltNapTimeStamp { get; set; }
        [Key]
        public int CsomagolasElsodleges { get; set; }
        [Key]
        public int CsomagolasMasodlagos { get; set; }
        [Key]
        public int CsomagolasHarmadlagos { get; set; }
        [ForeignKey("cusers_uid")]
        public cUser? cusers { get; set; }
        public ICollection<cTermek>? cTermek { get; set; }
        public cLogisztika() { }
    }
}
