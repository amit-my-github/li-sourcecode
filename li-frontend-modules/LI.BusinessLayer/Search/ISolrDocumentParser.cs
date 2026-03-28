using LI.Model.BusinessModel.Search;
using LI.SolrClient.Results;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search
{
    /// <summary>
    /// Interface for the solr document parser.
    /// </summary>
    public interface ISolrDocumentParser : IBusinessBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the expanded results.
        /// </summary>
        /// <value>
        /// The expanded results.
        /// </value>
        ICollection<ExpandedResult> ExpandedResults { get; }

        /// <summary>
        /// Gets or sets a value indicating whether prevent custom title.
        /// </summary>
        /// <value>
        ///   <c>true</c> if prevent custom title; otherwise, <c>false</c>.
        /// </value>
        bool PreventCustomTitle { get; set; }

        /// <summary>
        /// Gets or sets the type of the search.
        /// </summary>
        /// <value>
        /// The type of the search.
        /// </value>
        string SearchType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether include search type in URL.
        /// </summary>
        /// <value>
        /// <c>true</c> if include search type in URL; otherwise, <c>false</c>.
        /// </value>
        bool IncludeSearchTypeInUrl { get; set; }

        /// <summary>
        /// Gets or sets the top results.
        /// </summary>
        /// <value>
        /// The top results.
        /// </value>
        ICollection<Data.TopResult> TopResults { get; }

        /// <summary>
        /// Gets or sets a value indicating whether prevent document links.
        /// </summary>
        /// <value>
        /// <c>true</c> if prevent document links; otherwise, <c>false</c>.
        /// </value>
        bool PreventDocumentLinks { get; set; }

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
        /// Gets or sets a value indicating whether prevent alternative publications.
        /// </summary>
        /// <value>
        /// True if alternative publications are prevented in result otherwise, false.
        /// </value>
        bool PreventAlternativePublications { get; set; }

        /// <summary>
        /// Gets or sets the extended result.
        /// </summary>
        /// <value>
        /// The extended result.
        /// </value>
        ExtendedResult ExtendedResult { get; set; }

        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        long? DossierId { get; set; }

        /// <summary>
        /// Gets the transactions.
        /// </summary>
        /// <value>
        /// The transactions.
        /// </value>
        ICollection<TransactionInformation> Transactions { get; }

        /// <summary>
        /// Gets or sets the search from.
        /// </summary>
        /// <value>
        /// The search from.
        /// </value>
        string SearchFrom { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Parses the specified document.
        /// </summary>
        /// <param name="solrDocument">The solr document.</param>
        /// <returns>
        /// Return document
        /// </returns>
        Model.BusinessModel.SearchV2.Document Parse(SolrDocument solrDocument);

        /// <summary>
        /// Parses the specified documents.
        /// </summary>
        /// <param name="solrDocuments">The solr documents.</param>
        /// <returns>
        /// Return documents
        /// </returns>
        ICollection<Model.BusinessModel.SearchV2.Document> Parse(ICollection<SolrDocument> solrDocuments);

        #endregion
    }
}
