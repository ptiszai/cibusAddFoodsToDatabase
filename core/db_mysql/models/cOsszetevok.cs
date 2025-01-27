using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
//https://dotnettutorials.net/lesson/one-to-one-relationships-in-entity-framework-core/
namespace cibusAddFoodsToDatabase.core.db_mysql.models
{ // One-to-one relationships
  // https://learn.microsoft.com/en-us/ef/core/modeling/relationships/one-to-one 
    public class cOsszetevok
    {//BlogHeader
        // [Required(ErrorMessage = "{0} is a mandatory field")]
        [Key]
        public int Id { get; set; } // Id
        public string? osszNev { get; set; }
        public string? Osszetevokbazis { get; set; } // 100 mg v. 100 ml. stb.
        public string? Energia_kJ { get; set; }  
        public string? Energia_kcal { get; set; }
        public string? Zsir_g { get; set; }
        public string? Telitett_zsirsav_g { get; set; }
        public string? Egyszeresen_telitetlen_zsirsav_g { get; set; }
        public string? Tobbszorosen_telitetlen_zsirsav_g { get; set; }
        public string? Szenhidrat_g { get; set; }
        public string? Cukrok_g { get; set; }
        public string? Poliolok_g { get; set; }
        public string? Kemenyíto_g { get; set; }
        public string? Rost_g { get; set; }
        public string? Feherje_g { get; set; }
        public string? So_g { get; set; }
        public string? Osszetevoktext { get; set; }
        public UInt32? Allergia { get; set; }
        public string? Mennyiseg_egyseg14 { get; set; }
        public string? Mennyiseg_egyseg15 { get; set; }

        [ForeignKey("ctermekid")]
        public int ctermekid { get; set; }
        public cTermek? cTermek { get; set; } = null!;
       // public int callergiaid { get; set; }
}
}
/*
// Dependent (child)
public class BlogHeader
{
    public int Id { get; set; }
    public int BlogId { get; set; } // Required foreign key property
    public Blog Blog { get; set; } = null!; // Required reference navigation to principal
}*/
