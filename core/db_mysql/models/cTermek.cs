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
        public int Idtermek { get; set; }
        public string? Neve { get; set; }
        public string? NeveShort { get; set; }
        public string? JogszabalyiNeve { get; set; }       
        public byte[]? Image { get; set; }
        [ForeignKey("cgyarto_idgyarto")]       
        public cGyarto? cgyarto { get; set; }
        [ForeignKey("cforgalmazo_idforgalmazo")]
        public cForgalmazo? cforgalmazo { get; set; }
        [ForeignKey("cusers_uid")]
        public cUser? cusers { get; set; }
        [ForeignKey("ckategoria_idkategoria")]        
        public cKategoria? ckategoria { get; set; }
        [ForeignKey("cegysegek_idegyseg")]
        public cEgyseg? cegysegek { get; set; } // Navigation property
        [ForeignKey("cosszetevoklista_idosszetevok")]
        public cOsszetevokLista? cosszetevokLista { get; set; }  // Navigation property

        //[ForeignKey("clogisztika_idlogisztika")]
        // public cLogisztika? clogisztika { get; set; }
        public cTermek() { }
    }
    // Principal (parent)
   /* public class Blog
    {
        public int Id { get; set; }
        public BlogHeader? Header { get; set; } // Reference navigation to dependent
    }*/
}
