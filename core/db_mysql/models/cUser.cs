namespace cibusAddFoodsToDatabase.core.db_mysql.models
{
    public class cUser
    {
        public int Uid { get; set; }
        public string? Uname { get; set; }
        public string? Ufullname { get; set; }
        public int Ulevel { get; set; }
        public string? Ucomment { get; set; }
        public cUser() { }
    }
}
