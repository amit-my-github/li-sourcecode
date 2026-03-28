using LI.Data.Framework;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Knowhow library system repository class
    /// </summary>
    public class KnowhowLibrarySystemRepository : RepositoryBase, IKnowhowLibrarySystemRepository
    {
        #region Methods

        /// <summary>
        /// Gets the library systems.
        /// </summary>
        /// <returns>
        /// Returns key value pair of id and library system name
        /// </returns>
        public Dictionary<int, string> GetLibrarySystems()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.KnowhowLibrarySystems.ToDictionary(key => key.Id, value => value.Name);
            }
        }

        #endregion
    }
}