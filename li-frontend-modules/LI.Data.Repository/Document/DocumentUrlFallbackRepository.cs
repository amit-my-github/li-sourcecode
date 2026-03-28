using LI.Data.Framework;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.Document
{
    /// <summary>
    /// Document URL fallback repository class
    /// </summary>
    /// <seealso cref="RepositoryBase" />
    /// <seealso cref="IDocumentUrlFallbackRepository" />
    public class DocumentUrlFallbackRepository : RepositoryBase, IDocumentUrlFallbackRepository
    {
        #region Methods

        /// <summary>
        /// Gets the document URL prefixes.
        /// </summary>
        /// <returns>
        /// Returns the document URL prefixes.
        /// </returns>
        public ICollection<string> GetDocumentUrlPrefixes()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.DocumentUrlFallbacks.Select(x => x.UrlPrefix).ToList();
            }
        }

        #endregion
    }
}
