using System.Collections.Generic;

namespace LI.BusinessLayer.Search.Lexicon
{
    /// <summary>
    /// Interface for the jel dictionary provider.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Jel")]
    public interface IJelDictionaryProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the dictionaries.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns the collection of dictionaries.
        /// </returns>
        ICollection<string> GetDictionaries(int userId);

        #endregion
    }
}
