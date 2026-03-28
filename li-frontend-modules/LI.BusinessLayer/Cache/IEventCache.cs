using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.BusinessLayer.Cache
{
    /// <summary>
    /// Interface for the event cache.
    /// </summary>
    public interface IEventCache : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the cache.
        /// </summary>
        /// <returns>
        /// Returns cache
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<EventDTO> GetCache();

        /// <summary>
        /// Expires cache.
        /// </summary>
        void Expire();

        #endregion
    }
}
