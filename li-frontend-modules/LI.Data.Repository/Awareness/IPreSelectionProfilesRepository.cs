using LI.Core.Common.Enums;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System.Collections.Generic;
using System.Data;

namespace LI.Data.Repository.Awareness
{
    /// <summary>
    /// PreSelection profiles repository interface
    /// </summary>
    public interface IPreSelectionProfilesRepository
    {
        #region Properties

        /// <summary>
        /// Gets or sets the connection string.
        /// </summary>
        /// <value>
        /// The connection string.
        /// </value>
        string ConnectionString { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Updates the type of the custom filter sharing.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <param name="applyNewSharingType">Type of the apply new sharing.</param>
        /// <param name="privateSharingType">Type of the private sharing.</param>
        void UpdateCustomFilterSharingType(int customFilterId, int applyNewSharingType, int privateSharingType);

        /// <summary>
        /// Updates the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        void Update(int userId);

        /// <summary>
        /// Changes the alert owner on delete.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="newOwnerId">The new owner identifier.</param>
        /// <param name="preSelectionProfileIds">The pre selection profile ids.</param>
        void ChangeAlertOwnerOnDelete(int userId, int newOwnerId, ICollection<int> preSelectionProfileIds);

        /// <summary>
        /// Updates by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void UpdateByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Customs the filter authorization.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="customFilterIds">The custom filter ids.</param>
        /// <param name="authorizationMode">The authorization mode.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns true if authorized otherwise false
        /// </returns>
        DataSet CustomFilterAuthorization(int userId, int companyId, ICollection<int> customFilterIds, CustomFilterAuthorizationMode authorizationMode, int subSiteId);

        /// <summary>
        /// Gets the custom filters.
        /// </summary>
        /// <param name="ids">The ids.</param>
        /// <returns>
        /// Returns collection of custom filters information
        /// </returns>
        ICollection<PreSelectionProfile> GetCustomFilters(ICollection<int> ids);

        /// <summary>
        /// Updates the owner.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <param name="newOwnerId">The new owner identifier.</param>
        void UpdateOwner(int customFilterId, int newOwnerId);

        /// <summary>
        /// Gets the name of the custom filter.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <returns>
        /// Returns name of the custom filter
        /// </returns>
        string GetCustomFilterName(int customFilterId);

        /// <summary>
        /// Gets the custom filters for navigation.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns custom filters 
        /// </returns>
        DataSet GetCustomFiltersForNavigation(int userId, int companyId, int subSiteId);

        /// <summary>
        /// Gets the user custom filters.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="customFilterIds">The custom filter ids.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns custom filters
        /// </returns>
        DataSet GetUserCustomFilters(int userId, ICollection<int> customFilterIds, int subSiteId);

        /// <summary>
        /// Gets the user custom filters.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// returns custom filter related to particular user
        /// </returns>
        DataSet GetUserCustomFilters(CustomFilterOverviewCriteria request);

        /// <summary>
        /// Gets the custom filter ids.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="ids">The ids.</param>
        /// <returns>
        /// Returns custom filter ids.
        /// </returns>
        ICollection<int> GetCustomFilterIds(int userId, ICollection<int> ids);

        /// <summary>
        /// Gets the custom filter by identifier.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <returns>
        /// Returns custom filter data by custom filter identifier.
        /// </returns>
        PreSelectionProfileDTO GetCustomFilterById(int customFilterId);

        /// <summary>
        /// Updates by custom filter identifier.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        void UpdateByCustomFilterId(int customFilterId);

        /// <summary>
        /// Gets the custom filter sharing information.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <returns>
        /// Returns custom filter data by custom filter id.
        /// </returns>
        PreSelectionProfileDTO GetSharingInformation(int customFilterId);

        /// <summary>
        /// Gets the custom filters to add on homepage.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns customfilter data to add on homepage
        /// </returns>
        DataSet GetCustomFiltersToAddOnHomepage(int userId, int companyId, int subSiteId);

        /// <summary>
        /// Gets the custom filters for homepage.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns custom filter data for homepage.
        /// </returns>
        DataSet GetCustomFiltersForHomepage(int userId, int companyId, int subSiteId);

        /// <summary>
        /// Gets the custom filters from ids.
        /// </summary>
        /// <param name="customFilterIds">The custom filter ids.</param>
        /// <returns>
        /// Returns customfilters list
        /// </returns>
        ICollection<PreSelectionProfileDTO> GetMultipleCustomFilters(ICollection<int> customFilterIds);

        /// <summary>
        /// Gets the custom filter owner information.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <returns>
        /// Returns custom filter owner details.
        /// </returns>
        AppUser GetCustomFilterOwnerInformation(int customFilterId);

        /// <summary>
        /// Gets the custom filter option information.
        /// </summary>
        /// <param name="customFilterIds">The custom filter ids.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns custom filter details.
        /// </returns>
        DataSet GetCustomFilterOptionInformation(ICollection<int> customFilterIds, int userId);

        /// <summary>
        /// Deletes the specified custom filter identifier.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        void DeletePermanent(long customFilterId);

        /// <summary>
        ///  Change custom filter owner information the specified filter identifier.
        /// </summary>
        /// <param name="newOwnerUserId">The custom filter identifier.</param>
        /// <param name="customFilterId">The custom filter identifier.</param>
        void ChangeOwnerInformation(int newOwnerUserId, long customFilterId);

        /// <summary>
        /// Gets the type of the custom filter.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <param name="type">The custom filter identifier.</param>
        /// <param name="userId">The custom filter identifier.</param>
        /// <returns>
        /// Returns alert type.
        /// </returns>
        int GetNewOwnerUserId(long customFilterId, int userId, string type);

        /// <summary>
        /// Change  custom filter is shared.
        /// </summary>
        /// <param name="customFilterId">The  custom filter id.</param>
        bool CheckAlertIsShared(long customFilterId);

        /// <summary>
        /// Gets the email address of the user.
        /// </summary>
        /// <param name="userId">The userid identifier.</param>
        /// <returns>
        /// Returns user email address.
        /// </returns>
        string GetUserEmailAddressByUserId(int userId);

        /// <summary>
        /// Gets the custom filter information.
        /// </summary>
        /// <param name="userId">The custom filter identifier.</param>
        /// <returns>
        /// Returns custom filter information
        /// </returns>
        ICollection<PreSelectionProfileDTO> GetCustomFilterInformationByUserId(int userId);

        /// <summary>
        /// Delete by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteCustomFilterByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Deletes the pre selection mapping.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteAlertCustomFilterProfileMappingByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Deletes the company site access.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteCompanySiteAccessByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Deletes the department pre selection profile.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteShareCustomFilterProfileDepartmentByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Deletes the share pre selection profile.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteSharePreSelectionProfilesByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Deletes the pre selection site mapping.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeletePreSelectionProfileSiteMappingByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="userIds">The company ids.</param>
        void DeleteCustomFilterByUserId(ICollection<int> userIds);

        /// <summary>
        /// Deletes the pre selection site mapping.
        /// </summary>
        /// <param name="userIds">The company ids.</param>
        void DeletePreSelectionProfileSiteMappingByUserId(ICollection<int> userIds);

        /// <summary>
        /// Deletes the share pre selection mapping.
        /// </summary>
        /// <param name="userIds">The company ids.</param>
        void DeleteShareCustomFilterProfileDepartmentByUserId(ICollection<int> userIds);

        /// <summary>
        /// Deletes the share profile.
        /// </summary>
        /// <param name="userIds">The company ids.</param>
        void DeleteSharePreSelectionProfilesByUserId(ICollection<int> userIds);

        /// <summary>
        /// Deletes the Share PreSelectionProfiles by customfilterId.
        /// </summary>
        /// <param name="userIds">The company ids.</param>
        void DeleteSharePreSelectionProfilesUserByCustomFilterId(ICollection<int> userIds);

        /// <summary>
        /// Deletes the specified custom filter identifier.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        void Delete(long customFilterId);

        /// <summary>
        /// Gets the pre selection profile list.
        /// </summary>
        /// <param name="profileIds">The profile ids.</param>
        /// <returns>
        /// Returns preselection profile data.
        /// </returns>
        ICollection<PreSelectionProfileDTO> GetPreSelectionProfileList(ICollection<int> profileIds);

        /// <summary>
        /// Gets the profile list.
        /// </summary>
        /// <param name="profileId">The profile identifier.</param>
        /// <returns></returns>
        PreSelectionProfileDTO GetPreSelectionProfileData(int profileId);

        /// <summary>
        /// Gets the custom filter details.
        /// </summary>
        /// <param name="profileId">The profile identifier.</param>
        /// <returns>
        /// Returns custom filter details
        /// </returns>
        PreSelectionProfileDTO GetCustomFilterDetail(int profileId);

        /// <summary>
        /// Updates the custom filter profile data.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <param name="profileData">The profile data.</param>
        /// <param name="textFilterData">The text filter data.</param>
        void UpdateCustomFilterProfileData(int customFilterId, string profileData, string textFilterData);

        /// <summary>
        /// Gets the custom filter count by user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Return the count of pre selection profile</returns>
        int GetCustomFilterCountByUser(int userId);

        /// <summary>
        /// Adds the custom filter.
        /// </summary>
        /// <param name="customFilterData">The custom filter data.</param>
        /// <returns>Return inserted Id</returns>
        int AddCustomFilter(PreSelectionProfile customFilterData);

        /// <summary>
        /// Updates the custom filter.
        /// </summary>
        /// <param name="customFilterData">The custom filter data.</param>
        /// <param name="isOverwrite">if set to ,true is overwrite.</param>
        void UpdateCustomFilter(PreSelectionProfile customFilterData, bool isOverwrite);

        /// <summary>
        /// Gets the pre selection profile site mappings.
        /// </summary>
        /// <param name="siteIds">The site ids.</param>
        /// <param name="profileId">The profile identifier.</param>
        /// <returns>Return preSelection profile mapping collection data</returns>
        ICollection<PreSelectionProfileSiteMapping> GetPreSelectionProfileSiteMappings(ICollection<int> siteIds, int profileId);

        /// <summary>
        /// Gets the pre selection profile site mappings.
        /// </summary>
        /// <param name="profileId">The profile identifier.</param>
        /// <returns>Return the site ids</returns>
        ICollection<int> GetPreSelectionProfileSiteMappings(int profileId);

        /// <summary>
        /// Deletes the pre selection profile site mappings.
        /// </summary>
        /// <param name="preSelectionProfileSiteMappings">The pre selection profile site mappings.</param>
        void DeletePreSelectionProfileSiteMappings(ICollection<PreSelectionProfileSiteMapping> preSelectionProfileSiteMappings);

        /// <summary>
        /// Adds the profile site mapping.
        /// </summary>
        /// <param name="preSelectionProfileSiteMapping">The pre selection profile site mapping.</param>
        void AddProfileSiteMapping(PreSelectionProfileSiteMapping preSelectionProfileSiteMapping);

        /// <summary>
        /// Gets the custom filter sharing information.
        /// </summary>
        /// <param name="profileId">The profile identifier.</param>
        /// <returns>Return the custom filter sharing info</returns>
        PreSelectionProfileDTO GetCustomFilterSharingInfo(int profileId);

        /// <summary>
        /// Gets the department.
        /// </summary>
        /// <param name="profileId">The profile identifier.</param>
        /// <param name="compId">The comp identifier.</param>
        /// <returns> Return department list</returns>
        DataSet GetDepartment(int profileId, int compId);

        /// <summary>
        /// Updates the preSelection profiles.
        /// </summary>
        /// <param name="sharingType">Type of the sharing.</param>
        /// <param name="isSendNotification">if set to <c>true</c> [is send notification].</param>
        /// <param name="companyAccessType">Type of the company access.</param>
        /// <param name="profileId">The profile identifier.</param>
        void UpdatePreSelectionProfiles(int sharingType, bool isSendNotification, string companyAccessType, int profileId);

        /// <summary>
        /// Gets the preSelection profile.
        /// </summary>
        /// <param name="profileId">The profile identifier.</param>
        /// <returns>Return the pre selection profile</returns>
        PreSelectionProfileDTO GetPreSelectionProfile(long profileId);

        /// <summary>
        /// Gets the profile site mapping.
        /// </summary>
        /// <param name="siteId">The site identifier.</param>
        /// <param name="profileId">The profile identifier.</param>
        /// <returns>Return site mapping information</returns>
        PreSelectionProfileSiteMapping GetProfileSiteMapping(int siteId, int profileId);

        /// <summary>
        /// Gets the pre selection profiles user wise.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="profileId">The profile identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns>Return the user wise pre selection data</returns>
        DataSet GetPreSelectionProfilesUserWise(int userId, int profileId, int siteId);

        /// <summary>
        /// Gets the pre selection profile.
        /// </summary>
        /// <param name="profileId">The profile identifier.</param>
        /// <returns>Return pre selection profile</returns>
        DataSet GetPreSelectionProfileDetail(long profileId);

        /// <summary>
        /// Sets the pre-selection profile as private.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        void SetPreSelectionProfileAsPrivate(int userId);

        #endregion
    }
}