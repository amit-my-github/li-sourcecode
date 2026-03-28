using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.General
{
    /// <summary>
    /// Expiry cache service proxy class
    /// </summary>
    public class ExpiryCacheServiceProxy : ServiceProxyBase, IExpiryCacheServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ExpiryCacheServiceProxy"/> class.
        /// </summary>
        public ExpiryCacheServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/General/ExpiryCache/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Clears the publisher sso cache.
        /// </summary>
        public void ClearPublisherSsoCache()
        {
            GetRequest<object>("ClearPublisherSsoCache", null);
        }
        
        /// <summary>
        /// Clears the internal knowhow configuration cache for all company.
        /// </summary>
        public void ClearInternalKnowhowConfigCacheForAllCompany()
        {
            GetRequest<object>("ClearInternalKnowhowConfigCacheForAllCompany", null);
        }
        
        /// <summary>
        /// Expires the fallback cache.
        /// </summary>
        public void ExpireFallbackCache()
        {
            GetRequest<object>("ExpireFallbackCache", null);
        }
        
        /// <summary>
        /// Expires the logging cache.
        /// </summary>
        public void ExpireLoggingCache()
        {
            GetRequest<object>("ExpireLoggingCache", null);
        }
        
        /// <summary>
        /// Expires the publisher sso saml cache.
        /// </summary>
        public void ExpirePublisherSsoSamlCache()
        {
            GetRequest<object>("ExpirePublisherSsoSamlCache", null);
        }
        
        /// <summary>
        /// Expires the access code filter cache.
        /// </summary>
        /// <param name="compId">The comp identifier.</param>
        public void ExpireAccessCodeFilterCache(int compId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"compId", compId.ToString(CultureInfo.InvariantCulture)}
                };
            GetRequest<object>("ExpireAccessCodeFilterCache", queryParam);
        }

        /// <summary>
        /// Expires all access code filter cache.
        /// </summary>
        public void ExpireAllAccessCodeFilterCache()
        {
            GetRequest<object>("ExpireAllAccessCodeFilterCache", null);
        }

        /// <summary>
        /// Clears the internal knowhow configuration cache.
        /// </summary>
        /// <param name="compId">The comp identifier.</param>
        /// <returns>
        /// Returns true if success otherwise false
        /// </returns>
        public bool ClearInternalKnowhowConfigCache(int compId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"compId", compId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<bool>("ClearInternalKnowhowConfigCache", queryParam);
        }
        
        /// <summary>
        /// Expires all access code cache.
        /// </summary>
        public void ExpireAllAccessCodeCache()
        {
            GetRequest<object>("ExpireAllAccessCodeCache", null);
        }
        
        /// <summary>
        /// Expires the publisher code mapping cache.
        /// </summary>
        public void ExpirePublisherCodeMappingCache()
        {
            GetRequest<object>("ExpirePublisherCodeMappingCache", null);
        }

        /// <summary>
        /// Expires the application setting cache.
        /// </summary>
        public void ExpireApplicationSettingCache()
        {
            GetRequest<object>("ExpireApplicationSettingCache", null);
        }

        /// <summary>
        /// Expires the content cache.
        /// </summary>
        public void ExpireContentCache()
        {
            GetRequest<object>("ExpireContentCache", null);
        }

        /// <summary>
        /// Expires the email placeholder cache.
        /// </summary>
        public void ExpireEmailPlaceholderCache()
        {
            GetRequest<object>("ExpireEmailPlaceholderCache", null);
        }

        /// <summary>
        /// Expires the email template cache.
        /// </summary>
        public void ExpireEmailTemplateCache()
        {
            GetRequest<object>("ExpireEmailTemplateCache", null);
        }

        /// <summary>
        /// Expires the site information cache.
        /// </summary>
        public void ExpireSiteInformationCache()
        {
            GetRequest<object>("ExpireSiteInformationCache", null);
        }

        /// <summary>
        /// Expires the site statistics cache.
        /// </summary>
        public void ExpireSiteStatisticsCache()
        {
            GetRequest<object>("ExpireSiteStatisticsCache", null);
        }

        /// <summary>
        /// Expires the document URL fallback cache.
        /// </summary>
        public void ExpireDocumentUrlFallbackCache()
        {
            GetRequest<object>("ExpireDocumentUrlFallbackCache", null);
        }

        /// <summary>
        /// Expires the excluded sources solr filter cache.
        /// </summary>
        public void ExpireExcludedSourcesSolrFilterCache()
        {
            GetRequest<object>("ExpireExcludedSourcesSolrFilterCache", null);
        }

        /// <summary>
        /// Expires the excluded public source access filter cache.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        public void ExpireExcludedPublicSourceAccessFilterCache(int companyId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"companyId", companyId.ToString(CultureInfo.InvariantCulture)}
            };
            GetRequest<object>("ExpireExcludedPublicSourceAccessFilterCache", queryParam);
        }

        /// <summary>
        /// Expires all excluded public source access filter cache.
        /// </summary>
        public void ExpireAllExcludedPublicSourceAccessFilterCache()
        {
            GetRequest<object>("ExpireAllExcludedPublicSourceAccessFilterCache", null);
        }

        /// <summary>
        /// Expires the usage log publisher and publication cache.
        /// </summary>
        public void ExpireUsageLogPublisherAndPublicationCache()
        {
            GetRequest<object>("ExpireUsageLogPublisherAndPublicationCache", null);
        }

        #endregion
    }
}
