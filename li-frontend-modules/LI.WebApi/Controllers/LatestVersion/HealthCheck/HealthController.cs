using LI.WebApi.Controllers.Version2.HealthCheck;
using System.Web.Http;

namespace LI.WebApi.Controllers.LatestVersion.HealthCheck
{
    /// <summary>
    /// Health controller class
    /// </summary>
    /// <seealso cref="HealthV2Controller" />
    [RoutePrefix("health")]
    public class HealthController : HealthV2Controller
    {
    }
}