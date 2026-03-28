using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Search.Navigation;
using LI.Data.Repository.Awareness;
using LI.Model.BusinessModel.Search;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Search.CustomFilter
{
    /// <summary>
    /// Custom filter provider class
    /// </summary>
    public class CustomFilterProvider : BusinessBase, ICustomFilterProvider
    {
        #region Member variables

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The preselection profiles repository
        /// </summary>
        private readonly IPreSelectionProfilesRepository _preSelectionProfilesRepository;

        /// <summary>
        /// The preselection profile group repository
        /// </summary>
        private readonly IPreSelectionProfileGroupRepository _preSelectionProfileGroupRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomFilterProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="preSelectionProfilesRepository">The pre selection profiles repository.</param>
        /// <param name="preSelectionProfileGroupRepository">The pre selection profile group repository.</param>
        public CustomFilterProvider(string subSiteCode, ISubSiteInformation subSiteInformation, IPreSelectionProfilesRepository preSelectionProfilesRepository, IPreSelectionProfileGroupRepository preSelectionProfileGroupRepository)
        {
            _subSiteInformation = subSiteInformation;
            _preSelectionProfilesRepository = preSelectionProfilesRepository;
            _preSelectionProfileGroupRepository = preSelectionProfileGroupRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the filters.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns list of custom filters for navigation
        /// </returns>
        public ICollection<CustomFilterSearchNavigation> GetFilters(int companyId, int userId)
        {
            var customFiltersFromDatabase = GetCustomFilters(companyId, userId);
            ICollection<CustomFilterSearchNavigation> customFilters = null;
            if (customFiltersFromDatabase.HasData())
            {
                customFilters = GetCustomFilterSearchNavigations(customFiltersFromDatabase);
                foreach (var filter in customFiltersFromDatabase.Tables[0].AsEnumerable().Where(item => item["GroupID"] == DBNull.Value))
                {
                    if (customFilters == null)
                    {
                        customFilters = new List<CustomFilterSearchNavigation>();
                    }
                    customFilters.Add(GetCustomFilter(filter));
                }
            }
            return customFilters.HasItem() && customFilters != null ? customFilters.OrderBy(item => item.SortingPriority).ThenBy(item => item.Name).Select(item => item).ToList() : new List<CustomFilterSearchNavigation>();
        }

        /// <summary>
        /// Gets the custom filter search navigations.
        /// </summary>
        /// <param name="customFiltersFromDatabase">The custom filters from database.</param>
        /// <returns>
        /// Returns custom filters search navigations
        /// </returns>
        private ICollection<CustomFilterSearchNavigation> GetCustomFilterSearchNavigations(DataSet customFiltersFromDatabase)
        {
            var customFilters = new List<CustomFilterSearchNavigation>();
            var groupIds = customFiltersFromDatabase.HasData() ? customFiltersFromDatabase.Tables[0].AsEnumerable().Where(row => row["GroupID"] != DBNull.Value).Select(row => Convert.ToInt32(row["GroupID"], CultureInfo.InvariantCulture)).Distinct().ToList() : null;
            if (groupIds.HasItem())
            {
                var customFilterGroups = _preSelectionProfileGroupRepository.GetCustomFilterGroups(groupIds);
                foreach(var data in customFilterGroups)
                {
                    var customFilter = new CustomFilterSearchNavigation
                    {
                        Id = data.ID,
                        Name = data.Name,
                        IsGroup = true,
                        SortingPriority = data.SortingPrio
                    };
                    customFilter.Filters.AddRange(GetGroupCustomFilters(customFiltersFromDatabase, data.ID));
                    customFilters.Add(customFilter);
                }
            }
            return customFilters;
        }

        /// <summary>
        /// Gets the custom filters.
        /// </summary>
        /// <returns>
        /// Returns custom filters data
        /// </returns>
        private DataSet GetCustomFilters(int companyId, int userId)
        {
            _preSelectionProfilesRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            return _preSelectionProfilesRepository.GetCustomFiltersForNavigation(userId, companyId, _subSiteInformation.GetSiteByCode(SubSiteCode).ID);
        }

        /// <summary>
        /// Gets the custom filter.
        /// </summary>
        /// <param name="customFilterRow">The custom filter row.</param>
        /// <returns>
        /// Returns custom filter
        /// </returns>
        private static CustomFilterSearchNavigation GetCustomFilter(DataRow customFilterRow)
        {
            var customFilter = new CustomFilterSearchNavigation
            {
                Id = customFilterRow.Field<int>("ID"),
                Name = customFilterRow.Field<string>("Name"),
                SortingPriority = customFilterRow.Field<int>("SortingPrio"),
                Field = CustomNavigations.CustomFilters
            };
            return customFilter;
        }

        /// <summary>
        /// Gets the group custom filters.
        /// </summary>
        /// <param name="customFiltersFromDatabase">The custom filters from database.</param>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <returns>
        /// Returns group customfilters
        /// </returns>
        private static List<CustomFilterSearchNavigation> GetGroupCustomFilters(DataSet customFiltersFromDatabase, int customFilterId)
        {
            var groupCustomFilters = new List<CustomFilterSearchNavigation>();
            foreach (var groupCustomFilter in customFiltersFromDatabase.Tables[0].AsEnumerable().Where(item => item["GroupID"] != DBNull.Value && item.Field<int>("GroupID") == customFilterId))
            {
                groupCustomFilters.Add(GetCustomFilter(groupCustomFilter));
            }
            return groupCustomFilters;
        }

        #endregion

    }
}