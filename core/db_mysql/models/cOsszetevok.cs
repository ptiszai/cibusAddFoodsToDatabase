using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
        public string? Mennyiseg_egyseg1 { get; set; } // pl. kcla 120      
        public string? Mennyiseg_egyseg2 { get; set; }
        public string? Mennyiseg_egyseg3 { get; set; }
        public string? Mennyiseg_egyseg4 { get; set; }
        public string? Mennyiseg_egyseg5 { get; set; }
        public string? Mennyiseg_egyseg6 { get; set; }
        public string? Mennyiseg_egyseg7 { get; set; }
        public string? Mennyiseg_egyseg8 { get; set; }
        public string? Mennyiseg_egyseg9 { get; set; }
        public string? Mennyiseg_egyseg10 { get; set; }
        public string? Mennyiseg_egyseg11 { get; set; }
        public string? Mennyiseg_egyseg12 { get; set; }
        public string? Mennyiseg_egyseg13 { get; set; }
        public string? Mennyiseg_egyseg14 { get; set; }
        public string? Mennyiseg_egyseg15 { get; set; }
        public string? Osszetevokbazis { get; set; } // 100 mg v. 100 ml. stb.
        public string? Energia_egyseg { get; set; }                                             // 
        [ForeignKey("ctermekid")]
        public int ctermekid { get; set; }
        public cTermek? cTermek { get; set; } = null!;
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
