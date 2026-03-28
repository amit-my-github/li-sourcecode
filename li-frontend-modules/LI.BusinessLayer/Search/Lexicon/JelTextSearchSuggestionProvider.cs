using LI.Model.BusinessModel.Search.Lexicon;

namespace LI.BusinessLayer.Search.Lexicon
{
    /// <summary>
    /// Jel text search suggestion provider class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IJelTextSearchSuggestionProvider" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Jel")]
    public class JelTextSearchSuggestionProvider : BusinessBase, IJelTextSearchSuggestionProvider
    {
        #region Member variables

        /// <summary>
        /// The jel text search suggestion client
        /// </summary>
        private readonly IJelTextSearchSuggestionClient _jelTextSearchSuggestionClient;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="JelTextSearchSuggestionProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="jelTextSearchSuggestionClient">The jel text search suggestion client.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "jel")]
        public JelTextSearchSuggestionProvider(string subSiteCode, IJelTextSearchSuggestionClient jelTextSearchSuggestionClient)
        {
            _jelTextSearchSuggestionClient = jelTextSearchSuggestionClient;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _jelTextSearchSuggestionClient.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _jelTextSearchSuggestionClient.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the jel text suggestions.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Jel text search suggestions response
        /// </returns>
        public JelTextSearchSuggestionResponse GetJelTextSuggestions(string searchText, int userId)
        {
            return !string.IsNullOrWhiteSpace(searchText) ? _jelTextSearchSuggestionClient.GetJelTextSuggestions(searchText, userId) : new JelTextSearchSuggestionResponse();
        }

        #endregion
    }
}
