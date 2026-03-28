using LI.WebApi.Controllers.Version2.User;
using System.Web.Http;

namespace LI.WebApi.Controllers.LatestVersion.User
{
    /// <summary>
    /// User controller class
    /// </summary>
    /// <seealso cref="UserV2Controller" />
    [RoutePrefix("user")]
    public class UserController : UserV2Controller
    {
        //Use latest version controller
    }
}
