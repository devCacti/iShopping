using iShopping.Controllers.Base;
using iShopping.Data;
using iShopping.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace iShopping.Controllers
{
    public sealed class UserController(AppDbContext db, SessionState session) : CrudController<User>(db, session)
    {
        protected override DbSet<User> DbSet => Db.Users;

        public async Task<User> RegisterAsync(string username, string password, string name)
        {
            ValidateCredentials(username, password);

            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name cannot be empty.", nameof(name));

            if (DbSet.Any(u => u.Username == username))
                throw new InvalidOperationException("Username already exists.");

            User user = new()
            {
                Name = name.Trim(),
                Username = username.Trim(),
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password)
            };

            await AddAsync(user);
            return user;
        }

        public async Task<User> LoginAsync(string username, string password)
        {
            ValidateCredentials(username, password);

            User? user = await Db.Users.FirstOrDefaultAsync(u => u.Username == username.Trim());

            if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                throw new InvalidOperationException("Invalid username or password.");

            return user;
        }

        private static void ValidateCredentials(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("Username cannot be empty.", nameof(username));

            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Password cannot be empty.", nameof(password));

            if (username.Length < 3)
                throw new ArgumentException("Username must be at least 3 characters.", nameof(username));

            if (password.Length < 3)
                throw new ArgumentException("Password must be at least 3 characters.", nameof(password));
        }
    }
}