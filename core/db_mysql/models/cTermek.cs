using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Reflection.Metadata;

namespace cibusAddFoodsToDatabase.core.db_mysql.models
{
    public class cTermek
    {// Blog
        [Key]
        public int Id { get; set; }
        public string? Neve { get; set; }
        public string? Mennyiseg { get; set; }
        public string? NeveShort { get; set; }
        public string? JogszabalyiNev { get; set; }       
        public int cIsImage { get; set; }
        public string? Forraslink { get; set; }
        [ForeignKey("cgyartoid")]
        public int cgyartoid { get; set; }
        public cGyarto? cgyarto { get; set; }       
        [ForeignKey("cforgalmazoid")]
        public int cforgalmazoid { get; set; }
        public cForgalmazo? cforgalmazo { get; set; }        
       
        [ForeignKey("ckategoriaid")]
        public int ckategoriaid { get; set; }
        public cKategoria? ckategoria { get; set; }
       
        [ForeignKey("cegysegekid")]
        public int cegysegekid { get; set; }
        public cEgyseg? cegysegek { get; set; } // Navigation property
        
       // [ForeignKey("cosszetevoklistaid")] //child
      //  public int cosszetevoklistaid { get; set; }
        public cOsszetevok? cosszetevok { get; set; }  // Navigation property
      //  public cKepek? ckepek { get; set; }  // Navigation property
        public cVitaminasvany? cvitaminasvany { get; set; }  // Navigation property

        [ForeignKey("callergiaid")]
        public int callergiaid { get; set; }
        public cAllergia? callergiak { get; set; } // Navigation property

        [ForeignKey("cusers_uid")]
        public int cusers_uid { get; set; }       
        public cUser? cuser { get; set; }
        public cTermek() { }
    }
    // Principal (parent)
   /* public class Blog
    {
        public int Id { get; set; }
        public BlogHeader? Header { get; set; } // Reference navigation to dependent
    }*/
}
