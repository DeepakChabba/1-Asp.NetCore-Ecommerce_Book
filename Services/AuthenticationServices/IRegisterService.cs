using Ecom_Book.Models.Authentication;
using System.Security.Cryptography;

namespace Ecom_Book.Services.AuthenticationService
{
    public interface IRegisterService
    {
        string GenerateSalt(int size = 32);
        
        string HashPassword(string password, string salt);
        bool VerifyPassword(string password, string HashPassword, string SaltKey);
        void AddUser(User user);
        void SaveUser();
        User? findUser(string emailId);
        IEnumerable<User> GetAllUser();

    }
}
