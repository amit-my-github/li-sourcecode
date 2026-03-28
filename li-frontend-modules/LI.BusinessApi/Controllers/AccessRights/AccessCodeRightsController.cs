using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.AccessRights;
using LI.BusinessLayer.AccessRights.Data;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.AccessRights;
using StructureMap;
using System.Collections.Generic;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.AccessRights
{
    /// <summary>
    /// Access code rights controller class
    /// </summary>
    public class AccessCodeRightsController : BaseApiController
    {
        #region Methods

        /// <summary>
        /// Gets the publishers by user.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        public IHttpActionResult GetPublishersByUser(int id, int companyId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (companyId <= 0)
                {
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(companyId)));
                }
                if (id > 0)
                {
                    var accessRightsProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAccessRightsProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = accessRightsProvider.GetPublishersByUser(id, companyId);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueMustBeGreaterThanZero, nameof(id)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the publishers by company.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        public IHttpActionResult GetPublishersByCompany(int id)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (id > 0)
                {
                    var accessRightsProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAccessRightsProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = accessRightsProvider.GetPublishersByCompany(id);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueMustBeGreaterThanZero, nameof(id)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the access codes by publisher.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        public IHttpActionResult GetAccessCodesByPublisher(int? id, int companyId, int? userId, string searchText)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (companyId > 0)
                {
                    var accessRightsProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAccessRightsProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = accessRightsProvider.GetAccessCodesByPublisher(id, companyId, userId, searchText);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueMustBeGreaterThanZero, nameof(companyId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the profiles.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        public IHttpActionResult GetProfilesByPublisher(int? id)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var accessRightsProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAccessRightsProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = accessRightsProvider.GetProfilesByPublisher(id);
                return Ok(response);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Saves the access codes for company.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        public IHttpActionResult SaveAccessCodesForCompany(SaveCompanyAccessRightRequest requestData)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var accessCodeManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAccessCodeRightsManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = accessCodeManagement.SaveAccessCodesForCompany(requestData);
                return Ok(response);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Saves the access codes for user.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult SaveAccessCodesForUser(SaveUserAccessRightRequest requestData)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var accessCodeManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAccessCodeRightsManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = accessCodeManagement.SaveAccessCodesForUser(requestData);
                return Ok(response);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Saves the access right details.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        public IHttpActionResult SaveAccessRightDetails(SaveAccessRightsDetailRequest requestData)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var accessCodeManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAccessCodeRightsManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = accessCodeManagement.SaveAccessRightDetails(requestData);
                return Ok(response);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Saves the deviated access code.
        /// </summary>
        /// <param name="accessCodes">The access codes.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        public IHttpActionResult SaveDeviatedAccessCode(SaveAccessCodeDeviationRequest accessCodes)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var accessCodeManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAccessCodeRightsManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = accessCodeManagement.SaveDeviatedAccessCode(accessCodes);
                return Ok(response);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the access codes.
        /// </summary>
        /// <param name="accessCodeIds">The access code ids.</param>
        /// <returns>
        /// Returns  HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        public IHttpActionResult UserDeviationAccessCodes(ICollection<int> accessCodeIds)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var accessRightProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAccessRightsProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = accessRightProvider.UserDeviationAccessCodes(accessCodeIds);
                return Ok(response);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the access codes by publisher.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        public IHttpActionResult GetCompanyAccessRightsDataByCompany(int id)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (id > 0)
                {
                    var accessRightsProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAccessRightsProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = accessRightsProvider.GetCompanyAccessRightsDataByCompany(id);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueMustBeGreaterThanZero, nameof(id)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the publishers by company.
        /// </summary>
        /// <param name="profileIds">The identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        public IHttpActionResult AccessRightProfiles(ICollection<int> profileIds)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var accessRightProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAccessRightsProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = accessRightProvider.AccessRightProfiles(profileIds);
                return Ok(response);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Generates the wolters kluwer access rights deviation report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wolters")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GenerateWoltersKluwerAccessRightsDeviationReport(WoltersKluwerAccessRightsDeviationRequest request)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (request != null)
                {
                    if (request.CompanyId > 0)
                    {
                        var woltersKluwerAccessRightDeviation = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IWoltersKluwerAccessRightSynchronizer>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                        var syncRequest = new WoltersKluwerAccessRightSynchronizeRequest { CompanyId = request.CompanyId, Mode = ExecutionMode.Process, RequestedBy = request.RequestedBy };
                        var response = woltersKluwerAccessRightDeviation.Synchronize(syncRequest);
                        return Ok(response);
                    }
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueMustBeGreaterThanZero, nameof(request.CompanyId)));
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(request)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the contact email address.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        public IHttpActionResult GetContactEmailAddress(int companyId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (companyId > 0)
                {
                    var companyAccessRightsProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ICompanyAccessRightsProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = companyAccessRightsProvider.GetContactEmailAddress(companyId);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueMustBeGreaterThanZero, nameof(companyId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        #endregion
    }
}