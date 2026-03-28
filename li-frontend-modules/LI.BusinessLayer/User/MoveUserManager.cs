using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.User;
using System;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Move user manager class
    /// </summary>
    public class MoveUserManager : BusinessBase, IMoveUserManager
    {
        #region Member variables

        /// <summary>
        /// The move user logger
        /// </summary>
        private readonly IMoveUserLogger _moveUserLogger;

        /// <summary>
        /// The move user unit of work
        /// </summary>
        private readonly IMoveUserUnitOfWork _moveUserUnitOfWork;

        /// <summary>
        /// The dependency adjustment for dossier, alert and customfilter.
        /// </summary>
        private readonly IDependencyAdjustment _dependencyAdjustment;

        /// <summary>
        /// The authorizer
        /// </summary>
        private readonly IAuthorizer _authorizer;

        /// <summary>
        /// The access code cache
        /// </summary>
        private readonly IAccessCodeCache _accessCodeCache;

        #endregion

        #region Constructors and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="MoveUserManager" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="moveUserUnitOfWork">The move user unit of work.</param>
        /// <param name="moveUserLogger">The move user logger.</param>
        /// <param name="dependencyAdjustment">The dependency adjustment.</param>
        /// <param name="authorizer">The authorizer.</param>
        /// <param name="accessCodeCache">The access code cache.</param>
        public MoveUserManager(string subSiteCode, IMoveUserUnitOfWork moveUserUnitOfWork, IMoveUserLogger moveUserLogger, IDependencyAdjustment dependencyAdjustment, IAuthorizer authorizer, IAccessCodeCache accessCodeCache)
        {
            _moveUserUnitOfWork = moveUserUnitOfWork;
            _moveUserLogger = moveUserLogger;
            _dependencyAdjustment = dependencyAdjustment;
            _authorizer = authorizer;
            _accessCodeCache = accessCodeCache;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _moveUserLogger.SubSiteCode = subSiteCode;
            _dependencyAdjustment.SubSiteCode = subSiteCode;
            _authorizer.SubSiteCode = subSiteCode;
            _accessCodeCache.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _moveUserLogger.UiCultureCode = uiCultureCode;
            _dependencyAdjustment.UiCultureCode = uiCultureCode;
            _authorizer.UiCultureCode = uiCultureCode;
            _accessCodeCache.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Moves the users.
        /// </summary>
        /// <param name="moveUserRequest">The move user request.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        public string MoveUsers(MoveUserRequest moveUserRequest)
        {
            string status;
            if (moveUserRequest == null)
            {
                return ResponseStatus.Failure;
            }
            if (!_authorizer.AuthorizeEditUserAccess(moveUserRequest.CurrentLoggedInUserId, moveUserRequest.UserIds))
            {
                status = ResponseStatus.NoAccess;
            }
            else
            {
                var userCountDetails = _moveUserUnitOfWork.AppUserRepository.GetUserCountWithLimit(moveUserRequest.CompanyId);
                var freeUsers = _moveUserUnitOfWork.AppUserRepository.GetFreeUsersCountFromSelectedUsers(moveUserRequest.UserIds);
                if (userCountDetails != null && moveUserRequest.UserIds != null && moveUserRequest.UserIds.Any())
                {
                    var userCount = moveUserRequest.UserIds.Count - freeUsers;
                    if ((userCountDetails.MaxUsers >= (userCountDetails.UserCount + userCount)) || string.Equals(userCountDetails.CompanyType, CompanyType.Government, StringComparison.Ordinal))
                    {
                        var companyDetails = _moveUserUnitOfWork.CompanyRepository.GetCompanyContractDetail(moveUserRequest.CompanyId);
                        foreach (var userId in moveUserRequest.UserIds)
                        {
                            DeletePreviousDetailsOfUser(userId);
                            ExpireUserCache(userId);
                            //Update profile, alert and dossier Rights
                            AdjustProfileAlertDossierRights(moveUserRequest.CompanyId, userId);
                            UpdateNewDetailsOfUser(userId, companyDetails);
                        }
                        _moveUserUnitOfWork.FeatureUserAccessRepository.DeleteFeatureUserAccessByUserIds(moveUserRequest.UserIds);
                        _moveUserLogger.Log(moveUserRequest);
                        status = ResponseStatus.Success;
                    }
                    else
                    {
                        status = ResponseStatus.MaxLimitReached;
                    }
                }
                else
                {
                    status = ResponseStatus.Failure;
                }
            }
            return status;
        }

        /// <summary>
        /// Deletes the previous details of user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        public void DeletePreviousDetailsOfUser(int userId)
        {
            _moveUserUnitOfWork.UserAccessRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            _moveUserUnitOfWork.AccessRightsDetailsRepository.DeleteAccessRightDetailsByUserId(userId);
            _moveUserUnitOfWork.UserAccessRepository.DeleteUserAccessByUserId(userId);
        }

        /// <summary>
        /// Clears the cache of user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        public void ExpireUserCache(int userId)
        {
            _accessCodeCache.ExpireUserAccessCodeCache(userId);
            _accessCodeCache.ExpireUserAccessCodeSolrFilterCache(userId);
            _accessCodeCache.ExpireUserDeviationCache(userId);
        }

        /// <summary>
        /// Updates the new details of user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyDetails">The company details.</param>
        private void UpdateNewDetailsOfUser(int userId, CompanyDTO companyDetails)
        {
            var userDetails = _moveUserUnitOfWork.AppUserRepository.GetUserStartDateEndDateByUserId(userId);
            if (userDetails != null && companyDetails != null)
            {
                if (userDetails.StartDate.HasValue)
                {
                    var startDate = userDetails.StartDate.Value;
                    if (startDate < companyDetails.Contract_Start)
                    {
                        userDetails.StartDate = companyDetails.Contract_Start;
                    }
                    else if (companyDetails.Contract_End.HasValue && startDate > companyDetails.Contract_End)
                    {
                        userDetails.StartDate = companyDetails.Contract_Start;
                    }
                }
                if (userDetails.EndDate.HasValue && companyDetails.Contract_End.HasValue)
                {
                    var endDate = userDetails.EndDate.Value;
                    if (endDate > companyDetails.Contract_End)
                    {
                        userDetails.EndDate = companyDetails.Contract_End;
                    }
                    else if (endDate < companyDetails.Contract_Start)
                    {
                        userDetails.EndDate = companyDetails.Contract_End;
                    }
                }
                userDetails.CompID = companyDetails.CompID;
                _moveUserUnitOfWork.AppUserRepository.UpdateUserDetailsForCompanyChange(userDetails);
                var defaultLanguage = _moveUserUnitOfWork.CompanyLanguageAccessRepository.GetCompanyDefaultLanguage(companyDetails.CompID);
                if (!string.IsNullOrWhiteSpace(defaultLanguage))
                {
                    _moveUserUnitOfWork.UserPreferencesRepository.UpdateDefaultLanguagePreference(userId, defaultLanguage);
                }
            }
        }

        /// <summary>
        /// Adjusts the profile alert dossier rights.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        private void AdjustProfileAlertDossierRights(int companyId, int userId)
        {
            _moveUserUnitOfWork.AppUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            DataSet userDetailsForMove = _moveUserUnitOfWork.AppUserRepository.GetUserDetailsForMove(userId);
            string department = string.Empty;
            bool isVerified = true;
            if ((userDetailsForMove != null) && userDetailsForMove.Tables.Count > 0 && userDetailsForMove.Tables[0].Rows.Count > 0)
            {
                var drTemp = userDetailsForMove.Tables[0].AsEnumerable().Where(dr => dr.Field<int>("UserID").Equals(userId)).Select(dr => dr).FirstOrDefault();
                if (drTemp != null)
                {
                    if (drTemp["Department"] != DBNull.Value)
                    {
                        department = drTemp["Department"].ToString();
                    }
                    if (drTemp["VerifiedEmail"] == DBNull.Value || string.IsNullOrWhiteSpace(Convert.ToString(drTemp["VerifiedEmail"], CultureInfo.InvariantCulture)))
                    {
                        isVerified = false;
                    }
                }
            }
            var dependencyAdjustmentInfo = new DependencyAdjustmentInfo
            {
                IsNew = false,
                UserId = userId,
                CompanyId = companyId,
                DepartmentName = department,
                OldDepartmentName = department,
                IsEditWithMove = true
            };
            _dependencyAdjustment.AdjustDossierAccess(dependencyAdjustmentInfo);
            if (isVerified)
            {
                _dependencyAdjustment.AdjustAlertAccess(dependencyAdjustmentInfo);
            }
            _dependencyAdjustment.ResetCustomFilterSharing(userId, companyId);
        }             

        #endregion
    }
}
