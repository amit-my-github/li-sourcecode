using AutoMapper;
using LI.BusinessLayer.AccessRights;
using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.AcademicBookshop;
using LI.Core.Extensions;
using LI.Data.Repository.AccessCode;
using LI.Data.Repository.Company;
using LI.Data.Repository.User;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.AccessRights;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;

namespace LI.BusinessLayer.AcademicBookshop
{
    /// <summary>
    /// User level access rights helper class
    /// </summary>
    public class UserLevelAccessRightsHelper : BusinessBase, IUserLevelAccessRightsHelper
    {
        #region Member variables
        
        /// <summary>
        /// The user level access right management
        /// </summary>
        private readonly IUserLevelAccessRightManagement _userLevelAccessRightManagement;

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The company site access repository
        /// </summary>
        private readonly ICompanySiteAccessRepository _companySiteAccessRepository;

        /// <summary>
        /// The access code repository
        /// </summary>
        private readonly IAccessCodeRepository _accessCodeRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="UserLevelAccessRightsHelper" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="userLevelAccessRightManagement">The user level access right management.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="companySiteAccessRepository">The company site access repository.</param>
        /// <param name="accessCodeRepository">The access code repository.</param>
        public UserLevelAccessRightsHelper(string subSiteCode, IUserLevelAccessRightManagement userLevelAccessRightManagement, IAppUserRepository appUserRepository, ICompanySiteAccessRepository companySiteAccessRepository, IAccessCodeRepository accessCodeRepository)
        {
            _userLevelAccessRightManagement = userLevelAccessRightManagement;
            _appUserRepository = appUserRepository;
            _companySiteAccessRepository = companySiteAccessRepository;
            _accessCodeRepository = accessCodeRepository;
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
            _userLevelAccessRightManagement.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _userLevelAccessRightManagement.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Adds the access of books.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="isbns">The isbn numbers.</param>
        /// <param name="requestedFrom">The requested from.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.BusinessLayer.AcademicBookshop.UserLevelAccessRightsHelper.LogAccessCodeWarning(System.Int32,System.String,System.Collections.Generic.ICollection<System.String>)")]
        public void AddAccessOfBooks(int userId, ICollection<string> isbns, string requestedFrom)
        {
            if (userId > 0 && isbns != null && isbns.Count > 0)
            {
                var companyData = _appUserRepository.GetCompanyDetails(userId);
                if (companyData != null)
                {
                    var unmatchedAccessCodes = new List<string>();
                    var userLevelAccessRightRequest = new SaveUserLevelAccessRightRequest {UserId = userId, CompanyId = companyData.CompID, CompanyName = companyData.CompanyName};
                    var bookshopProductAccessCodes = isbns.Select(x => string.Concat(DigibiebAccessCode.DigibiebAccessCodePrefix, x)).ToList();
                    var userLevelAccessCodes = GetUserLevelAccessCode(bookshopProductAccessCodes, true);
                    if (userLevelAccessCodes.Count > 0)
                    {
                        var companySubSites = GetSubSitesByCompany(companyData.CompID);
                        if (companySubSites.Count > 0)
                        {
                            userLevelAccessCodes.Each(x => x.SubSites.AddRange(companySubSites));
                            userLevelAccessRightRequest.UserAccessCodes.AddRange(userLevelAccessCodes);
                            userLevelAccessRightRequest.RequestedFrom = requestedFrom;
                            var addAccessCodesStatus = _userLevelAccessRightManagement.AddAccessCodesForUser(userLevelAccessRightRequest);
                            var newAccessCodes = userLevelAccessRightRequest.UserAccessCodes.Select(x => x.AccessCode).ToList();
                            unmatchedAccessCodes.AddRange(bookshopProductAccessCodes.Except(newAccessCodes));
                            if (!string.Equals(AccessRightResponseStatus.Success, addAccessCodesStatus, StringComparison.OrdinalIgnoreCase))
                            {
                                LogAccessCodeWarning(userId, $"{BookshopLoggingInfo.Bookshop} - Something went wrong while adding access of book(s), which purchased from Bookshop.", newAccessCodes);
                            }
                        }
                    }
                    else
                    {
                        unmatchedAccessCodes.AddRange(isbns);
                    }

                    if (unmatchedAccessCodes.Count > 0)
                    {
                        LogAccessCodeWarning(userId, "Bookshop access-code(s) not found: {0}.", unmatchedAccessCodes);
                    }
                }
            }
        }

        /// <summary>
        /// Deletes the access of books.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="isbns">The isbns.</param>
        /// <param name="requestedFrom">The requested from.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.BusinessLayer.AcademicBookshop.UserLevelAccessRightsHelper.LogAccessCodeWarning(System.Int32,System.String,System.Collections.Generic.ICollection<System.String>)")]
        public void DeleteAccessOfBooks(int userId, ICollection<string> isbns, string requestedFrom)
        {
            if (userId > 0 && isbns != null && isbns.Count > 0)
            {
                var companyData = _appUserRepository.GetCompanyDetails(userId);
                if (companyData != null)
                {
                    var userLevelAccessRightRequest = new SaveUserLevelAccessRightRequest { UserId = userId, CompanyId = companyData.CompID, CompanyName = companyData.CompanyName };
                    var bookshopProductAccessCodes = isbns.Select(x => string.Concat(DigibiebAccessCode.DigibiebAccessCodePrefix, x)).ToList();
                    var userLevelAccessCodes = GetUserLevelAccessCode(bookshopProductAccessCodes, false);
                    if (userLevelAccessCodes.Count > 0)
                    {
                        userLevelAccessRightRequest.UserAccessCodes.AddRange(userLevelAccessCodes);
                        userLevelAccessRightRequest.RequestedFrom = requestedFrom;
                        var removeAccessCodesStatus = _userLevelAccessRightManagement.DeleteUserAccessCodes(userLevelAccessRightRequest);
                        var accessCodes = userLevelAccessRightRequest.UserAccessCodes.Select(x => x.AccessCode).ToList();
                        if (!string.Equals(AccessRightResponseStatus.Success, removeAccessCodesStatus, StringComparison.OrdinalIgnoreCase))
                        {
                            LogAccessCodeWarning(userId, $"{BookshopLoggingInfo.Bookshop} - Something went wrong while removing access of book(s).", accessCodes);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Gets the user level access code.
        /// </summary>
        /// <param name="bookshopProductAccessCodes">The bookshop product access codes.</param>
        /// <param name="hasAccess">if set to <c>true</c> has access.</param>
        /// <returns>
        /// Return user level access codes
        /// </returns>
        private ICollection<UserLevelAccessCode> GetUserLevelAccessCode(ICollection<string> bookshopProductAccessCodes, bool hasAccess)
        {
            var userLevelAccessCodes = new List<UserLevelAccessCode>();
            _accessCodeRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var accessCodes = _accessCodeRepository.GetAccessCodesDetails(bookshopProductAccessCodes);
            if (accessCodes.HasData())
            {
                foreach (var accessCode in accessCodes.Tables[0].AsEnumerable())
                {
                    var userLevelAccessCode = new UserLevelAccessCode{Id = accessCode.Field<int>("AccessCodeId") ,AccessCode = accessCode.Field<string>("AccessCode"), HasAccess = hasAccess, PublicationTitle = accessCode.Field<string>("Title"), Publisher = accessCode.Field<string>("PublisherName") };
                    userLevelAccessCodes.Add(userLevelAccessCode);
                }
            }
            return userLevelAccessCodes;
        }

        /// <summary>
        /// Gets the sub sites by company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns sub sites mapped to company.
        /// </returns>
        private ICollection<UserLevelSubSiteAccess> GetSubSitesByCompany(int companyId)
        {
            var subSiteAccesses = new List<UserLevelSubSiteAccess>();
            _companySiteAccessRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var subSites = _companySiteAccessRepository.GetSubSiteAccessByCompany(companyId);
            if (subSites.HasData())
            {
                subSiteAccesses.AddRange(from DataRow subSite in subSites.Tables[0].Rows select new UserLevelSubSiteAccess() { SubSiteId = subSite.Field<int>("SiteID"), SubSiteCode = subSite.Field<string>("Code"), HasAccess = true });
            }
            return subSiteAccesses;
        }

        /// <summary>
        /// Logs the access code warning.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="message">The message.</param>
        /// <param name="accessCodes">The access codes.</param>
        private static void LogAccessCodeWarning(int userId, string message, ICollection<string> accessCodes)
        {
            var msg = new StringBuilder(string.Format(CultureInfo.InvariantCulture, "{0}: {1}. ", message,string.Join(", ", accessCodes.Select(x => string.Concat(DigibiebAccessCode.DigibiebAccessCodePrefix, x)))));
            msg.Append(string.Concat(UserLoggingInfo.UserId, userId));
            ApplicationLogManager.Logger.Warn(msg.ToString());
        }

        #endregion
    }
}
