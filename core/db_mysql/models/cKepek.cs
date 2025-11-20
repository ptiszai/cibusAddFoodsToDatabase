using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cibusAddFoodsToDatabase.core.db_mysql.models
{
    public class cKepek
    {
        [Key]
        public int Id { get; set; } // Id
        public string? kepNev { get; set; }
        public string? Format { get; set; }
        [MaxLength(64 * 1024)]
        public byte[]? SmallImage { get; set; }
        public string? Image_large { get; set; }
        public string? Image_small { get; set; }
        [ForeignKey("ctermekid")]
        public int ctermekid { get; set; }
        public cTermek? cTermek { get; set; } = null!;
    }
}
