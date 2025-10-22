using QLSach.DAL.Models;
using System.Linq;

namespace QLSach.DAL
{
    public class UserAccountDAL
    {
        public UserAccount Login(string username, string password)
        {
            using (var db = new ModelsQLSachDB())
                return db.UserAccount
                         .FirstOrDefault(u => u.Username == username && u.Password == password);
        }

        public void Add(UserAccount user)
        {
            using (var db = new ModelsQLSachDB())
            {
                db.UserAccount.Add(user);
                db.SaveChanges();
            }
        }
    }
}
