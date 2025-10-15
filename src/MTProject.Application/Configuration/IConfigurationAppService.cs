using System.Threading.Tasks;
using MTProject.Configuration.Dto;

namespace MTProject.Configuration
{
    public interface IConfigurationAppService
    {
        Task ChangeUiTheme(ChangeUiThemeInput input);
    }
}
