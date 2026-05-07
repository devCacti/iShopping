using iShopping.Data;
using iShopping.Data.Models;

namespace iShopping
{
    public sealed class SessionState(AppDbContext db)
    {
        public User? CurrentUser { get; private set; } = db.Users.FirstOrDefault();

        public bool IsLoggedIn => CurrentUser != null;

        public void Login(User user)
        {
            CurrentUser = user;
        }

        public void Logout()
        {
            CurrentUser = null;
        }
    }
}
