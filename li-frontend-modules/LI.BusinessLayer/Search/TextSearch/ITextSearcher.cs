using LI.BusinessLayer.Search.Data;
using LI.Model.BusinessModel.Search;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search.Facet;
using System.Collections.Generic;
using SearchRequest = LI.Model.BusinessModel.SearchV2.SearchRequest;

namespace LI.BusinessLayer.Search.TextSearch
{
    /// <summary>
    /// Interface for the text searcher.
    /// </summary>
    public interface ITextSearcher : IBusinessBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        int UserId { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether prevent faceting.
        /// </summary>
        /// <value>
        /// Returns <c>true</c> if prevent faceting; otherwise, <c>false</c>.
        /// </value>
        bool PreventFaceting { get; set; }

        /// <summary>
        /// Gets or sets the automatic click navigations.
        /// </summary>
        /// <value>
        /// The automatic click navigations.
        /// </value>
        ICollection<string> AutoClickNavigations { get; }

        /// <summary>
        /// Gets or sets the applied custom filters.
        /// </summary>
        /// <value>
        /// The applied custom filters.
        /// </value>
        ICollection<CustomFilterDetail> AppliedCustomFilters { get; }

        /// <summary>
        /// Gets the filters.
        /// </summary>
        /// <value>
        /// The filters.
        /// </value>
        ICollection<ISolrQuery> Filters { get; }

        /// <summary>
        /// Gets or sets the special feature query.
        /// </summary>
        /// <value>
        /// The special feature query.
        /// </value>
        ISolrQuery SpecialFeatureQuery { get; set; }

        /// <summary>
        /// Gets the fields.
        /// </summary>
        /// <value>
        /// The fields.
        /// </value>
        ICollection<string> Fields { get; }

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
        /// Gets the facet queries.
        /// </summary>
        /// <value>
        /// The facet queries.
        /// </value>
        ICollection<SolrFacetQuery> FacetQueries { get; }

        /// <summary>
        /// Gets the dossier documents.
        /// </summary>
        /// <value>
        /// The dossier documents.
        /// </value>
        ICollection<DossierDocument> DossierDocuments { get; }

        /// <summary>
        /// Gets the document having attached notes.
        /// </summary>
        /// <value>
        /// The document having attached notes.
        /// </value>
        ICollection<DossierDocument> DocumentHavingAttachedNotes { get; }

        /// <summary>
        /// Gets the type of the dossier.
        /// </summary>
        /// <value>
        /// The type of the dossier.
        /// </value>
        string DossierType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show parliament dossier facet.
        /// </summary>
        /// <value>
        /// <c>true</c> if show parliament dossier facet; otherwise, <c>false</c>.
        /// </value>
        bool ShowParliamentDossierFacet { get; set; }

        /// <summary>
        /// Gets the transactions.
        /// </summary>
        /// <value>
        /// The transactions.
        /// </value>
        ICollection<TransactionInformation> Transactions { get; }

        /// <summary>
        /// Gets or sets a value indicating whether use search configuration.
        /// </summary>
        /// <value>
        ///   <c>true</c> if use search configuration; otherwise, <c>false</c>.
        /// </value>
        bool UseSearchConfiguration { get; set; }

        /// <summary>
        /// Gets the applied collection filters.
        /// </summary>
        /// <value>
        /// The applied collection filters.
        /// </value>
        ICollection<CollectionFilterDetail> AppliedCollectionFilters { get; }

        #endregion

        #region Methods

        /// <summary>
        /// Searches using specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns result of search</returns>
        SolrResult Search(SearchRequest request);

        /// <summary>
        /// Sets the shard parameter.
        /// </summary>
        void SetShardParameter();
        
        /// <summary>
        /// Resets this instance.
        /// </summary>
        void Reset();

        #endregion
    }
}
