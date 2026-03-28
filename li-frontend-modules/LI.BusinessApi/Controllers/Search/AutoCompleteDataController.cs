using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Document;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.BusinessLayer.Search;
using StructureMap;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.Search
{
    /// <summary>
    /// Auto complete data controller
    /// </summary>
    /// <seealso cref="BaseApiController" />
    public class AutoCompleteDataController : BaseApiController
    {
        #region Methods

        /// <summary>
        /// Gets the law areas.
        /// </summary>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetLawAreas()
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var lawAreaProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILawAreaProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = lawAreaProvider.GetLawAreas();
                return response != null ? (IHttpActionResult)Ok(response) : NotFound();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the authors.
        /// </summary>
        /// <param name="searchAuthor">The search author.</param>
        /// <returns>
        /// Returns the authors.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetAuthors(string searchAuthor)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (!string.IsNullOrWhiteSpace(searchAuthor))
                {
                    var autoCompleteProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAutoCompleteProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = autoCompleteProvider.GetAuthorSuggestions(searchAuthor);
                    return response != null ? (IHttpActionResult)Ok(response) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(searchAuthor)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the laws.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <returns>Return laws result</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetLaws(string searchText)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    var autoCompleteProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAutoCompleteProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = autoCompleteProvider.GetLawSuggestions(searchText);
                    return response != null ? (IHttpActionResult)Ok(response) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(searchText)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the document types.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="query">The query.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetDocumentTypes(int companyId, string query)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var documentTypeProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDocumentTypeProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = documentTypeProvider.GetDocumentTypes(companyId, query);
                return response != null ? (IHttpActionResult)Ok(response) : NotFound();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the document subtypes.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="query">The query.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetDocumentSubtypes(int companyId, string query)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var documentTypeProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDocumentTypeProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = documentTypeProvider.GetDocumentSubtypes(companyId, query);
                return response != null ? (IHttpActionResult)Ok(response) : NotFound();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        #endregion
    }
}