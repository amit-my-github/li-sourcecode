using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.AccessRights;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.Model.BusinessModel.AccessRights;
using StructureMap;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.AccessRights
{
    /// <summary>
    /// User access rights controller class
    /// </summary>
    public class UserAccessRightsController : BaseApiController
    {
        #region Methods

        /// <summary>
        /// Gets the access codes by user.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        public IHttpActionResult GetAccessCodesByUser(int companyId, int userId, string searchText)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (userId > 0)
                {
                    var userLevelAccessRightsProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserLevelAccessRightsProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = userLevelAccessRightsProvider.GetAccessCodesByUser(companyId, userId, searchText);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueMustBeGreaterThanZero, nameof(userId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the access codes by user.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        public IHttpActionResult GetAccessCodes(int companyId, int userId, string searchText)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (userId > 0)
                {
                    var userLevelAccessRightsProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserLevelAccessRightsProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = userLevelAccessRightsProvider.GetAccessCodes(companyId, userId, searchText);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueMustBeGreaterThanZero, nameof(userId)));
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
        public IHttpActionResult SaveAccessCodes(SaveUserLevelAccessRightRequest requestData)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var userLevelAccessRightsManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserLevelAccessRightManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = userLevelAccessRightsManagement.SaveAccessCodesForUser(requestData);
                return Ok(response);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Adds the access codes for user.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult AddAccessCodes(SaveUserLevelAccessRightRequest requestData)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var userLevelAccessRightsManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserLevelAccessRightManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = userLevelAccessRightsManagement.AddAccessCodesForUser(requestData);
                return Ok(response);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Determines whether the user has access based on user level.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="source">The source.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult HasAccessBasedOnUserLevel(int userId, string source)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (string.IsNullOrWhiteSpace(source))
                {
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(source)));
                }
                if (userId > 0)
                {
                    var userLevelAccessRightsProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserLevelAccessRightsProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = userLevelAccessRightsProvider.HasAccessBasedOnUserLevel(userId, source);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(userId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        #endregion
    }
}
