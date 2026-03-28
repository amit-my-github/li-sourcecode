using LI.ServiceProxy.Company;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.Core.Resources;
using StructureMap;
using System.Net;
using System.Web.Mvc;
using System.Web.UI;

namespace LI.Web.Controllers.Common
{
    /// <summary>
    /// Logo controller class
    /// </summary>
    public class LogoController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The content management service
        /// </summary>
        private ICompanySettingManagementServiceProxy _companySettingServiceProxy;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the company setting management service.
        /// </summary>
        /// <value>
        /// The company setting management service.
        /// </value>
        public ICompanySettingManagementServiceProxy CompanySettingManagementService
        {
            get
            {
                return _companySettingServiceProxy ?? (_companySettingServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ICompanySettingManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter {UiCultureCode = UiCultureCode}));
            }
            set { _companySettingServiceProxy = value; }
        }

        #endregion

        #region Actions

        /// <summary>
        /// Gets the company logo.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [OutputCache(Duration = 86400, VaryByParam = "companyId;modifiedOn;subSiteCode;v", Location = OutputCacheLocation.ServerAndClient)]
        public ActionResult GetCompanyLogo(int companyId)
        {
            if (SessionManager.CompanyId != companyId)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            ActionResult result = null;
            var companySettingsData = CompanySettingManagementService.GetLogoByCompanyId(companyId);
            if (companySettingsData != null && companySettingsData.LogoImage != null && companySettingsData.LogoImage.Length > 0)
            {
                var imageData = companySettingsData.LogoImage;
                result = File(imageData, !string.IsNullOrWhiteSpace(companySettingsData.LogoImageContentType) ? companySettingsData.LogoImageContentType : "image/png");
            }
            return result;
        }

        /// <summary>
        /// Determines whether is company logo exists the specified company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="modifiedOn">The modified on.</param>w
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="v">The v.</param>
        /// <returns>
        /// Returns True if is company logo exist the specified company identifier otherwise false.
        /// </returns>
        /// <Note>
        /// Please Don't delete any parameters because it use for handle method.  if you want to modify so please as per change request parameter.
        /// </Note>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "v")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "modifiedOn")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "subSiteCode")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "v")]
        [ChildActionOnly]
        [OutputCache(Duration = 86400, VaryByParam = "companyId;modifiedOn;subSiteCode;v")]
        public ActionResult IsCompanyLogoExist(int companyId, string modifiedOn, string subSiteCode, string v)
        {
            var result = "False";
            if (SessionManager.CompanyId != companyId)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            if (CompanySettingManagementService.IsCompanyLogoExist(companyId, SubSiteManager.GetSubSiteId()))
            {
                result = "True";
            }
            return Content(result);
        }

        #endregion
    }
}