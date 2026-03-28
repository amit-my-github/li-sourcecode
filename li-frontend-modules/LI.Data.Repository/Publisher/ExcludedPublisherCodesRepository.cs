using LI.Data.Framework;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.Publisher
{
    /// <summary>
    /// Excluded publisher code repository
    /// </summary>
    /// <seealso cref="IExcludedPublisherCodesRepository" />
    public class ExcludedPublisherCodesRepository : RepositoryBase, IExcludedPublisherCodesRepository
    {
        #region Methods

        /// <summary>
        /// Gets the excluded publisher codes.
        /// </summary>
        /// <returns>Return excluded publisher codes</returns>
        public ICollection<string> GetExcludedPublisherCodes()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.ExcludedPublisherCodes.Select(x => x.Code).ToList();
            }
        }

        #endregion
    }
}
