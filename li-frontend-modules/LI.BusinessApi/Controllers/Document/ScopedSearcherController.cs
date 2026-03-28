using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Document;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Highlighting;
using LI.BusinessLayer.Ioc;
using LI.Model.BusinessModel.Documents;
using StructureMap;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.Document
{
    /// <summary>
    /// Scoped searcher controller class
    /// </summary>
    public class ScopedSearcherController : BaseApiController
    {
        #region Methods

        /// <summary>
        /// Executes the specified scoped search request.
        /// </summary>
        /// <param name="scopedSearcherRequest">The scoped searcher request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult Execute(ScopedSearcherRequest scopedSearcherRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (scopedSearcherRequest != null)
                {
                    var scopedSearch = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IScopedSearcher>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = scopedSearch.Execute(scopedSearcherRequest);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueMustBeGreaterThanZero, nameof(scopedSearcherRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the highlight terms.
        /// </summary>
        /// <param name="scopedSearcherRequest">The scoped searcher request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetHighlightTerms(ScopedSearcherRequest scopedSearcherRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (scopedSearcherRequest != null)
                {
                    var highlightingTermProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IHighlightingTermProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var highlightTerms = highlightingTermProvider.GetHighlightTerms(scopedSearcherRequest);
                    return Ok(highlightTerms);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(scopedSearcherRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the reference documents.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns reference documents
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetReferenceDocuments(ReferenceSearchRequest request)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (request != null)
                {
                    var scopedSearch = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IScopedSearcher>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = scopedSearch.GetReferenceDocuments(request);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueMustBeGreaterThanZero, nameof(request)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the document Search2Fc filter.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>Solr document Search2Fc filter</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetDocumentSearchFcFilter(string documentId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (!string.IsNullOrWhiteSpace(documentId))
                {
                    var scopedSearch = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IScopedSearcher>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = scopedSearch.GetDocumentSearchFcFilter(documentId);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNullOrEmpty, nameof(documentId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        #endregion
    }
}
