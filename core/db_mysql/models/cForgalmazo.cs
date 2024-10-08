using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace cibusAddFoodsToDatabase.core.db_mysql.models
{
    public class cForgalmazo
    {
        [Key]
        //public int idforgalmazo { get; set; }
        public string? nev { get; set; }
        public string? cim { get; set; }
        public string? URL { get; set; }
        public string? adoszam { get; set; }
        public int cusers_uid { get; set; }
        [ForeignKey("cusers_uid")]       
        public cUser? cuser { get; set; }
      //  public ICollection<cTermek>? cTermek { get; set; }
        public cForgalmazo() { }
    }
}
