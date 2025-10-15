using System.Threading.Tasks;
using Abp.Application.Services;
using MTProject.Authorization.Accounts.Dto;

namespace MTProject.Authorization.Accounts
{
    public interface IAccountAppService : IApplicationService
    {
        Task<IsTenantAvailableOutput> IsTenantAvailable(IsTenantAvailableInput input);

        Task<RegisterOutput> Register(RegisterInput input);
    }
}
