using LI.WebApi.Controllers.Version1.Content;
using LI.WebApi.Core.Common;
using System.Web.Http;

namespace LI.WebApi.Controllers.Version2.Content
{
    /// <summary>
    /// Documents version 2 controller class.
    /// </summary>
    [RoutePrefix(ApiVersion.Version2 + "/documents")]
    public class DocumentsV2Controller : DocumentsV1Controller
    {
    }
}