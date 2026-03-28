using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Solr
{
    /// <summary>
    /// Solr URL provider class
    /// </summary>
    public static class SolrUrlProvider
    {
        #region Methods

        /// <summary>
        /// Gets the search URL.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Returns search URL
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1055:UriReturnValuesShouldNotBeStrings")]
        public static string GetSearchUrl(string subSiteCode)
        {
            return ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrCloudSearchCoreUrl, subSiteCode);
        }

        /// <summary>
        /// Gets the usage log URL.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Returns usage log URL
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1055:UriReturnValuesShouldNotBeStrings")]
        public static string GetUsageLogUrl(string subSiteCode)
        {
            return ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrCloudUsageLogCoreUrl, subSiteCode);
        }

        /// <summary>
        /// Gets the security log URL.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Returns security log URL
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1055:UriReturnValuesShouldNotBeStrings")]
        public static string GetSecurityLogUrl(string subSiteCode)
        {
            return ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrCloudSecurityLogCoreUrl, subSiteCode);
        }

        /// <summary>
        /// Gets the awareness box URL.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Returns awareness box URL
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1055:UriReturnValuesShouldNotBeStrings")]
        public static string GetAwarenessBoxUrl(string subSiteCode)
        {
            return ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrCloudAwarenessBoxCoreUrl, subSiteCode);
        }

        /// <summary>
        /// Gets the name of the awareness box collection.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Returns name of the awareness box collection
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed", Justification = "This rule has been deprecated in new analyzers.")]
        public static string GetAwarenessBoxCollectionName(string subSiteCode)
        {
            return ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrCloudAwarenessBoxCollectionName, subSiteCode);
        }

        /// <summary>
        /// Gets the spellcheck URL.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Returns spellcheck URL
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1055:UriReturnValuesShouldNotBeStrings")]
        public static string GetSpellcheckUrl(string subSiteCode)
        {
            return SearchConfigurationManager.GetKey(SearchParameter.SolrCloudSpellcheckUrl, subSiteCode, string.Empty);
        }
        
        /// <summary>
        /// Gets the solr shards for alert process.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>Return Solr shards</returns>
        public static ICollection<string> GetSolrShardsForAlertProcess(string subSiteCode)
        {
            var solrShards = new List<string>();
            var shards = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrShardsForAlertProcess, subSiteCode).Split("|".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
            if (shards.Length > 0)
            {
                solrShards.AddRange(shards);
            }
            return solrShards;
        }

        /// <summary>
        /// Gets the logging index shards.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>Return Solr shards</returns>
        public static ICollection<string> GetLoggingIndexShards(string subSiteCode)
        {
            var solrShards = new List<string>();
            var shards = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.LoggingIndexShards, subSiteCode).Split(",".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
            if (shards.Length > 0)
            {
                solrShards.AddRange(shards);
            }
            return solrShards;
        }

        #endregion
    }
}