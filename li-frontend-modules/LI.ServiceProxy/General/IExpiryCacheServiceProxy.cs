namespace LI.ServiceProxy.General
{
    /// <summary>
    /// Interface for expiry cache service proxy
    /// </summary>
    /// <seealso cref="IServiceProxyBase" />
    public interface IExpiryCacheServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Clears the publisher sso cache.
        /// </summary>
        void ClearPublisherSsoCache();
        
        /// <summary>
        /// Clears the internal knowhow configuration cache.
        /// </summary>
        /// <param name="compId">The comp identifier.</param>
        /// <returns>
        /// Returns true if success otherwise false
        /// </returns>
        bool ClearInternalKnowhowConfigCache(int compId);

        /// <summary>
        /// Clears the internal knowhow configuration cache for all company.
        /// </summary>
        void ClearInternalKnowhowConfigCacheForAllCompany();
        
        /// <summary>
        /// Expires the fallback cache.
        /// </summary>
        void ExpireFallbackCache();
        
        /// <summary>
        /// Expires the logging cache.
        /// </summary>
        void ExpireLoggingCache();
        
        /// <summary>
        /// Expires the publisher sso saml cache.
        /// </summary>
        void ExpirePublisherSsoSamlCache();

        /// <summary>
        /// Expires the access code filter cache.
        /// </summary>
        /// <param name="compId">The comp identifier.</param>
        void ExpireAccessCodeFilterCache(int compId);

        /// <summary>
        /// Expires all access code filter cache.
        /// </summary>
        void ExpireAllAccessCodeFilterCache();

        /// <summary>
        /// Expires all access code cache.
        /// </summary>
        void ExpireAllAccessCodeCache();
        
        /// <summary>
        /// Expires the publisher code mapping cache.
        /// </summary>
        void ExpirePublisherCodeMappingCache();

        /// <summary>
        /// Expires the application setting cache.
        /// </summary>
        void ExpireApplicationSettingCache();

        /// <summary>
        /// Expires the content cache.
        /// </summary>
        void ExpireContentCache();

        /// <summary>
        /// Expires the email placeholder cache.
        /// </summary>
        void ExpireEmailPlaceholderCache();

        /// <summary>
        /// Expires the email template cache.
        /// </summary>
        void ExpireEmailTemplateCache();

        /// <summary>
        /// Expires the site information cache.
        /// </summary>
        void ExpireSiteInformationCache();

        /// <summary>
        /// Expires the site statistics cache.
        /// </summary>
        void ExpireSiteStatisticsCache();

        /// <summary>
        /// Expires the document URL fallback cache.
        /// </summary>
        void ExpireDocumentUrlFallbackCache();

        /// <summary>
        /// Expires the excluded sources solr filter cache.
        /// </summary>
        void ExpireExcludedSourcesSolrFilterCache();

        /// <summary>
        /// Expires the public source access filter cache.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        void ExpireExcludedPublicSourceAccessFilterCache(int companyId);

        /// <summary>
        /// Expires all public source access filter cache.
        /// </summary>
        void ExpireAllExcludedPublicSourceAccessFilterCache();

        /// <summary>
        /// Expires the usage log publisher and publication cache.
        /// </summary>
        void ExpireUsageLogPublisherAndPublicationCache();

        #endregion
    }
}
