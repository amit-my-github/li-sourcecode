using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.Search.Navigation;
using LI.Model.BusinessModel.Search.SpecialFeature;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.SearchV2
{
    /// <summary>
    /// Search response class
    /// </summary>
    public class SearchResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchResponse"/> class.
        /// </summary>
        public SearchResponse()
        {
            Documents = new List<Document>();
            NavigationGroups = new List<NavigationGroup>();
            AutoFilters = new List<AutoFilter>();
            PowerFilters = new List<PowerFilter>();
            AppliedCustomFilters = new List<CustomFilterDetail>();
            ExcludedFilters = new List<string>();
            SourceDetails = new List<SourceData>();
            SubDossiers = new List<SubDossierMetadata>();
            Transactions = new List<TransactionInformation>();
            AppliedCollectionFilters = new List<CollectionFilterDetail>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the count.
        /// </summary>
        /// <value>
        /// The count.
        /// </value>
        public int Count { get; set; }

        /// <summary>
        /// Gets or sets the documents.
        /// </summary>
        /// <value>
        /// The documents.
        /// </value>
        public ICollection<Document> Documents { get; private set; }

        /// <summary>
        /// Gets or sets the navigations.
        /// </summary>
        /// <value>
        /// The navigations.
        /// </value>
        public ICollection<NavigationGroup> NavigationGroups { get; private set; }

        /// <summary>
        /// Gets or sets the automatic filters.
        /// </summary>
        /// <value>
        /// The automatic filters.
        /// </value>
        public ICollection<AutoFilter> AutoFilters { get; private set; }

        /// <summary>
        /// Gets or sets the power filters.
        /// </summary>
        /// <value>
        /// The power filters.
        /// </value>
        public ICollection<PowerFilter> PowerFilters { get; private set; }

        /// <summary>
        /// Gets or sets the applied custom filters.
        /// </summary>
        /// <value>
        /// The applied custom filters.
        /// </value>
        public ICollection<CustomFilterDetail> AppliedCustomFilters { get; private set; }

        /// <summary>
        /// Gets or sets the scenario search.
        /// </summary>
        /// <value>
        /// The scenario search.
        /// </value>
        public ScenarioSearch ScenarioSearch { get; set; }

        /// <summary>
        /// Gets or sets the spell suggestion.
        /// </summary>
        /// <value>
        /// The spell suggestion.
        /// </value>
        public SpellcheckResult SpellSuggestion { get; set; }

        /// <summary>
        /// Gets or sets the alert detail.
        /// </summary>
        /// <value>
        /// The alert detail.
        /// </value>
        public AlertDetail AlertDetail { get; set; }

        /// <summary>
        /// Gets or sets the excluded filters.
        /// </summary>
        /// <value>
        /// The excluded filters.
        /// </value>
        public ICollection<string> ExcludedFilters { get; private set; }

        /// <summary>
        /// Gets the source details.
        /// </summary>
        /// <value>
        /// The source details.
        /// </value>
        public ICollection<SourceData> SourceDetails { get; private set; }

        /// <summary>
        /// Gets or sets the dossier data.
        /// </summary>
        /// <value>
        /// The dossier data.
        /// </value>
        public DossierMetadata DossierData { get; set; }

        /// <summary>
        /// Gets or sets the sub dossiers.
        /// </summary>
        /// <value>
        /// The sub dossiers.
        /// </value>
        public ICollection<SubDossierMetadata> SubDossiers { get; private set; }

        /// <summary>
        /// Gets or sets the sub dossier data.
        /// </summary>
        /// <value>
        /// The sub dossier data.
        /// </value>
        public SubDossierMetadata SubDossierData{ get; set; }

        /// <summary>
        /// Gets or sets the pending document criteria.
        /// </summary>
        /// <value>
        /// The pending document criteria.
        /// </value>
        public PendingDocumentCriteria PendingDocumentCriteria { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the special feature metadata.
        /// </summary>
        /// <value>
        /// The special feature metadata.
        /// </value>
        public SpecialFeatureMetadata SpecialFeatureMetadata { get; set; }

        /// <summary>
        /// Gets or sets the search request identifier.
        /// </summary>
        /// <value>
        /// The search request identifier.
        /// </value>
        public string SearchRequestId { get; set; }

        /// <summary>
        /// Gets the transactions.
        /// </summary>
        /// <value>
        /// The transactions.
        /// </value>
        public ICollection<TransactionInformation> Transactions { get; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is show custom filter.
        /// </summary>
        /// <value>
        /// True if this instance is show custom filter; otherwise, False
        /// </value>
        public bool IsShowCustomFilter { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is show collection filter.
        /// </summary>
        /// <value>
        /// True, if this instance is show collection filter; otherwise, False.
        /// </value>
        public bool IsShowCollectionFilter { get; set; }

        /// <summary>
        /// Gets the applied collection filters.
        /// </summary>
        /// <value>
        /// The applied collection filters.
        /// </value>
        public ICollection<CollectionFilterDetail> AppliedCollectionFilters { get; }

        #endregion
    }
}
