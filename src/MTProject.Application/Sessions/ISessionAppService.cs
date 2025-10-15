using System.Threading.Tasks;
using Abp.Application.Services;
using MTProject.Sessions.Dto;

namespace MTProject.Sessions
{
    public interface ISessionAppService : IApplicationService
    {
        Task<GetCurrentLoginInformationsOutput> GetCurrentLoginInformations();
    }
}
