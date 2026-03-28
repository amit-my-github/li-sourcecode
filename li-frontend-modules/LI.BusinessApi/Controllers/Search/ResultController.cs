using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Document;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.BusinessLayer.Search;
using LI.Model.BusinessModel.Search;
using StructureMap;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.Search
{
    /// <summary>
    /// Result controller class
    /// </summary>
    public class ResultController : BaseApiController
    {
        #region Methods

        /// <summary>
        /// Gets the document by URL with access check.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetDocumentByUrlWithAccessCheck(DocumentByUrlWithAccessCheckRequest requestData)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (requestData != null)
                {
                    if (string.IsNullOrWhiteSpace(requestData.DocumentUrl))
                    {
                        return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueCannotBeNull, nameof(requestData.DocumentUrl)));
                    }
                    var documentAccessCheck = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAccessChecker>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var responseData = documentAccessCheck.GetDocumentByUrlWithAccessCheck(requestData);
                    return Ok(responseData);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(requestData)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the document by URL by access check.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetDocumentIdByUrl(string url)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (!string.IsNullOrWhiteSpace(url))
                {
                    var documentInformationProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDocumentInformationProvider>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var response = documentInformationProvider.GetDocumentIdByUrl(url);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(url)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the text search auto complete suggestions.
        /// </summary>
        /// <param name="autoCompleteSuggestionRequest">The auto complete suggestion request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetTextSearchAutoCompleteSuggestions(AutoCompleteSuggestionRequest autoCompleteSuggestionRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (autoCompleteSuggestionRequest != null)
                {
                    var autoCompleteProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAutoCompleteProvider>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var response = autoCompleteProvider.GetTextSearchSuggestions(autoCompleteSuggestionRequest);
                    return response != null ? (IHttpActionResult)Ok(response) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(autoCompleteSuggestionRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        #endregion
    }
}
