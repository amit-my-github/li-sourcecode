using LI.Core.Extensions;
using LI.Core.Security.Cryptography;
using LI.Data.Repository.Company;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.User;
using System;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// API user authentication class
    /// </summary>
    public class ApiUserAuthentication : BusinessBase, IApiUserAuthentication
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
        /// The company site access repository
        /// </summary>
        private readonly ICompanySiteAccessRepository _companySiteAccessRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ApiUserAuthentication" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="appUserRoleRepository">The application user role repository.</param>
        /// <param name="companySiteAccessRepository">The company site access repository.</param>
        public ApiUserAuthentication(string subSiteCode, IAppUserRepository appUserRepository, IAppUserRoleRepository appUserRoleRepository, ICompanySiteAccessRepository companySiteAccessRepository)
        {
            _appUserRepository = appUserRepository;
            _appUserRoleRepository = appUserRoleRepository;
            _companySiteAccessRepository = companySiteAccessRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Determines whether the specified client is valid.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="now">The current date.</param>
        /// <returns>
        /// Returns true if valid; otherwise false.
        /// </returns>
        public bool IsValid(ApiUserAuthenticationRequest request, DateTime now)
        {
            if (request == null)
            {
                return false;
            }
            var user = _appUserRepository.GetUserDetailWithSecretKey(request.ClientId);
            if (user == null)
            {
                return false;
            }
            return CryptoServiceProvider.VerifyPbkdf2Hash(request.ClientSecret, user.ApiSecretKey) &&  (!user.StartDate.HasValue || user.StartDate.Value.Date <= now.Date) && (!user.EndDate.HasValue || user.EndDate.Value.Date >= now.Date);
        }

        /// <summary>
        /// Gets the API user detail.
        /// </summary>
        /// <param name="clientId">The client identifier.</param>
        /// <returns>
        /// Returns API user
        /// </returns>
        public ApiUser GetApiUserDetail(string clientId)
        {
            ApiUser apiUser = null;
            var user = _appUserRepository.GetUserByEmailAddress(clientId);
            if (user != null)
            {
                apiUser = new ApiUser
                    {
                        UserId = user.UserID,
                        EmailAddress = user.Email
                    };
                apiUser.Roles.AddRange(_appUserRoleRepository.GetUserRolesByUserId(user.UserID));
                apiUser.AccessibleSubSites.AddRange(_companySiteAccessRepository.GetSubSiteAccess(user.CompID));
            }
            return apiUser;
        }

        #endregion
    }
}
