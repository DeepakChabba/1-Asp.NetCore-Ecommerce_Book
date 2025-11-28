using Ecom_Book.Models;

namespace Ecom_Book.Services.RoleServices

{
    public interface IRoleService
    {
        IEnumerable<Role> ListAll();

        void AddRole(Role role);
        void SaveRole();
        Role FindRole(int id);

    }
}
