using LI.Model.BusinessModel.Reports.AuditTrail;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using System.Collections.Generic;

namespace LI.BusinessLayer.Report.AuditTrail
{
    /// <summary>
    /// Interface for the searcher.
    /// </summary>
    public interface ISearcher : IBusinessBase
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
        /// Gets or sets the order by.
        /// </summary>
        /// <value>
        /// The order by.
        /// </value>
        ICollection<SortOrder> OrderBy { get; set; }

        /// <summary>
        /// Gets or sets the fields.
        /// </summary>
        /// <value>
        /// The fields.
        /// </value>
        ICollection<string> Fields { get; set; }

        /// <summary>
        /// Gets or sets the filter queries.
        /// </summary>
        /// <value>
        /// The filter queries.
        /// </value>
        ICollection<ISolrQuery> FilterQueries { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Gets or sets the search.
        /// </summary>
        /// <value>
        /// The search.
        /// </value>
        SolrResult Search(AuditTrailRequest auditTrailRequest);

        #endregion
    }
}
