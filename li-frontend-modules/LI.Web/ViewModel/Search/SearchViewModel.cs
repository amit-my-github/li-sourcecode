using System.Collections.Generic;

namespace LI.Web.ViewModel.Search
{
    /// <summary>
    /// Search view model class
    /// </summary>
    public class SearchViewModel
    {
        #region Properties

        /// <summary>
        /// Gets or sets the search request.
        /// </summary>
        /// <value>
        /// The search request.
        /// </value>
        public SearchRequestViewModel SearchRequest { get; set; }

        /// <summary>
        /// Gets or sets the validation message.
        /// </summary>
        /// <value>
        /// The validation message.
        /// </value>
        public string ValidationMessage { get; set; }

        /// <summary>
        /// Gets or sets the action message.
        /// </summary>
        /// <value>
        /// The action message.
        /// </value>
        public string ActionMessage { get; set; }

        /// <summary>
        /// Gets or sets the navigation labels.
        /// </summary>
        /// <value>
        /// The navigation labels.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public ICollection<KeyValuePair<string, string>> NavigationLabels { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is document visited log enabled.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is document visited log enabled; otherwise, <c>false</c>.
        /// </value>
        public bool IsDocumentVisitedLogEnabled { get; set; }

        /// <summary>
        /// Gets or sets the multiview preference.
        /// </summary>
        /// <value>
        /// The multiview preference.
        /// </value>
        public string MultiviewPreference { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is allow to borrow library catalog.
        /// </summary>
        /// <value>
        ///   true, if this instance is allow to borrow library catalog; otherwise, false.
        /// </value>
        public bool? IsAllowToBorrowLibraryCatalog { get; set; }

        #endregion
    }
}