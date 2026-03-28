using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Company;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.Model.BusinessModel.Company;
using StructureMap;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.Company
{
    /// <summary>
    /// Sso saml management controller class
    /// </summary>
    public class SsoSamlManagementController : BaseApiController
    {
        #region Methods

        /// <summary>
        /// Gets the sso saml.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="ssoId">The sso identifier.</param>
        /// <returns>
        /// Returns sso saml details.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetSsoSaml(int companyId, long ssoId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var ssoSaml = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ISsoSamlProvider>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                var ssoSamlDetails = ssoSaml.GetSsoSamlDetails(companyId, ssoId);
                return ssoSamlDetails != null ? (IHttpActionResult)Ok(ssoSamlDetails) : NotFound();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Saves the specified request data.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns status as success when data inserted successfully in db.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult Save(SaveSsoSamlRequest requestData)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (requestData != null)
                {
                    var ssoSamlManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ISsoSamlManagement>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var status = ssoSamlManagement.Save(requestData);
                    return Ok(status);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(requestData)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the sso saml.
        /// </summary>
        /// <param name="ssoId">The sso identifier.</param>
        /// <returns>
        /// Returns sso saml details
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetSsoSamlDefault(long ssoId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var ssoSaml = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ISsoSamlProvider>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                var ssoSamlDetails = ssoSaml.GetSsoSamlBySsoId(ssoId);
                return ssoSamlDetails != null ? (IHttpActionResult)Ok(ssoSamlDetails) : NotFound();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Validates the saml value.
        /// </summary>
        /// <param name="tableName">Name of the table.</param>
        /// <param name="propertyName">Name of the property.</param>
        /// <returns>
        /// Returns true if saml value is valid otherwise return false.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult ValidateSamlValue(string tableName, string propertyName)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var ssoSaml = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ISsoSamlManagement>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                var isValid = ssoSaml.IsValidSamlParameter(tableName, propertyName);
                return Ok(isValid);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        #endregion
    }
}
