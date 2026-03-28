using LI.WebApi.Core.Attributes;
using LI.WebApi.Core.Common;
using LI.WebApi.Core.Controllers;
using LI.WebApi.Core.Filters;
using LI.WebApi.Core.Security;
using LI.WebApi.Implementation.Digibieb;
using LI.WebApi.Models.Version2.Digibieb;
using StructureMap;
using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Description;
using System.Web.Http.Results;

namespace LI.WebApi.Controllers.Version2.Digibieb
{
    /// <summary>
    /// Library v2 controller class
    /// </summary>
    /// <seealso cref="BaseApiController" />
    [RoutePrefix(ApiVersion.Version2 + "/library")]
    [DefaultAuthorization]
    public class LibraryV2Controller : BaseApiController
    {
        #region Member variables

        /// <summary>
        /// The library source service
        /// </summary>
        private ILibrarySourceService _librarySourceService;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the library source service.
        /// </summary>
        /// <value>
        /// The library source service.
        /// </value>
        public ILibrarySourceService LibrarySourceService
        {
            [ExcludeFromCodeCoverage]
            get
            {
                if (_librarySourceService == null)
                {
                    _librarySourceService = ObjectFactory.Container.GetInstance<ILibrarySourceService>();
                }
                _librarySourceService.Controller = this;
                return _librarySourceService;
            }
            set { _librarySourceService = value; }
        }

        #endregion

        #region Actions

        /// <summary>
        /// Gets the specified identifier.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns library sources.</returns>
        [SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [Route("sources")]
        [ValidateModel]
        [ResponseType(typeof(LibrarySourceResponse))]
        public IHttpActionResult Get([FromUri] LibrarySourceRequest request)
        {
            var message = LibrarySourceService.IsAuthorized();
            if (!string.IsNullOrWhiteSpace(message))
            {
                return new ResponseMessageResult(ActionContext.Request.CreateResponse(HttpStatusCode.Unauthorized, new AuthorizationError { Message = message }));
            }
            return Ok(LibrarySourceService.GetLibrarySources(request));
        }

        #endregion 
    }
}