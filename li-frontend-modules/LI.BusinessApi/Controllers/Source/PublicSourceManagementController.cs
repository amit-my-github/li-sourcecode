using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.Model.BusinessModel.Source;
using StructureMap;
using System.Collections.Generic;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.Source
{
    /// <summary>
    /// Public source management controller class.
    /// </summary>
    public class PublicSourceManagementController : BaseApiController
    {
        #region Methods

        /// <summary>
        /// Gets the public source details.
        /// </summary>
        /// <returns>Returns HTTP action result</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetPublicSourceDetails()
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var publicSourceManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<BusinessLayer.Source.IPublicSourceManagement>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                var response = publicSourceManagement.GetPublicSourceDetails();
                return response != null ? (IHttpActionResult)Ok(response) : NotFound();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Saves the public source mapping.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>Returns HTTP action result</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult SavePublicSourceMapping(ICollection<PublicSourceDetails> requestData)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (requestData != null)
                {
                    var publicSourceManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<BusinessLayer.Source.IPublicSourceManagement>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var response = publicSourceManagement.SavePublicSourceMapping(requestData);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(requestData)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        #endregion
    }
}
