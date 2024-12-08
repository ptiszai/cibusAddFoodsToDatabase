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
        public float? E_vitamin_mg { get; set; }
        public float? K_vitamin_μg { get; set; }
        public float? C_vitamin_mg { get; set; }
        public float? Tiamin_mg { get; set; }
        public float? Riboflavin_mg { get; set; }
        public float? Niacin_mg { get; set; }
        public float? B6_vitamin_mg { get; set; }
        public float? Folsav_μg { get; set; }
        public float? B12_vitamin_μg { get; set; }
        public float? Biotin_μg { get; set; }
        public float? Pantotensav_mg { get; set; }
        public float? Kalium_mg { get; set; }
        public float? Klorid_mg { get; set; }
        public float? Kalcium_mg { get; set; }
        public float? Foszfor_mg { get; set; }
        public float? Magnezium_mg { get; set; }
        public float? Vas_mg { get; set; }
        public float? Cink_mg { get; set; }
        public float? Rez_mg { get; set; }
        public float? Mangan_mg { get; set; }
        public float? Fluor_mg { get; set; }
        public float? Szelen_μg { get; set; }
        public float? Krom_μg { get; set; }
        public float? Molibden_μg { get; set; }
        public float? Jod_μg { get; set; }
        // [ForeignKey("ctermekid")]
        public int ctermekid { get; set; }
       // public cTermek? cTermek { get; set; } = null!;
    }
}
