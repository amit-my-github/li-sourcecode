using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.BusinessLayer.Cache
{
    /// <summary>
    /// Interface for the publication title cache.
    /// </summary>
    public interface IPublicationTitleCache : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the cache.
        /// </summary>
        /// <returns>
        /// Returns cache
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<PublicationTitleDTO> GetCache();

        /// <summary>
        /// Expires cache.
        /// </summary>
        void Expire();

        #endregion
    }
}
