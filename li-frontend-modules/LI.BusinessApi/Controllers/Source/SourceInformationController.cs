using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.BusinessLayer.Search.Source;
using LI.Model.BusinessModel.Search.SourceSearch;
using StructureMap;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.Source
{
    /// <summary>
    /// Source controller class
    /// </summary>
    public class SourceInformationController : BaseApiController
    {
        #region Methods

        /// <summary>
        /// Gets the source document identifier.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetSourceDocumentId(SourceDocumentIdRequest requestData)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (requestData != null)
                {
                    var sourceDocumentIdProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ISourceDocumentIdProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var status = sourceDocumentIdProvider.GetSourceDocumentId(requestData);
                    return Ok(status);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(requestData)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the sources from solr.
        /// </summary>
        /// <param name="publisher">The publisher.</param>
        /// <returns>
        /// Returns i HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetSourcesFromSolr(string publisher)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var sourceProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<BusinessLayer.Source.ISourceListProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = sourceProvider.GetSourcesFromSolr(publisher);
                return response != null ? (IHttpActionResult)Ok(response) : NotFound();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        #endregion
    }
}