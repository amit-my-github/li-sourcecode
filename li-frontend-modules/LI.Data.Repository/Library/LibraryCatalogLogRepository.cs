using LI.Data.Entity;
using LI.Data.Framework;

namespace LI.Data.Repository.Library
{
    /// <summary>
    /// Library catalog log repository class
    /// </summary>
    /// <seealso cref="RepositoryBase" />
    /// <seealso cref="ILibraryCatalogLogRepository" />
    public class LibraryCatalogLogRepository : RepositoryBase, ILibraryCatalogLogRepository
    {
        #region Methods

        /// <summary>
        /// Adds the specified library catalog log.
        /// </summary>
        /// <param name="libraryCatalogLog">The library catalog log.</param>
        public void Add(LibraryCatalogLog libraryCatalogLog)
        {
            if (libraryCatalogLog != null)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    ctx.LibraryCatalogLogs.Add(libraryCatalogLog);
                    ctx.SaveChanges();
                }
            }
        }

        #endregion
    }
}
