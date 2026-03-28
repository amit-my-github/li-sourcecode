using LI.Model.BusinessModel.SearchV2;

namespace LI.BusinessLayer.Search.SpecialFeature
{
    /// <summary>
    /// Alternative publication provider class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IAlternativePublicationProvider" />
    public class AlternativePublicationProvider : BusinessBase, IAlternativePublicationProvider
    {
        #region Member variables

        /// <summary>
        /// The alternative publication searcher
        /// </summary>
        private readonly IAlternativePublicationSearcher _alternativePublicationSearcher;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AlternativePublicationProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="alternativePublicationSearcher">The alternative publication searcher.</param>
        public AlternativePublicationProvider(string subSiteCode, IAlternativePublicationSearcher alternativePublicationSearcher)
        {
            _alternativePublicationSearcher = alternativePublicationSearcher;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Properties
        
        /// <summary>
        /// Gets or sets the excluded document identifier.
        /// </summary>
        /// <value>
        /// The excluded document identifier.
        /// </value>
        public string ExcludedDocumentId { get; set; }

        /// <summary>
        /// Gets or sets the search number query.
        /// </summary>
        /// <value>
        /// The search number query.
        /// </value>
        public string SearchNumberQuery { get; set; }
        
        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _alternativePublicationSearcher.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _alternativePublicationSearcher.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Resets this instance.
        /// </summary>
        public void Reset()
        {
            ExcludedDocumentId = null;
            SearchNumberQuery = null;
        }
        
        /// <summary>
        /// Gets the alternative publications.
        /// </summary>
        /// <returns>Returns alternative publications.</returns>
        public AlternativePublicationResponse GetPublications()
        {
            var alternativePublicationResponse = new AlternativePublicationResponse();
            if (!string.IsNullOrWhiteSpace(SearchNumberQuery))
            {
                SetAlternativePublicationSearcher();
                alternativePublicationResponse.AlternativePublications = _alternativePublicationSearcher.Execute();
            }
            return alternativePublicationResponse;
        }
        
        /// <summary>
        /// Sets the alternative publication searcher.
        /// </summary>
        private void SetAlternativePublicationSearcher()
        {
            _alternativePublicationSearcher.Reset();
            _alternativePublicationSearcher.ExcludedDocumentId = !string.IsNullOrWhiteSpace(ExcludedDocumentId) ? ExcludedDocumentId : null;
            _alternativePublicationSearcher.SearchNumberQuery = SearchNumberQuery;
        }

        #endregion
    }
}