using System.ComponentModel.DataAnnotations;

namespace cibusAddFoodsToDatabase.core.db_mysql.models
{
    public class cSystem
    {
        [Key]
        public int id { get; set; }
        public string? prog_version { get; set; }
        public string? web_version { get; set; }
        public string? cibus_db_server { get; set; }
        public string? db_version { get; set; }
        public string? db_server_ip { get; set; }
        public string? server { get; set; }
        public string? web_host { get; set; }
        public string? programer_name { get; set; }
        public string? programer_email { get; set; }
        public cSystem(){}
    }
}
