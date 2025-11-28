using Ecom_Book.Data;
using Ecom_Book.Models;

namespace Ecom_Book.Services.RoleServices
{
    public class RoleService : IRoleService
    {
        private readonly ApplicationDbContext _context;
        public RoleService(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Role> ListAll()
        {
            return _context.Roles.ToList();
        }
        public void AddRole(Role role)
        {
            _context.Roles.Add(role);
        }

        public void SaveRole()
        {
            _context.SaveChanges();
            
        }

        public Role FindRole(int id)
        {
            return _context.Roles.Find(id);
            
        }
    }
}
