using LI.WebApi.Controllers.Version2.Content;
using System.Web.Http;

namespace LI.WebApi.Controllers.LatestVersion.Content
{
    /// <summary>
    /// Documents controller class.
    /// </summary>
    [RoutePrefix("documents")]
    public class DocumentsController : DocumentsV2Controller
    {
        //Use last version controller
    }
}