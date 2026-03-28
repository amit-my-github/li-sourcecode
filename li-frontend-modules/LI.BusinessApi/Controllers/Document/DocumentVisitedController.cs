using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Document;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.Model.BusinessModel.Documents;
using StructureMap;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.Document
{
    /// <summary>
    /// Document visited controller
    /// </summary>
    public class DocumentVisitedController : BaseApiController
    {
        #region Methods

        /// <summary>
        /// Gets the visited documents.
        /// </summary>
        /// <param name="documentVisitedRequest">The document visited request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetVisitedDocuments(DocumentVisitedRequest documentVisitedRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (documentVisitedRequest != null)
                {
                    var visitedDocument = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDocumentVisitedProvider>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var response = visitedDocument.GetVisitedDocuments(documentVisitedRequest);
                    return response != null ? (IHttpActionResult)Ok(response) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(documentVisitedRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        #endregion
    }
}