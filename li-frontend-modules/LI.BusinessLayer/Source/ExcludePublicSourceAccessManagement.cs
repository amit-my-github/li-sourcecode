using AutoMapper;
using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.Source;
using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.AccessRights;
using LI.Model.BusinessModel.Source;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace LI.BusinessLayer.Source
{
    /// <summary>
    /// class for exclude public source management
    /// </summary>
    public class ExcludePublicSourceAccessManagement : BusinessBase, IExcludePublicSourceAccessManagement
    {
        #region Member variables

        /// <summary>
        /// The excluded public source unit of work
        /// </summary>
        private readonly IExcludedPublicSourceUnitOfWork _excludedPublicSourceUnitOfWork;

        /// <summary>
        /// The access code cache
        /// </summary>
        private readonly IAccessCodeCache _accessCodeCache;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ExcludePublicSourceAccessManagement" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="excludedPublicSourceUnitOfWork">The excluded public source unit of work.</param>
        /// <param name="accessCodeCache">The access code cache.</param>
        public ExcludePublicSourceAccessManagement(string subSiteCode, IExcludedPublicSourceUnitOfWork excludedPublicSourceUnitOfWork, IAccessCodeCache accessCodeCache)
        {
            _excludedPublicSourceUnitOfWork = excludedPublicSourceUnitOfWork;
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
            _accessCodeCache.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _accessCodeCache.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the exclude public sources accesses.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="profileId">The profile identifier.</param>
        /// <returns>
        /// Returns excluded public source accesses.
        /// </returns>
        public ICollection<ExcludePublicSourceAccess> GetExcludePublicSourcesAccesses(int companyId, int subSiteId, int? profileId)
        {
            List<ExcludePublicSourceAccess> excludePublicSourcesAccesses = null;
            _excludedPublicSourceUnitOfWork.PublicationTitleRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var publicSources = _excludedPublicSourceUnitOfWork.PublicationTitleRepository.GetPublicSources(subSiteId, companyId);
            if (publicSources != null && publicSources.Tables.Count > 0 && publicSources.Tables[0].Rows.Count > 0)
            {
                excludePublicSourcesAccesses = new List<ExcludePublicSourceAccess>();
                var distinctRows = publicSources.Tables[0].AsEnumerable()
                        .Select(row => new
                        {
                            PublisherId = row.Field<int>("PublisherId"),
                            PublisherName = row.Field<string>("PublisherName")
                        })
                        .Distinct().ToList();
                var excludedPublicsources = profileId.HasValue ? _excludedPublicSourceUnitOfWork.AccessRightsProfileDetailRepository.GetPublicationTitleIdsByProfileId(profileId.Value)
                    : _excludedPublicSourceUnitOfWork.ExcludedPublicSourceRepository.GetExcludedPublicSources(companyId, subSiteId);
                excludePublicSourcesAccesses.AddRange(
                    from distinctRow in distinctRows
                    select new ExcludePublicSourceAccess
                            {
                                PublisherId = distinctRow.PublisherId,
                                PublisherName = distinctRow.PublisherName,
                                ExcludePublicSourceAccessDetails = publicSources.Tables[0].AsEnumerable()
                                .Where(dr => dr.Field<int>("PublisherId") == distinctRow.PublisherId)
                                .Select(dr => new ExcludePublicSourceAccessDetail
                                    {
                                        TitleId = dr.Field<int>("Id"),
                                        TitleName = !string.IsNullOrWhiteSpace(dr.Field<string>("Name")) && !string.IsNullOrWhiteSpace(dr.Field<string>("DisplayCode")) ? string.Equals(dr.Field<string>("Name"), dr.Field<string>("DisplayCode"), StringComparison.OrdinalIgnoreCase) ? dr.Field<string>("DisplayCode") : dr.Field<string>("DisplayCode") + " - " + dr.Field<string>("Name")
                                                                             : !string.IsNullOrWhiteSpace(dr.Field<string>("DisplayCode")) ? dr.Field<string>("DisplayCode") : !string.IsNullOrWhiteSpace(dr.Field<string>("Name")) ? dr.Field<string>("Name") : string.Empty,
                                        IsExcluded = excludedPublicsources.HasItem() && excludedPublicsources.Contains(dr.Field<int>("Id"))
                                    }).ToList()
                            });
            }
            return excludePublicSourcesAccesses;
        }

        /// <summary>
        /// Gets the sub site access by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns sub-site access list by company id.
        /// </returns>
        public ICollection<Model.BusinessModel.SubSite.SubSiteInformation> GetSubSiteAccessByCompanyId(int companyId)
        {
            var subSites = _excludedPublicSourceUnitOfWork.CompanySiteAccessRepository.GetCompanySiteAccessByCompanyId(companyId);
            return Mapper.Map<ICollection<CompanySiteAccessDTO>, ICollection<Model.BusinessModel.SubSite.SubSiteInformation>>(subSites);
        }

        /// <summary>
        /// Gets the access rights profile for public sources.
        /// </summary>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns access rights profile for public sources.
        /// </returns>
        public ICollection<AccessRightProfile> GetAccessRightsProfileForPublicSources(int subSiteId)
        {
            var accessRightProfile = _excludedPublicSourceUnitOfWork.AccessRightsProfileRepository.GetAccessRightsProfileForPublicSources(subSiteId);
            return accessRightProfile.HasItem() ? accessRightProfile.Select(item => new AccessRightProfile { Id = item.ID, Name = item.ProfileName }).ToList() : new List<AccessRightProfile>();
        }

        /// <summary>
        /// Saves the specified exclude public source access request.
        /// </summary>
        /// <param name="excludePublicSourceAccessRequest">The exclude public source access request.</param>
        /// <returns>
        /// Returns response status.
        /// </returns>
        public string Save(ExcludePublicSourceAccessRequest excludePublicSourceAccessRequest)
        {
            if (excludePublicSourceAccessRequest == null)
            {
                return ResponseStatus.NotFound;
            }
            _excludedPublicSourceUnitOfWork.ExcludedPublicSourceRepository.Delete(excludePublicSourceAccessRequest.CompanyId, excludePublicSourceAccessRequest.SubSiteId);
            if (excludePublicSourceAccessRequest.PublicationTitleIds.HasItem())
            {
                _excludedPublicSourceUnitOfWork.ExcludedPublicSourceRepository.Add(excludePublicSourceAccessRequest.PublicationTitleIds, excludePublicSourceAccessRequest.CompanyId, excludePublicSourceAccessRequest.SubSiteId);
            }
            _accessCodeCache.ExpireCompanyFreeAccessCodeCache(excludePublicSourceAccessRequest.CompanyId);
            _accessCodeCache.ExpireAccessCodePublicSourceMappingCache(excludePublicSourceAccessRequest.CompanyId);
            _accessCodeCache.ExpireCompanyAccessCodeSolrFilterCache(excludePublicSourceAccessRequest.CompanyId);
            _accessCodeCache.ExpireCompanyExcludedPublicSourceCache(excludePublicSourceAccessRequest.CompanyId);
            return ResponseStatus.Success;
        }
        
        #endregion
    }
}
