using LI.Resources.Localization;
using LI.WebApi.Core.Attributes;
using LI.WebApi.Core.Common;
using LI.WebApi.Core.Controllers;
using LI.WebApi.Core.Filters;
using LI.WebApi.Implementation.Search;
using LI.WebApi.Models.Version1.Search;
using StructureMap;
using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Description;
using System.Web.Http.Results;

namespace LI.WebApi.Controllers.Version1.Search
{
    /// <summary>
    /// Search version 1 controller class
    /// </summary>
    [RoutePrefix(ApiVersion.Version1 + "/search")]
    [DefaultAuthorization]
    public class SearchV1Controller : BaseApiController
    {
        #region Member variables

        /// <summary>
        /// The search service
        /// </summary>
        private ISearchService _searchService;
        
        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the search service.
        /// </summary>
        /// <value>
        /// The search service.
        /// </value>
        public ISearchService SearchService
        {
            [ExcludeFromCodeCoverage]
            get
            {
                if (_searchService == null)
                {
                    _searchService = ObjectFactory.Container.GetInstance<ISearchService>();
                }
                _searchService.Controller = this;
                return _searchService;
            }
            set { _searchService = value; }
        }

        #endregion

        #region Actions

        /// <summary>
        /// Provides search results with navigation options.
        /// </summary>
        /// <returns>Returns search result</returns>
        [SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope", Justification = "ResponseMessageResult doesn't support Dispose")]
        [Route("")]
        [ValidateModel]
        [ResponseType(typeof(SearchResponse))]
        public IHttpActionResult Get([FromUri]SearchRequest request)
        {
            if (request == null)
            {
                ModelState.AddModelError("Q", TextResourceManager.GetResource(TextResourceKeys.TextSearchBlankSearchText, CultureCode));
                return new ResponseMessageResult(ActionContext.Request.CreateResponse(HttpStatusCode.BadRequest, ValidationErrorWrapper.SerializeModelState(TextResourceManager.GetResource(TextResourceKeys.ValidationFailMessage, CultureCode), ModelState)));
            }
            return Ok(SearchService.ExecuteSearch(request));
        }
        
        #endregion
    }
}
