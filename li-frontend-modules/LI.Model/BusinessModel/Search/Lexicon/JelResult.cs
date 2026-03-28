using System.Collections.Generic;

namespace LI.Model.BusinessModel.Search.Lexicon
{
    /// <summary>
    /// Jel result class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Jel")]
    public class JelResult
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="JelResult"/> class.
        /// </summary>
        public JelResult()
        {
            Dictionaries = new List<JelDictionary>();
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
        public ICollection<JelDictionary> Dictionaries { get; private set; }

        #endregion
    }

}
