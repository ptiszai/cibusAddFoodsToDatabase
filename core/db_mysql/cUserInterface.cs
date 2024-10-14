using cibusAddFoodsToDatabase.core.db_mysql.models;

namespace cibusAddFoodsToDatabase.core
{
    public interface cUserInterface
    {
        bool CreateUser(string uname_a, string ufullname_a, int ulevel_a, string ucomment_a);
        bool DeleteUser(int uid_a);
        bool UpdateUser(string uname_a, string ufullname_a, int ulevel_a, string ucomment_a);
        bool CountUser(out int sumTotal_a, out int countRow_a);
        List<cUser> GetUserList(string userName);
        List<cUser> GetcUserAllList();
        cUser UsersingleOrDefaultRecord(string? Uname_a);
    }
}
