using System.Runtime.CompilerServices;

namespace Project.Data
{
    public class UserService
    {
        public List<Soldier> GetAllSoldiers()
        {
            string sql = "SELECT * FROM Soldiers;";

            return DbHelper.RunSelect<Soldier>(sql);
        }

        public List<Soldier> GetSoldierById(int Id)
        {
            string sql = "SELECT * FROM Soldiers WHERE Id = {};";

            return DbHelper.RunSelect<Soldier>(sql, Id);
        }

        public List<Search> Search(string search)
        {
            string sql = "SELECT * FROM Soldiers WHERE Name LIKE {};";

            return DbHelper.RunSelect<Search>(sql, $"%{search}%");
        }
    }
}
