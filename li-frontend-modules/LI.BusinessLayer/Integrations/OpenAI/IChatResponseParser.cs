using System.Collections.Generic;

namespace LI.BusinessLayer.Integrations.OpenAI
{
    /// <summary>
    /// Interface for the i chat response parser.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IChatResponseParser : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Extracts the query.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <returns>
        /// Returns query
        /// </returns>
        string ExtractQuery(string text);

        /// <summary>
        /// Extracts the law areas.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <returns>
        /// Returns law areas
        /// </returns>
        ICollection<string> ExtractLawAreas(string text);

        #endregion
    }
}
