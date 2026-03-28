using System.Collections.Generic;

namespace LI.Model.BusinessModel.Search.Lexicon
{
    /// <summary>
    /// Jel dictionary class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1711:IdentifiersShouldNotHaveIncorrectSuffix")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Jel")]
    public class JelDictionary
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="JelDictionary"/> class.
        /// </summary>
        public JelDictionary()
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

        /// <summary>
        /// Gets or sets a value indicating whether it shows all meanings.
        /// </summary>
        /// <value>
        /// <c>true</c> if it shows all meanings; otherwise, <c>false</c>.
        /// </value>
        public bool ShowAllMeanings { get; set; }

        #endregion

    }
}
