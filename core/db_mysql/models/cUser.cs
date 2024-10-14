using System.ComponentModel.DataAnnotations;

namespace cibusAddFoodsToDatabase.core.db_mysql.models
{
    public class cUser 
    {
        [Key]
        public int uid { get; set; }
        public string? uname { get; set; }
        public string? ufullname { get; set; }
        public string? upwd { get; set; }
        public int ulevel { get; set; }
        public string? ucomment { get; set; }
        public ICollection<cEgyseg>? cEgyseg { get; set; }
        public ICollection<cGyarto>? cGyarto { get; set; }
        public ICollection<cForgalmazo>? cForgalmazo { get; set; }
        public ICollection<cTermek>? cTermek { get; set; }       
        public cUser() 
        {            
        }
    }
}
