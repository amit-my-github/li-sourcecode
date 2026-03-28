using LI.Data.Repository.Settings;
using LI.Data.Repository.User;
using System.Linq;

namespace LI.BusinessLayer.Settings
{
    /// <summary>
    /// Feature access provider class
    /// </summary>
    public class FeatureAccessProvider : BusinessBase, IFeatureAccessProvider
    {
        #region Member variables

        /// <summary>
        /// The features repository
        /// </summary>
        private readonly IFeatureRepository _featuresRepository;

        /// <summary>
        /// The feature role access repository
        /// </summary>
        private readonly IFeatureRoleAccessRepository _featureRoleAccessRepository;

        /// <summary>
        /// The feature user access repository
        /// </summary>
        private readonly IFeatureUserAccessRepository _featureUserAccessRepository;

        /// <summary>
        /// The application userrole repository
        /// </summary>
        private readonly IAppUserRoleRepository _appUserRoleRepository;

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="FeatureAccessProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="featuresRepository">The features repository.</param>
        /// <param name="featureUserAccessRepository">The feature user access repository.</param>
        /// <param name="featureRoleAccessRepository">The feature role access repository.</param>
        /// <param name="appUserRoleRepository">The application user role repository.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        public FeatureAccessProvider(string subSiteCode, IFeatureRepository featuresRepository, IFeatureUserAccessRepository featureUserAccessRepository, IFeatureRoleAccessRepository featureRoleAccessRepository, IAppUserRoleRepository appUserRoleRepository, IAppUserRepository appUserRepository)
        {
            _featuresRepository = featuresRepository;
            _featureRoleAccessRepository = featureRoleAccessRepository;
            _featureUserAccessRepository = featureUserAccessRepository;
            _appUserRoleRepository = appUserRoleRepository;
            _appUserRepository = appUserRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Determines whether the specified feature is enable for specified user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="featureCode">The feature code.</param>
        /// <returns>
        /// <c>true</c> if the specified feature is enable for specified user; otherwise, <c>false</c>.
        /// </returns>
        public bool IsEnable(int userId, string featureCode)
        {
            var isEnable = false;
            if (userId > 0 && !string.IsNullOrWhiteSpace(featureCode))
            {
                var feature = _featuresRepository.GetFeatureByCode(featureCode);
                if (feature != null)
                {
                    if (!feature.ActivateForAllUsers)
                    {
                        var companyId = _appUserRepository.GetCompanyId(userId) ?? 0;
                        if (_featureUserAccessRepository.HasAccess(feature.Id, companyId, userId))
                        {
                            isEnable = true;
                        }
                        else
                        {
                            var featureRoles = _featureRoleAccessRepository.GetRolesByCompanyId(feature.Id, companyId);
                            var userRoles = _appUserRoleRepository.GetUserRolesByUserId(userId);
                            if (featureRoles != null && userRoles != null && featureRoles.Any(featureRole => userRoles.Contains(featureRole)))
                            {
                                isEnable = true;
                            }
                        }
                    }
                    else
                    {
                        isEnable = true;
                    }
                }
            }
            return isEnable;
        }

        /// <summary>
        /// Determines whether feature is enable for all users.
        /// </summary>
        /// <param name="featureCode">The feature code.</param>
        /// <returns>
        ///   <c>true</c> if feature is enable for all users; otherwise, <c>false</c>.
        /// </returns>
        public bool IsFeatureEnableForAllUsers(string featureCode)
        {
            return !string.IsNullOrWhiteSpace(featureCode) && _featuresRepository.IsFeatureEnableForAllUsers(featureCode);
        }

        #endregion

    }
}