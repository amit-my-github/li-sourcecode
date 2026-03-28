using LI.WebApi.Controllers.Version2.Publisher;
using System.Web.Http;

namespace LI.WebApi.Controllers.LatestVersion.Publisher
{
    /// <summary>
    /// Customer subscription controller class
    /// </summary>
    [RoutePrefix("publisher")]
    public class CustomerSubscriptionController : CustomerSubscriptionV2Controller
    {
        //Use last version controller
    }
}