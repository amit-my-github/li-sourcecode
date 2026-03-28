using LI.Model.BusinessModel.Search;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Parameters;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search
{
    /// <summary>
    /// Interface for the solr index searcher.
    /// </summary>
    public interface ISolrIndexSearcher : IBusinessBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the query.
        /// </summary>
        /// <value>
        /// The query.
        /// </value>
        ISolrQuery Query { get; set; }

        /// <summary>
        /// Gets or sets the start.
        /// </summary>
        /// <value>
        /// The start.
        /// </value>
        int? Start { get; set; }

        /// <summary>
        /// Gets or sets the rows.
        /// </summary>
        /// <value>
        /// The rows.
        /// </value>
        int? Rows { get; set; }
        
        /// <summary>
        /// Gets the shard parameters.
        /// </summary>
        /// <value>
        /// The shard parameters.
        /// </value>
        ShardParameters ShardParameters { get; set; }

        /// <summary>
        /// Gets or sets the order by.
        /// </summary>
        /// <value>
        /// The order by.
        /// </value>
        ICollection<SortOrder> OrderBy { get; }

        /// <summary>
        /// Gets or sets the fields.
        /// </summary>
        /// <value>
        /// The fields.
        /// </value>
        ICollection<string> Fields { get; }

        /// <summary>
        /// Gets or sets the facet.
        /// </summary>
        /// <value>
        /// The facet.
        /// </value>
        FacetParameters Facet { get; set; }

        /// <summary>
        /// Gets or sets the filter queries.
        /// </summary>
        /// <value>
        /// The filter queries.
        /// </value>
        ICollection<ISolrQuery> FilterQueries { get; }

        /// <summary>
        /// Gets or sets the extra queries.
        /// </summary>
        /// <value>
        /// The extra queries.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        ICollection<KeyValuePair<string, ISolrQuery>> ExtraQueries { get; }

        /// <summary>
        /// Gets or sets the result collapsing.
        /// </summary>
        /// <value>
        /// The result collapsing.
        /// </value>
        ResultCollapsingParameters ResultCollapsing { get; set; }

        /// <summary>
        /// Gets or sets the result expanding.
        /// </summary>
        /// <value>
        /// The result expanding.
        /// </value>
        ResultExpandingParameters ResultExpanding { get; set; }

        /// <summary>
        /// Gets or sets the solr fixed parameters.
        /// </summary>
        /// <value>
        /// The solr fixed parameters.
        /// </value>
        string SolrFixedParameters { get; set; }

        /// <summary>
        /// Gets or sets the query fields.
        /// </summary>
        /// <value>
        /// The query fields.
        /// </value>
        ICollection<QueryField> QueryFields { get; }

        /// <summary>
        /// Gets or sets the excluded filter queries.
        /// </summary>
        /// <value>
        /// The excluded filter queries.
        /// </value>
        ICollection<ISolrQuery> ExcludedFilterQueries { get; }

        /// <summary>
        /// Gets or sets the extra parameters.
        /// </summary>
        /// <value>
        /// The extra parameters.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        ICollection<KeyValuePair<string, string>> ExtraParams { get; }

        /// <summary>
        /// Gets or sets the caller.
        /// </summary>
        /// <value>
        /// The caller.
        /// </value>
        string Caller { get; set; }

        /// <summary>
        /// Gets the transactions.
        /// </summary>
        /// <value>
        /// The transactions.
        /// </value>
        ICollection<TransactionInformation> Transactions { get; }

        #endregion

        #region Methods

        /// <summary>
        /// Executes this instance.
        /// </summary>
        /// <returns>Returns solr result</returns>
        SolrResult Execute();

        #endregion
    }
}
