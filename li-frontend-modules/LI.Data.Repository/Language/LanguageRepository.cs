using LI.Data.Framework;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.Language
{
    /// <summary>
    /// Language Repository Class
    /// </summary>
    /// <seealso cref="RepositoryBase" />
    /// <seealso cref="ILanguageRepository" />
    public class LanguageRepository : RepositoryBase, ILanguageRepository
    {
        #region Method

        /// <summary>
        /// Gets the language.
        /// </summary>
        /// <returns>
        /// Returns languages
        /// </returns>
        public ICollection<Entity.Language> GetLanguage()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Languages.ToList();
            }
        }

        /// <summary>
        /// Gets the language identifier.
        /// </summary>
        /// <param name="cultureCode">The culture code.</param>
        /// <returns>
        /// Returns language id
        /// </returns>
        public long GetLanguageId(string cultureCode)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Languages.First(x => x.CultureCode.Equals(cultureCode)).Id;
            }
        }

        #endregion

    }
}
