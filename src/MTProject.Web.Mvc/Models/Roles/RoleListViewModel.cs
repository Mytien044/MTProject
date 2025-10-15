using System.Collections.Generic;
using MTProject.Roles.Dto;

namespace MTProject.Web.Models.Roles
{
    public class RoleListViewModel
    {
        public IReadOnlyList<PermissionDto> Permissions { get; set; }
    }
}
