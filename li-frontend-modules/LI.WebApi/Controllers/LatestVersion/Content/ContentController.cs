using LI.WebApi.Controllers.Version2.Content;
using System.Web.Http;

namespace LI.WebApi.Controllers.LatestVersion.Content
{
    /// <summary>
    /// Content controller class
    /// </summary>
    [RoutePrefix("content")]
    public class ContentController : ContentV2Controller
    {
        //Use last version controller
    }
}
