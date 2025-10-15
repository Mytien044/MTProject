using System.Collections.Generic;
using MTProject.Roles.Dto;

namespace MTProject.Web.Models.Common
{
    public interface IPermissionsEditViewModel
    {
        List<FlatPermissionDto> Permissions { get; set; }
    }
}