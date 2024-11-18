using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace cibusAddFoodsToDatabase.core.db_mysql.models
{
    public class cForgalmazo
    {
        [Key]
        public int id { get; set; }
        public string? fornev { get; set; }
        public string? forshortname { get; set; }
        public string? forcim { get; set; }
        public string? forURL { get; set; }
        public string? foradoszam { get; set; }
        [ForeignKey("cusers_uid")]
        public int cusers_uid { get; set; }             
        public cUser? cuser { get; set; }
        public ICollection<cTermek>? cTermek { get; set; }
        public cForgalmazo() { }
    }
}
