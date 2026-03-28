using System.Collections.Generic;

namespace LI.Model.BusinessModel.Search.Lexicon.Data
{
    /// <summary>
    /// Jel text suggestion results class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Jel")]
    public class JelTextSuggestionResults
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="JelTextSuggestionResults"/> class.
        /// </summary>
        public JelTextSuggestionResults()
        {
            Result = new List<JelTextSuggestion>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the text suggestion results.
        /// </summary>
        /// <value>
        /// The text suggestion results.
        /// </value>
        public ICollection<JelTextSuggestion> Result { get; set; }

        #endregion
    }
}