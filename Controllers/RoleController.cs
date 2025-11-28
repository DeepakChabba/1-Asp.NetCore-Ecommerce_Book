using Ecom_Book.Models;
using Ecom_Book.Services.RoleServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecom_Book.Controllers
{
    [Authorize(Roles=("ADMIN"))]
    public class RoleController : Controller
    {
        private readonly IRoleService _roleService;
        public RoleController(IRoleService roleService)
        {
            _roleService = roleService;
        }
        public IActionResult RoleIndex()
        {
            var RolesInDb=_roleService.ListAll();
            return View(RolesInDb);
        }

        public  ActionResult RoleUpsert(int? id) 
        {
            Role role = new Role();
            if (id == null) return View(role);
            var roleInDb = _roleService.FindRole(id.GetValueOrDefault());
            if (roleInDb == null) return NotFound();
            return View(roleInDb);
        }
        [HttpPost]
        public ActionResult RoleUpsert(Role role)
        {
            if (ModelState.IsValid)
            {
                if (role == null) return NotFound();
                if (role.Id == 0)
                {
                    _roleService.AddRole(role);
                }
                else 
                {
                    //update role In DB
                    var roleInDb = _roleService.FindRole(role.Id);
                    if (roleInDb == null)  return NotFound();
                    roleInDb.RoleName = role.RoleName;
                }
                _roleService.SaveRole();
                return RedirectToAction("RoleIndex");

            }
            return View(role);
        }

    }
}
