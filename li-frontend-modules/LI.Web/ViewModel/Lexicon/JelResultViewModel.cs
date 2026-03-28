using System.Collections.Generic;

namespace LI.Web.ViewModel.Lexicon
{
    /// <summary>
    /// Jel result view model class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Jel")]
    public class JelResultViewModel
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="JelResultViewModel"/> class.
        /// </summary>
        public JelResultViewModel()
        {
            Dictionaries = new List<JelDictionaryViewModel>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the term.
        /// </summary>
        /// <value>
        /// The term.
        /// </value>
        public string Term { get; set; }

        /// <summary>
        /// Gets the dictionaries.
        /// </summary>
        /// <value>
        /// The dictionaries.
        /// </value>
        public ICollection<JelDictionaryViewModel> Dictionaries { get; private set; }

        #endregion
    }
}