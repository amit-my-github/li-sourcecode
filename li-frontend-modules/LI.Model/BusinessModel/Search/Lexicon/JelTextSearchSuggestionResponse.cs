using System.Collections.Generic;

namespace LI.Model.BusinessModel.Search.Lexicon
{
    /// <summary>
    /// Jel text search suggestion response class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Jel")]
    public class JelTextSearchSuggestionResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="JelTextSearchSuggestionResponse"/> class.
        /// </summary>
        public JelTextSearchSuggestionResponse()
        {
            JelResult = new List<JelResult>();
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
        public ICollection<JelResult> JelResult { get; private set; }

        #endregion

    }
}
