using LI.BusinessLayer.AccessCode.Data;
using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Data.Repository.AccessCode;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace LI.BusinessLayer.AccessCode
{
    /// <summary>
    /// Access code public source mapping provider class
    /// </summary>
    public class AccessCodePublicSourceMappingProvider : BusinessBase, IAccessCodePublicSourceMappingProvider
    {
        #region Member variables

        /// <summary>
        /// The access code cache
        /// </summary>
        private readonly IAccessCodeCache _accessCodeCache;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The access code unit of work
        /// </summary>
        private readonly IAccessCodeUnitOfWork _accessCodeUnitOfWork;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AccessCodePublicSourceMappingProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="accessCodeCache">The access code cache.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="accessCodeUnitOfWork">The access code unit of work.</param>
        public AccessCodePublicSourceMappingProvider(string subSiteCode, IAccessCodeCache accessCodeCache, ISubSiteInformation subSiteInformation, IAccessCodeUnitOfWork accessCodeUnitOfWork)
        {
            _accessCodeCache = accessCodeCache;
            _subSiteInformation = subSiteInformation;
            _accessCodeUnitOfWork = accessCodeUnitOfWork;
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
        /// Gets the access code public source mapping.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns mapping
        /// </returns>
        public Dictionary<string, List<string>> GetAccessCodePublicSourceMapping(int companyId)
        {
            return GetMapping(companyId, false);
        }

        /// <summary>
        /// Gets all sub site access code public source mapping.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns mapping
        /// </returns>
        public Dictionary<string, List<string>> GetAllSubSiteAccessCodePublicSourceMapping(int companyId)
        {
            return GetMapping(companyId, true);
        }

        /// <summary>
        /// Gets the mapping.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="fetchAllSubSiteCode">if set to <c>true</c> [fetch all sub site code].</param>
        /// <returns>
        /// Returns mapping
        /// </returns>
        private Dictionary<string, List<string>> GetMapping(int companyId, bool fetchAllSubSiteCode)
        {
            var subSiteCodeForCache = fetchAllSubSiteCode ? null : SubSiteCode;
            var data = _accessCodeCache.GetAccessCodePublicSourceMappingCache(companyId, subSiteCodeForCache) ?? FillMappingCache(companyId, fetchAllSubSiteCode);
            return data.Mapping;
        }

        /// <summary>
        /// Fills the mapping cache.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="fetchAllSubSiteCode">if set to <c>true</c> then fetch all sub site code.</param>
        /// <returns>
        /// Returns Access code public source mapping cache data
        /// </returns>
        private AccessCodePublicSourceMappingCache FillMappingCache(int companyId, bool fetchAllSubSiteCode)
        {
            var mapping = new Dictionary<string, List<string>>();
            int? subSiteId = null;
            if (!fetchAllSubSiteCode)
            {
                subSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID;
            }
            _accessCodeUnitOfWork.PublicationTitleRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var data = _accessCodeUnitOfWork.PublicationTitleRepository.GetAccessCodePublicSourceMapping(companyId, subSiteId);
            if (data != null && data.Tables.Count > 0)
            {
                var accessCodes = data.Tables[0].AsEnumerable().Select(dr => dr.Field<string>("AccessCode").Trim()).Distinct().ToList();
                foreach (var accessCode in accessCodes)
                {
                    var code = accessCode;
                    var sources = data.Tables[0].AsEnumerable().Where(dr => string.Equals(dr.Field<string>("AccessCode").Trim(), code, StringComparison.Ordinal)).Select(dr => dr.Field<string>("DisplayCode").Trim()).Distinct().ToList();
                    mapping.Add(accessCode, sources);
                }
            }
            var cache = new AccessCodePublicSourceMappingCache
                {
                    Timestamp = DateTime.Now,
                    Mapping = mapping
                };
            _accessCodeCache.SetAccessCodePublicSourceMappingCache(companyId, fetchAllSubSiteCode ? null : SubSiteCode, cache);
            return cache;
        }

        #endregion
        
    }
}
