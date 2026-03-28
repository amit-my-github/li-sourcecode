using LI.BusinessLayer.Cache;
using LI.Core.Extensions;
using LI.Data.Repository.Source;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace LI.BusinessLayer.Source
{
    /// <summary>
    /// 
    /// </summary>
    public class ExcludedPublicSourceAccessProvider : BusinessBase, IExcludedPublicSourceAccessProvider
    {

        #region Member variables

        /// <summary>
        /// The access code cache
        /// </summary>
        private readonly IAccessCodeCache _accessCodeCache;
        
        /// <summary>
        /// The excluded public source repository
        /// </summary>
        private readonly IExcludedPublicSourceRepository _excludedPublicSourceRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ExcludedPublicSourceAccessProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="accessCodeCache">The access code cache.</param>
        /// <param name="excludedPublicSourceRepository">The excluded public source repository.</param>
        public ExcludedPublicSourceAccessProvider(string subSiteCode, IAccessCodeCache accessCodeCache, IExcludedPublicSourceRepository excludedPublicSourceRepository)
        {
            _accessCodeCache = accessCodeCache;
            _excludedPublicSourceRepository = excludedPublicSourceRepository;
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
            _accessCodeCache.SubSiteCode = subSiteCode;
            base.OnSubSiteCodeChange(subSiteCode);
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            _accessCodeCache.UiCultureCode = uiCultureCode;
            base.OnUiCultureCodeChange(uiCultureCode);
        }

        /// <summary>
        /// Gets the excluded public source by company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns excluded public sources.
        /// </returns>
        public ICollection<string> GetExcludedPublicSourceByCompany(int companyId)
        {
            ICollection<string> excludedPublicSources = new List<string>();
            if (companyId > 0)
            {
                var cache = _accessCodeCache.GetCompanyExcludedPublicSourceCache(companyId) ?? FillExcludedPublicSourceCache(companyId);
                if (cache != null)
                {
                    excludedPublicSources = cache.ExcludedPublicSources;
                }
            }
            return excludedPublicSources;
        }

        /// <summary>
        /// Fills the excluded public source cache.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Excluded public source cache
        /// </returns>
        private ExcludedPublicSourceCache FillExcludedPublicSourceCache(int companyId)
        {
            var excludedPublicSourceCache = new ExcludedPublicSourceCache
            {
                Timestamp = DateTime.Now
            };
            var excludedPublicSources = new List<string>();
            var excludedPublicSourcesDetails = _excludedPublicSourceRepository.GetExcludedPublicSourceDetails(companyId);
            if (excludedPublicSourcesDetails != null && excludedPublicSourcesDetails.Count > 0)
            {
                foreach (var excludedPublicSourcesDetail in excludedPublicSourcesDetails)
                {
                    var excludedPublicSource = !string.Equals(excludedPublicSourcesDetail.PublicationTitleName, excludedPublicSourcesDetail.DisplayCode, StringComparison.Ordinal) ? string.Format(CultureInfo.InvariantCulture, "{0} ({1})", excludedPublicSourcesDetail.PublicationTitleName, excludedPublicSourcesDetail.DisplayCode) : excludedPublicSourcesDetail.DisplayCode;
                    excludedPublicSources.Add(excludedPublicSource);
                }
                excludedPublicSourceCache.ExcludedPublicSources.AddRange(excludedPublicSources);
            }
            _accessCodeCache.SetCompanyExcludedPublicSourceCache(companyId, excludedPublicSourceCache);
            return excludedPublicSourceCache;
        }

        #endregion

    }
}