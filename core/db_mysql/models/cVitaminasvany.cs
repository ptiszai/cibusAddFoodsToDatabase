using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace cibusAddFoodsToDatabase.core.db_mysql.models
{
    public class cVitaminasvany
    {
        [Key]
        public int Id { get; set; } // Id
        public string? vitNev { get; set; }
        public float? A_vitamin_μg { get; set; }
        public float? D_vitamin_μg { get; set; }
        [ForeignKey("ctermekid")]
        public int ctermekid { get; set; }
        public cTermek? cTermek { get; set; } = null!;
    }
}
