using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.BusinessLayer.PersonalHomepageTemplate;
using LI.Model.BusinessModel.PersonalHomepageTemplate;
using StructureMap;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.PersonalHomepageTemplate
{
    /// <summary>
    /// Homepage template controller class
    /// </summary>
    public class HomepageTemplateController : BaseApiController
    {
        #region Methods

        /// <summary>
        /// Gets the homepage template list.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetHomepageTemplateList(int companyId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (companyId <= 0)
                {
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(companyId)));
                }
                var homepageTemplateManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IHomepageTemplateManager>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                var homepageTemplateItems = homepageTemplateManager.GetHomepageTemplateListByCompanyId(companyId);
                return Ok(homepageTemplateItems);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Loads the shared homepage template.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult LoadSharedHomepageTemplate(int homepageTemplateId, int companyId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (homepageTemplateId <= 0)
                {
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(homepageTemplateId)));
                }
                var homepageTemplateManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IHomepageTemplateManager>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                var homepageTemplateItems = homepageTemplateManager.LoadSharedHomepageTemplate(homepageTemplateId, companyId);
                return Ok(homepageTemplateItems);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Deletes the homepage template.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult DeleteHomepageTemplate(DeleteHomepageTemplateRequest request)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (request != null)
                {
                    if (request.HomepageTemplateId <= 0)
                    {
                        return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(request.HomepageTemplateId)));
                    }
                    var homepageTemplateManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IHomepageTemplateManager>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var status = homepageTemplateManager.DeleteHomepageTemplate(request);
                    return Ok(status);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(request)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Saves the homepage template.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult SaveHomepageTemplate(HomepageTemplateRequest requestData)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (requestData != null)
                {
                    if (requestData.CompanyId <= 0)
                    {
                        return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(requestData.CompanyId)));
                    }
                    var homepageTemplateManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IHomepageTemplateManager>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var saveHomepageTemplateResponse = homepageTemplateManager.SaveHomepageTemplate(requestData);
                    return Ok(saveHomepageTemplateResponse);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(requestData)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Apply the homepage template changes.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult ApplyHomepageTemplateChanges(ApplyTemplateRequest request)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (request != null)
                {
                    if (request.CompanyId <= 0)
                    {
                        return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(request.CompanyId)));
                    }
                    var homepageTemplateProcessor = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IHomepageTemplateProcessor>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var status = homepageTemplateProcessor.AdminApplyHomepageTemplateChanges(request.CompanyId, request.HomepageTemplateId, request.ApplyHomepageTemplateScope);
                    return Ok(status);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(request)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the user and department automatic complete list for template.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns  HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetUserAndDepartmentAutoCompleteListForTemplate(string searchText, int userId, int companyId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (userId < 0)
                {
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(userId)));
                }
                if (companyId < 0)
                {
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(companyId)));
                }
                var homepageTemplateManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IHomepageTemplateManager>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                var userItem = homepageTemplateManager.GetUserAndDepartmentAutoCompleteListForTemplate(searchText, userId, companyId);
                return userItem != null ? (IHttpActionResult)Ok(userItem) : NotFound();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        #endregion
    }
}


