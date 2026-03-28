using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.Awareness;
using LI.Model.BusinessModel.Awareness;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Custom filter option provider class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="ICustomFilterOptionProvider" />
    public class CustomFilterOptionProvider : BusinessBase, ICustomFilterOptionProvider
    {
        #region Member variables

        /// <summary>
        /// The custom filter authorization
        /// </summary>
        private readonly ICustomFilterAuthorization _customFilterAuthorization;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The custom filter option provider unit of work
        /// </summary>
        private readonly ICustomFilterOptionProviderUnitOfWork _customFilterOptionProviderUnitOfWork;

        #endregion

        #region Constructors & Finalizers   

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomFilterOptionProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="customFilterAuthorization">The custom filter authorization.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="customFilterOptionProviderUnitOfWork">The custom filter option provider unit of work.</param>
        public CustomFilterOptionProvider(string subSiteCode, ICustomFilterAuthorization customFilterAuthorization, ISubSiteInformation subSiteInformation, ICustomFilterOptionProviderUnitOfWork customFilterOptionProviderUnitOfWork)
        {
            _customFilterAuthorization = customFilterAuthorization;
            _subSiteInformation = subSiteInformation;
            _customFilterOptionProviderUnitOfWork = customFilterOptionProviderUnitOfWork;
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
            _customFilterAuthorization.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _customFilterAuthorization.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the custom filter option.
        /// </summary>
        /// <param name="customFilterRequest">The request data.</param>
        /// <returns>Returns custom filter option response</returns>
        public CustomFilterOptionResponse GetCustomFilterOption(CustomFilterOptionRequest customFilterRequest)
        {
            CustomFilterOptionResponse customFilterPreviewResponse = null;
            if (customFilterRequest != null && customFilterRequest.PreviewIds.Count > 0)
            {
                var customPreviewList = customFilterRequest.PreviewIds.ToList();
                if (_customFilterAuthorization.AuthorizeMultipleCustomFilters(customFilterRequest.UserId, customFilterRequest.CompanyId, customPreviewList))
                {
                    var connectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                    _customFilterOptionProviderUnitOfWork.PreSelectionProfilesRepository.ConnectionString = connectionString;
                    var customFilterInformation = _customFilterOptionProviderUnitOfWork.PreSelectionProfilesRepository.GetCustomFilterOptionInformation(customPreviewList, customFilterRequest.UserId);
                    if (customFilterInformation.HasData())
                    {
                        var homepageCustomFilters = GetCustomFiltersAddedOnHomepage(customFilterRequest.UserId, customFilterRequest.CompanyId);
                        customFilterPreviewResponse = new CustomFilterOptionResponse();
                        var companyType = _customFilterOptionProviderUnitOfWork.CompanyRepository.GetCompanyType(customFilterRequest.CompanyId);
                        _customFilterOptionProviderUnitOfWork.SharePreSelectionProfilesRepository.ConnectionString = connectionString;
                        foreach (DataRow item in customFilterInformation.Tables[0].Rows)
                        {
                            var customPreviewResult = new CustomFilterOptionResponseMetadata
                            {
                                PreviewId = item.Field<int>("ID")
                            };
                            if (item.Field<int>("UserID") == customFilterRequest.UserId)
                            {
                                customPreviewResult.ShowEditProfileName = true;
                                customPreviewResult.ShowEditProfile = true;
                                customPreviewResult.IsCustomFilterShared = item.Field<int>("TotalUserShared") > 0;
                                if (!string.Equals(companyType, CompanyType.Alumni, StringComparison.OrdinalIgnoreCase))
                                {
                                    customPreviewResult.ShowSharingLink = true;
                                    customPreviewResult.ShowChangeOwnerLink = _customFilterOptionProviderUnitOfWork.SharePreSelectionProfilesRepository.IsCustomFilterSharedWithWriteAccess(item.Field<int>("ID"));
                                }
                            }
                            else
                            {
                                if ((!string.IsNullOrWhiteSpace(item.Field<string>("ToMeSharedAsUser")) && string.Equals(item.Field<string>("ToMeSharedAsUser"), SharingAccessType.Write, StringComparison.OrdinalIgnoreCase)) || (!string.IsNullOrWhiteSpace(item.Field<string>("ToMeSharedAsDept")) && string.Equals(item.Field<string>("ToMeSharedAsDept"), SharingAccessType.Write, StringComparison.OrdinalIgnoreCase)) || (!string.IsNullOrWhiteSpace(item.Field<string>("AccessRight")) && string.Equals(item.Field<string>("AccessRight"), SharingAccessType.Write, StringComparison.OrdinalIgnoreCase)))
                                {
                                    customPreviewResult.ShowEditProfileName = true;
                                    customPreviewResult.ShowEditProfile = true;
                                }
                            }
                            customPreviewResult.IsCustomFilterOnHomepage = CheckCustomFilterOnHomePage(homepageCustomFilters, item.Field<int>("ID"));
                            customFilterPreviewResponse.CustomFilterOptionResponseMetadata.Add(customPreviewResult);
                        }
                    }
                }
            }
            return customFilterPreviewResponse;
        }

        /// <summary>
        /// Checks the custom filter on home page.
        /// </summary>
        /// <param name="homepageCustomFilters">The homepage custom filters.</param>
        /// <param name="customfilterId">The custom filter identifier.</param>
        /// <returns>
        /// Returns, true if custom filter is on personal home page; else, false.
        /// </returns>
        private static bool CheckCustomFilterOnHomePage(ICollection<int> homepageCustomFilters, int customfilterId)
        {
            return homepageCustomFilters != null && homepageCustomFilters.Count > 0 && homepageCustomFilters.AsEnumerable().Any(x => x == customfilterId);
        }

        /// <summary>
        /// Gets the custom filters added on homepage.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns custom filters added on homepage.
        /// </returns>
        private ICollection<int> GetCustomFiltersAddedOnHomepage(int userId, int companyId)
        {
            _customFilterOptionProviderUnitOfWork.PreSelectionProfilesRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var customFilters = _customFilterOptionProviderUnitOfWork.PreSelectionProfilesRepository.GetCustomFiltersForHomepage(userId, companyId, _subSiteInformation.GetSiteByCode(SubSiteCode).ID);
            return customFilters.HasData()
                ? customFilters.Tables[0].AsEnumerable().Where(x =>
                {
                    var isPinned = x.Field<bool>("IsPinned");
                    var field = x.Field<bool?>("IsDeleted");
                    return (field == null || (!field.Value)) && isPinned;
                }).Select(x => x.Field<int>("AwarenessId")).ToList()
                : new List<int>();
        }

        #endregion
    }
}
