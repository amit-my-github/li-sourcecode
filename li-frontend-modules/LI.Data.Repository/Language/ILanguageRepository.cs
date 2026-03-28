using System.Collections.Generic;

namespace LI.Data.Repository.Language
{
    /// <summary>
    /// Language Repository Interface
    /// </summary>
    public interface ILanguageRepository
    {
        #region Method

        /// <summary>
        /// Gets the language.
        /// </summary>
        /// <returns></returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<Entity.Language> GetLanguage();

        /// <summary>
        /// Gets the language identifier.
        /// </summary>
        /// <param name="cultureCode">The culture code.</param>
        /// <returns>
        /// Returns language id
        /// </returns>
        long GetLanguageId(string cultureCode);

        #endregion

    }
}
