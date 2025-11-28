
using Ecom_Book.Data;
using Ecom_Book.Models.Authentication;
using Ecom_Book.Services.AuthenticationService;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace Ecom_Book.Services.AuthenticationServices
{
    public class RegisterService : IRegisterService
    {
        private readonly ApplicationDbContext _context;
        public RegisterService(ApplicationDbContext context)
        {
            _context = context;
        }


        public string GenerateSalt(int size = 32)
        {
            byte[] saltBytes = new byte[size];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(saltBytes);
            }

            return Convert.ToBase64String(saltBytes);
        }
        public string HashPassword(string password, string salt)
        {
            using (var sha256 = SHA256.Create())
            {
                var combined = password + salt;
                byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(combined));
                return Convert.ToBase64String(hashBytes);
            }
        }
        public bool VerifyPassword(string enteredPassword, string storedHash, string storedSalt)
        {
            var hashOfInput = HashPassword(enteredPassword, storedSalt);
            return hashOfInput == storedHash;
        }

        public void AddUser(User user)
        {
            _context.Users.Add(user);
            
        }

        public void SaveUser()
        {
            _context.SaveChanges();
        }

        public User? findUser(string emailId)
        {
            var userInDb=_context.Users.Include(u=>u.Role).FirstOrDefault(u => u.Email == emailId);
            return userInDb;



        }
        public IEnumerable<User> GetAllUser()
        {
            return _context.Users.ToList();

        }
    }
}
