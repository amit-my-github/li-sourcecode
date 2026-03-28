using LI.Model.BusinessModel.SearchV2;

namespace LI.Web.ViewModel.Search
{
    /// <summary>
    /// Search result view model class
    /// </summary>
    public class SearchResultViewModel
    {
        #region Properties

        /// <summary>
        /// Gets or sets a value indicating whether this instance is success.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is success; otherwise, <c>false</c>.
        /// </value>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// Gets or sets the search response.
        /// </summary>
        /// <value>
        /// The search response.
        /// </value>
        public SearchResponse SearchResponse { get; set; }

        /// <summary>
        /// Gets or sets the validation message.
        /// </summary>
        /// <value>
        /// The validation message.
        /// </value>
        public string ValidationMessage { get; set; }

        /// <summary>
        /// Gets or sets the error message.
        /// </summary>
        /// <value>
        /// The error message.
        /// </value>
        public string ErrorMessage { get; set; }

        /// <summary>
        /// Gets or sets the logged in user.
        /// </summary>
        /// <value>
        /// The logged in user.
        /// </value>
        public int? LoggedInUser { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is show move option.
        /// </summary>
        /// <value>
        ///   true if this instance is show move option otherwise false
        /// </value>
        public bool IsShowMoveOption { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is show multi view options.
        /// </summary>
        /// <value>
        ///  true then show multi-view option otherwise not.
        /// </value>
        public bool IsShowMultiviewOptions { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show transaction information.
        /// </summary>
        /// <value>
        ///   <c>true</c> if show transaction information; otherwise, <c>false</c>.
        /// </value>
        public bool ShowTransactionInformation { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to show jel text suggestions.
        /// </summary>
        /// <value>
        /// <c>true</c> if jel text suggestions is shown; otherwise, <c>false</c>.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Jel")]
        public bool ShowJelTextSuggestions { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show expand book group warning.
        /// </summary>
        /// <value>
        ///   <c>true</c> if show expand book group warning; otherwise, <c>false</c>.
        /// </value>
        public bool ShowExpandBookGroupWarning { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show expand ecli group warning.
        /// </summary>
        /// <value>
        ///   <c>true</c> if show expand ecli group warning; otherwise, <c>false</c>.
        /// </value>
        public bool ShowExpandEcliGroupWarning { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is wetten document open preference set.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is wetten document open preference set; otherwise, <c>false</c>.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
        public bool? IsWettenDocumentOpenPreferenceSet { get; set; }

        #endregion
    }
}