using System.Collections.Generic;

namespace LI.Web.ViewModel.Lexicon
{
    /// <summary>
    /// jel dictionary view model class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Jel")]
    public class JelDictionaryViewModel
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="JelDictionaryViewModel"/> class.
        /// </summary>
        public JelDictionaryViewModel()
        {
            Meanings = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the dictionary.
        /// </summary>
        /// <value>
        /// The dictionary.
        /// </value>
        public string Dictionary { get; set; }

        /// <summary>
        /// Gets the meanings.
        /// </summary>
        /// <value>
        /// The meanings.
        /// </value>
       
        public ICollection<string> Meanings { get; private set; }

        /// <summary>
        /// Gets or sets the display dictionary.
        /// </summary>
        /// <value>
        /// The display dictionary.
        /// </value>
        public string DisplayDictionary { get; set; }

        /// <summary>
        /// Gets or sets the deep link.
        /// </summary>
        /// <value>
        /// The deep link.
        /// </value>
        public string DeepLink { get; set; }

        #endregion
    }
}