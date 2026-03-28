using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Company;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.Model.BusinessModel.Company;
using StructureMap;
using System.Collections.Generic;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.Company
{
    /// <summary>
    /// External dossier email domain whitelist management controller class
    /// </summary>
    public class ExternalDossierEmailDomainWhitelistManagementController : BaseApiController
    {
        #region Methods

        /// <summary>
        /// Gets the external dossier email domain whitelist.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetExternalDossierEmailDomainWhitelist(int companyId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (companyId > 0)
                {
                    var externalDossierEmailDomainWhitelistProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IExternalDossierEmailDomainWhitelistProvider>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var response = externalDossierEmailDomainWhitelistProvider.GetExternalDossierEmailDomainWhitelist(companyId);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(companyId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Saves the specified external dossier email domain whitelists.
        /// </summary>
        /// <param name="externalDossierEmailDomainWhitelists">The external dossier email domain whitelists.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult Save(ICollection<ExternalDossierEmailDomainWhitelist> externalDossierEmailDomainWhitelists)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (externalDossierEmailDomainWhitelists != null)
                {
                    var externalDossierEmailDomainWhitelistManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IExternalDossierEmailDomainWhitelistManagement>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var response = externalDossierEmailDomainWhitelistManagement.Save(externalDossierEmailDomainWhitelists);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(externalDossierEmailDomainWhitelists)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Deletes the specified external dossier email domain whitelist.
        /// </summary>
        /// <param name="externalDossierEmailDomainWhitelist">The external dossier email domain whitelist.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult Delete(ExternalDossierEmailDomainWhitelist externalDossierEmailDomainWhitelist)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (externalDossierEmailDomainWhitelist != null)
                {
                    var externalDossierEmailDomainWhitelistManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IExternalDossierEmailDomainWhitelistManagement>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var response = externalDossierEmailDomainWhitelistManagement.Delete(externalDossierEmailDomainWhitelist);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(externalDossierEmailDomainWhitelist)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        #endregion

    }
}
