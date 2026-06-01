using System;
using iShopping.Data;
using iShopping.Data.Models;
using iShopping.Forms;

namespace iShopping
{
    public sealed class SessionState
    {
        public User? CurrentUser { get; private set; }

        public bool IsLoggedIn => CurrentUser != null;

        public void Login(User user)
        {
            CurrentUser = user;
        }

        public void Logout(IServiceProvider provider)
        {
            CurrentUser = null;
            Program.NavigateTo<LoginForm>(provider);
        }

        // Event raised when application data changes (e.g., shopping lists or purchases updated)
        public event Action? DataChanged;

        public void NotifyDataChanged()
        {
            DataChanged?.Invoke();
        }
    }
}
