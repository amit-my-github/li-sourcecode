using LI.SolrClient.Results;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search.ScenarioSearch
{
    /// <summary>
    /// Interface for the scenario search analyzer.
    /// </summary>
    public interface IScenarioSearchAnalyzer : IBusinessBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the document.
        /// </summary>
        /// <value>
        /// The document.
        /// </value>
        SolrDocument Document { get; set; }

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        string SearchText { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        int UserId { get; set; }

        /// <summary>
        /// Gets or sets the top results.
        /// </summary>
        /// <value>
        /// The top results.
        /// </value>
        ICollection<Data.TopResult> TopResults { get; }

        #endregion

        #region Methods

        /// <summary>
        /// Analyzes the specified concepts.
        /// </summary>
        /// <param name="queryTerms">The query terms.</param>
        /// <param name="topScenarios">The top scenarios.</param>
        /// <returns>
        /// Returns scenario search details
        /// </returns>
        Model.BusinessModel.Search.ScenarioSearch Analyze(ICollection<QueryTerm> queryTerms, ICollection<TopScenario> topScenarios);

        #endregion
    }
}