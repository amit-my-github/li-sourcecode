using System.Collections.Generic;

namespace LI.Web.ViewModel.Lexicon
{
    /// <summary>
    /// jel text search suggestion view model class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Jel")]
    public class JelTextSearchSuggestionViewModel
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="JelTextSearchSuggestionViewModel"/> class.
        /// </summary>
        public JelTextSearchSuggestionViewModel()
        {
            JelResult = new List<JelResultViewModel>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the jel result.
        /// </summary>
        /// <value>
        /// The jel result.
        /// </value>

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Jel")]
        public ICollection<JelResultViewModel> JelResult { get; private set; }

        /// <summary>
        /// Gets or Sets the Message of Light Box.
        /// </summary>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

        /// <summary>
        /// Gets or sets the search texts.
        /// </summary>
        /// <value>
        /// The search texts.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public List<string> SearchTexts { get; set; }

        #endregion
    }
}