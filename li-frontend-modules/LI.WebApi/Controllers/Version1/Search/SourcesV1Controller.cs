using LI.WebApi.Core.Attributes;
using LI.WebApi.Core.Common;
using LI.WebApi.Core.Controllers;
using LI.WebApi.Core.Filters;
using LI.WebApi.Implementation.Search;
using LI.WebApi.Models.Version1.Search.Source;
using System.Web.Http;
using System.Web.Http.Description;
using StructureMap;
using System.Diagnostics.CodeAnalysis;

namespace LI.WebApi.Controllers.Version1.Search
{
    /// <summary>
    /// Sources version 1 controller class
    /// </summary>
    [RoutePrefix(ApiVersion.Version1 + "/sources")]
    [DefaultAuthorization]
    public class SourcesV1Controller : BaseApiController
    {
        #region Member variables

        /// <summary>
        /// The source service
        /// </summary>
        private ISourcesService _sourceService;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the sources service.
        /// </summary>
        /// <value>
        /// The sources service.
        /// </value>
        public ISourcesService SourcesService
        {
            [ExcludeFromCodeCoverage]
            get
            {
                if (_sourceService == null)
                {
                    _sourceService = ObjectFactory.Container.GetInstance<ISourcesService>();
                }
                _sourceService.Controller = this;
                return _sourceService;
            }
            set { _sourceService = value; }
        }

        #endregion

        #region Actions

        /// <summary>
        /// Provides list of sources
        /// </summary>
        /// <returns>Returns sources</returns>
        [Route("")]
        [ValidateModel]
        [ResponseType(typeof(SourceListResponse))]
        public IHttpActionResult Get([FromUri] SourceListRequest request)
        {
            return Ok(SourcesService.GetSources(request));
        }

        /// <summary>
        /// Provides detail of a source.
        /// </summary>
        /// <param name="code">The code.</param>
        /// <returns>
        /// Returns source information
        /// </returns>
        [Route("detail")]
        [ResponseType(typeof(SourcePreviewResponse))]
        public IHttpActionResult GetSourceByCode([FromUri] string code)
        {
            var sourceItem = SourcesService.GetSource(code);
            return sourceItem == null ? NotFound() : (IHttpActionResult)Ok(sourceItem);
        }
        
        #endregion
    }
}
