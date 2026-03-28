using LI.Core.Common.Constants;
using LI.Data.Repository.Content;
using LI.Data.Repository.User;
using System;
using System.Globalization;

namespace LI.BusinessLayer.Content
{
    /// <summary>
    /// Authorization class
    /// </summary>
    public class Authorizer : BusinessBase, IAuthorizer
    {
        #region Member variables

        /// <summary>
        /// The news repository
        /// </summary>
        private readonly INewsRepository _newsRepository;

        /// <summary>
        /// The app user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The app user role repository
        /// </summary>
        private readonly IAppUserRoleRepository _appUserRoleRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="Authorizer"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="newsRepository">The news repository.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="appUserRoleRepository">The application user role repository.</param>
        public Authorizer(string subSiteCode, INewsRepository newsRepository, IAppUserRepository appUserRepository, IAppUserRoleRepository appUserRoleRepository)
        {
            _newsRepository = newsRepository;
            _appUserRepository = appUserRepository;
            _appUserRoleRepository = appUserRoleRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Determines whether is authorized to access news the specified news identifier.
        /// </summary>
        /// <param name="newsId">The news identifier.</param>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns true if having access else false.
        /// </returns>
        public bool IsAuthorizedToAccessNews(int? newsId, int loggedInUserId, int? companyId)
        {
            var lst = _appUserRoleRepository.GetUserRolesByUserId(loggedInUserId);
            if (lst.Contains(UserRole.CompanyAdministrator))
            {
                if (!companyId.HasValue)
                {
                    return false;
                }
                if (newsId.HasValue)
                {
                    int newsCompanyId = Convert.ToInt32(_newsRepository.GetNewsById(newsId.Value).CompID, CultureInfo.InvariantCulture);
                    int loggedInUserCompanyId = _appUserRepository.GetBasicInformation(loggedInUserId).CompID;
                    if (newsCompanyId != loggedInUserCompanyId)
                    {
                        return false;
                    }
                }
                return true;
            }
            return true;
        }

        #endregion
    }
}
