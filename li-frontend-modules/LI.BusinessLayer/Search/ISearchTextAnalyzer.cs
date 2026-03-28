using System.Collections.Generic;

namespace LI.BusinessLayer.Search
{
    /// <summary>
    /// Interface for the search text analyzer.
    /// </summary>
    public interface ISearchTextAnalyzer : IBusinessBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the phrases.
        /// </summary>
        /// <value>
        /// The phrases.
        /// </value>
        ICollection<string> Phrases { get; }

        /// <summary>
        /// Gets or sets the words.
        /// </summary>
        /// <value>
        /// The words.
        /// </value>
        ICollection<string> Words { get; }

        /// <summary>
        /// Gets or sets the negative phrases.
        /// </summary>
        /// <value>
        /// The negative phrases.
        /// </value>
        ICollection<string> NegativePhrases { get; }

        /// <summary>
        /// Gets or sets the negative words.
        /// </summary>
        /// <value>
        /// The negative words.
        /// </value>
        ICollection<string> NegativeWords { get; }

        #endregion

        #region Methods

        /// <summary>
        /// Execute analysis for the specified text.
        /// </summary>
        /// <param name="text">The text.</param>
        void Execute(string text);
        
        #endregion
    }
}
