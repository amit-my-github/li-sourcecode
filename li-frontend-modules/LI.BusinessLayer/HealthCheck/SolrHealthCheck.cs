using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.HealthCheck;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Exceptions;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Search;

namespace LI.BusinessLayer.HealthCheck
{
    /// <summary>
    /// Solr health check class
    /// </summary>
    public class SolrHealthCheck : BusinessBase, IHealthCheck
    {
        #region Member variables

        /// <summary>
        /// The solr searcher interface
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrHealthCheck"/> class.
        /// </summary>
        /// <param name="solrSearcher">The solr searcher.</param>
        public SolrHealthCheck(ISolrSearcher solrSearcher)
        {
            _solrSearcher = solrSearcher;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Check the health.
        /// </summary>
        /// <returns>
        /// Return health info model for solr dependency
        /// </returns>
        public HealthInfo CheckHealth()
        {
            var healthInfo = new HealthInfo { Name = Core.Common.Constants.HealthCheck.Solr };
            try
            {
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), 30000);
                var queryBuilder = new QueryBuilder(SolrQuery.All)
                    {
                        Start = 0,
                        Rows = 10,
                        Fields = new[] { SearchIndex.Id }
                    };
                queryBuilder.ParseQueryString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrFixedParams, SubSiteCode));
                var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                healthInfo.Status = result.Header.Status == 0 ? HealthCheckStatus.Ok : HealthCheckStatus.Dead;
            }
            catch (SolrClientException ex)
            {
                LI.Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(ex);
                healthInfo.Status = HealthCheckStatus.Dead;
            }
            return healthInfo;
        }

        #endregion
    }
}
