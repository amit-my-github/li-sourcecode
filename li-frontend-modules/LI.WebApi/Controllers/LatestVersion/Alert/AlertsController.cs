using System.Web.Http;
using LI.WebApi.Controllers.Version2.Alert;

namespace LI.WebApi.Controllers.LatestVersion.Alert
{
    /// <summary>
    /// Alerts controller class
    /// </summary>
    [RoutePrefix("alerts")]
    public class AlertsController : AlertsV2Controller
    {
        //Use last version controller
    }
}
