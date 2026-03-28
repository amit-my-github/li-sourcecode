using LI.WebApi.Controllers.Version2.Digibieb;
using System.Web.Http;

namespace LI.WebApi.Controllers.LatestVersion.Digibieb
{
    /// <summary>
    /// Library controller class
    /// </summary>
    /// <seealso cref="LibraryV2Controller" />
    [RoutePrefix("library")]
    public class LibraryController : LibraryV2Controller
    {
        //Use last version controller
    }
}
