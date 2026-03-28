using LI.WebApi.Controllers.Version1.Search;
using LI.WebApi.Core.Common;
using System.Web.Http;

namespace LI.WebApi.Controllers.Version2.Search
{
    /// <summary>
    /// Search version 2 controller class
    /// </summary>
    [RoutePrefix(ApiVersion.Version2 + "/search")]
    public class SearchV2Controller : SearchV1Controller
    {
        //Use version 1
    }
}