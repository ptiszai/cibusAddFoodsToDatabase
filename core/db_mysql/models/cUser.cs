namespace cibusAddFoodsToDatabase.core.db_mysql.models
{
    public class cUser // publisher
    {
        public int uid { get; set; }
        public string? uname { get; set; }
        public string? ufullname { get; set; }
        public int ulevel { get; set; }
        public string? ucomment { get; set; }
        public ICollection<cEgyseg>? cEgysegek { get; set; }
        public cUser() { }
    }
}
