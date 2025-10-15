using System.Collections.Generic;
using MTProject.Roles.Dto;

namespace MTProject.Web.Models.Users
{
    public class UserListViewModel
    {
        public IReadOnlyList<RoleDto> Roles { get; set; }
    }
}
