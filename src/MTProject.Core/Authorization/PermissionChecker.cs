using Abp.Authorization;
using MTProject.Authorization.Roles;
using MTProject.Authorization.Users;

namespace MTProject.Authorization
{
    public class PermissionChecker : PermissionChecker<Role, User>
    {
        public PermissionChecker(UserManager userManager)
            : base(userManager)
        {
        }
    }
}
