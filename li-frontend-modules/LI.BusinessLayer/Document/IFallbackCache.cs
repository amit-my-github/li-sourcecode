using System.Collections.Generic;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Interface for the fallback cache.
    /// </summary>
    public interface IFallbackCache : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the data.
        /// </summary>
        /// <returns>
        /// Returns fallback source list
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<FallbackCacheItem> GetData();

        /// <summary>
        /// Puts the data.
        /// </summary>
        /// <param name="data">The data.</param>
        void PutData(ICollection<FallbackCacheItem> data);

        /// <summary>
        /// Expires cache.
        /// </summary>
        void Expire();

        #endregion
    }
}
