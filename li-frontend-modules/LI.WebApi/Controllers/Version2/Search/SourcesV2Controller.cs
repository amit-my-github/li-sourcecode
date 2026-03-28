using LI.WebApi.Controllers.Version1.Search;
using LI.WebApi.Core.Common;
using System.Web.Http;

namespace LI.WebApi.Controllers.Version2.Search
{
    /// <summary>
    /// Sources version 2 controller class
    /// </summary>
    [RoutePrefix(ApiVersion.Version2 + "/sources")]
    public class SourcesV2Controller : SourcesV1Controller
    {
    }
}