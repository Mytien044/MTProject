using System.Threading.Tasks;
using MTProject.Models.TokenAuth;
using MTProject.Web.Controllers;
using Shouldly;
using Xunit;

namespace MTProject.Web.Tests.Controllers
{
    public class HomeController_Tests: MTProjectWebTestBase
    {
        [Fact]
        public async Task Index_Test()
        {
            await AuthenticateAsync(null, new AuthenticateModel
            {
                UserNameOrEmailAddress = "admin",
                Password = "123qwe"
            });

            //Act
            var response = await GetResponseAsStringAsync(
                GetUrl<HomeController>(nameof(HomeController.Index))
            );

            //Assert
            response.ShouldNotBeNullOrEmpty();
        }
    }
}