using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Custom filter authorization class.
    /// </summary>
    public class CustomFilterAuthorization : BusinessBase, ICustomFilterAuthorization
    {
        #region Member variables

        /// <summary>
        /// The _alert repository
        /// </summary>
        private readonly IAlertRepository _alertRepository;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The pre selection profiles repository
        /// </summary>
        private readonly IPreSelectionProfilesRepository _preSelectionProfilesRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomFilterAuthorization"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="alertRepository">The alert repository.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="preSelectionProfilesRepository">The pre selection profiles repository.</param>
        public CustomFilterAuthorization(string subSiteCode, IAlertRepository alertRepository, ISubSiteInformation subSiteInformation, IPreSelectionProfilesRepository preSelectionProfilesRepository)
        {
            _alertRepository = alertRepository;
            _preSelectionProfilesRepository = preSelectionProfilesRepository;
            _subSiteInformation = subSiteInformation;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Authorizes the custom filter access.
        /// </summary>
        /// <param name="preSelectionProfileData">The pre selection profile data.</param>
        /// <param name="alertAuthorizationMode">The alert authorization mode.</param>
        /// <returns>
        /// Returns authorization status
        /// </returns>
        public bool AuthorizeCustomFilter(PreSelectionProfileDTO preSelectionProfileData, CustomFilterAuthorizationMode alertAuthorizationMode)
        {
            _alertRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var accessibleCustomFilters = _alertRepository.GetAccessibleCustomFilter(preSelectionProfileData, alertAuthorizationMode, _subSiteInformation.GetSiteByCode(SubSiteCode).ID);
            if (accessibleCustomFilters.HasData())
            {
                var customFilterIds = accessibleCustomFilters.Tables[0].AsEnumerable().Select(item => item.Field<int>("CustomFilterId")).Distinct().ToList();
                return customFilterIds.Count == 1;
            }
            return false;
        }


        /// <summary>
        /// Authorizes the multiple custom filters.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="customFilterIds">The custom filter ids.</param>
        /// <returns>
        /// Returns true if when all given customfilters are accessible otherwise false
        /// </returns>
        public bool AuthorizeMultipleCustomFilters(int userId, int companyId, ICollection<int> customFilterIds)
        {
            _alertRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var accessibleCustomFilters = _alertRepository.GetAccessibleCustomFilters(userId, companyId, customFilterIds, CustomFilterAuthorizationMode.Access, _subSiteInformation.GetSiteByCode(SubSiteCode).ID);
            if (accessibleCustomFilters.HasData())
            {
                return accessibleCustomFilters.Tables[0].AsEnumerable().Count() == customFilterIds.Distinct().Count();
            }
            return false;
        }

        /// <summary>
        /// Authenticate custom filter.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="profileId">The custom filter profileId.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="customFilterAuthorizationMode">The customFilterAuthorizationMode identifier.</param>
        /// <returns>Return true if valid otherwise false</returns>
        public bool Authenticate(int userId, int profileId, int companyId, CustomFilterAuthorizationMode customFilterAuthorizationMode)
        {
            _preSelectionProfilesRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var authorizationData = _preSelectionProfilesRepository.CustomFilterAuthorization(userId, companyId, new List<int>(new[] { profileId }), customFilterAuthorizationMode, _subSiteInformation.GetSiteByCode(SubSiteCode).ID);
            if (authorizationData.HasData())
            {
                var existingPreSelectionProfiles = authorizationData.Tables[0].AsEnumerable().Select(itm => Convert.ToInt64(itm["CustomFilterId"], CultureInfo.InvariantCulture)).Distinct().ToList();
                if (existingPreSelectionProfiles.Count > 0)
                {
                    return true;
                }
            }
            return false;
        }

        #endregion
    }
}