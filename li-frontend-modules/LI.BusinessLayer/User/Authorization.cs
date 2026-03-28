using LI.Core.Common.Constants;
using LI.Data.Repository.Company;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.User;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Authorizer class
    /// </summary>
    public class Authorizer : BusinessBase, IAuthorizer
    {
        #region Member variables

        /// <summary>
        /// The app user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The app user role repository
        /// </summary>
        private readonly IAppUserRoleRepository _appUserRoleRepository;

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="Authorizer"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="appUserRoleRepository">The application user role repository.</param>
        /// <param name="companyRepository">The company repository.</param>
        public Authorizer(string subSiteCode, IAppUserRepository appUserRepository, IAppUserRoleRepository appUserRoleRepository , ICompanyRepository companyRepository)
        {
            _appUserRepository = appUserRepository;
            _appUserRoleRepository = appUserRoleRepository;
            _companyRepository = companyRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Authorizes the edit user access.
        /// </summary>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        /// <param name="userIds">The user ids.</param>
        /// <returns>
        /// Returns true if having access else false.
        /// </returns>
        public bool AuthorizeEditUserAccess(int loggedInUserId, ICollection<int> userIds)
        {
            var userRoles = _appUserRoleRepository.GetUserRolesByUserId(loggedInUserId);
            if (userRoles.Contains(UserRole.CompanyAdministrator))
            {
                var id = _appUserRepository.GetCompanyId(loggedInUserId);
                if (id.HasValue)
                {
                    var companyId = id.Value;
                    if (!(userIds != null && userIds.Any() && _appUserRepository.CheckUsersBelongToSelectedCompany(companyId, userIds)))
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        /// <summary>
        /// Authorizes the admin access.
        /// </summary>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns true if having access else false.
        /// </returns>
        public bool AuthorizeAdminAccess(int loggedInUserId, int companyId)
        {
            var userRoles = _appUserRoleRepository.GetUserRolesByUserId(loggedInUserId);
            if (userRoles.Contains(UserRole.CompanyAdministrator))
            {
                var id = _appUserRepository.GetCompanyId(loggedInUserId);
                if (id.HasValue)
                {
                    var loggedInUserCompanyId = id.Value;
                    if (loggedInUserCompanyId == companyId) return true;
                }
            }
            else if (userRoles.Contains(UserRole.LegalIntelligenceAdministrator))
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// Authorizes the adjust ownership.
        /// </summary>
        /// <param name="removeUserRequest">The remove user request.</param>
        /// <returns>
        /// Returns true if having access else false.
        /// </returns>
        public bool AuthorizeAdjustOwnership(RemoveUserRequest removeUserRequest)
        {
            if (removeUserRequest != null && removeUserRequest.NewOwnerUserId > 0)
            {
                var companyUsers = _appUserRepository.GetUsersForChangeOwnership(removeUserRequest.CompanyId, removeUserRequest.UserIds, string.Empty).Select(x => x.UserID).ToList();
                return companyUsers.Contains(removeUserRequest.NewOwnerUserId);
            }
            return true;
        }

        /// <summary>
        /// Authorizes the shop owner access.
        /// </summary>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns true if having access else false.
        /// </returns>
        public bool AuthorizeShopOwnerAccess(int loggedInUserId, int companyId)
        {
            var allowAllUsersAccessToLibraryShop = _companyRepository.AllowAllUsersAccessToLibraryShop(companyId);
            var userRoles = _appUserRoleRepository.GetUserRolesByUserId(loggedInUserId);
            if (userRoles.Contains(UserRole.DigibiebShopAdministrator) || userRoles.Contains(UserRole.PublisherShopAdministrator) || allowAllUsersAccessToLibraryShop)
            {
                var id = _appUserRepository.GetCompanyId(loggedInUserId);
                var loggedInUserCompanyId = id;
                if (loggedInUserCompanyId == companyId) return true;
            }
            return false;
        }
        

        #endregion
    }
}
