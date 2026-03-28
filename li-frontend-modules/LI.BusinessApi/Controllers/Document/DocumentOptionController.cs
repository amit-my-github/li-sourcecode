using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Document;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.Model.BusinessModel.Documents;
using StructureMap;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.Document
{
    /// <summary>
    /// Document option controller
    /// </summary>
    /// <seealso cref="ApiController" />
    public class DocumentOptionController : BaseApiController
    {
        #region Methods


        /// <summary>
        /// Gets the document option.
        /// </summary>
        /// <param name="documentOptionRequest">The document option request.</param>
        /// <returns>
        /// Returns document options data
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetDocumentOption(DocumentOptionRequest documentOptionRequest)
        {
            if (documentOptionRequest != null)
            {   
                var documentOptionProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance <IDocumentOptionProvider>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                var response = documentOptionProvider.GetOption(documentOptionRequest);
                return Ok(response);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        #endregion
    }
}
