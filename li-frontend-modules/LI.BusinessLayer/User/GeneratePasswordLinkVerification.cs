using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Query;
using LI.SolrClient.Search;
using System.Globalization;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Generate password link verification class
    /// </summary>
    public class GeneratePasswordLinkVerification : BusinessBase, IGeneratePasswordLinkVerification
    {
        #region Member variables

        /// <summary>
        /// The solr searcher interface
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="GeneratePasswordLinkVerification"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        public GeneratePasswordLinkVerification(string subSiteCode, ISolrSearcher solrSearcher)
        {
            _solrSearcher = solrSearcher;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Verifies the generate password link.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="token">The token.</param>
        /// <returns>
        /// Returns true if link is valid otherwise false
        /// </returns>
        public bool Verify(int userId, string token)
        {
            if (userId > 0 && !string.IsNullOrWhiteSpace(token))
            {
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSecurityLogUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                var query = new SolrMultipleCriteriaQuery(new ISolrQuery[] { new SolrFieldQuery(SecurityLogIndex.EventId, EventType.UserAccountNewPasswordGenerated.ToString(CultureInfo.InvariantCulture)), new SolrFieldQuery(SecurityLogIndex.Token, token), new SolrFieldQuery(SecurityLogIndex.UserId, userId.ToString(CultureInfo.InvariantCulture)) }, QueryOperator.And);
                var queryBuilder = new QueryBuilder(query);
                var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                return UserPassword.GeneratePasswordLinkThreshold > result.NumberFound; 
            }
            return false;
        }

        #endregion
    }
}