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
{
    public class cOsszetevokLista
    {//BlogHeader
        // [Required(ErrorMessage = "{0} is a mandatory field")]
        [Key]
        public int Idosszetevok { get; set; }//Id       
        public string? Nev { get; set; }        
        public string? Mennyiseg_egyseg { get; set; } // kcla 120      
        public string? Osszetevokbazis { get; set; } // 100 mg v. 100 ml. stb.      
      //  public int Idtermek { get; set; } //FK, Required Relationship,BlogId
       // [ForeignKey("ctermek_idtermek")]
        //public cTermek? cTermek { get; set; } // Navigation property Blog
        public ICollection<cTermek>? cTermek { get; set; }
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
