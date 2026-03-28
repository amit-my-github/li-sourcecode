using LI.BusinessLayer.AccessCode.Data;

namespace LI.BusinessLayer.Cache
{
    /// <summary>
    /// Interface for the internal knowhow access configuration cache.
    /// </summary>
    public interface IInternalKnowhowAccessConfigCache : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the cache.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Internal knowhow access data
        /// </returns>
        InternalKnowhowAccessCache GetCache(int companyId);

        /// <summary>
        /// Puts the cache.
        /// </summary>
        /// <param name="internalKnowhowAccessData">The internal knowhow access data.</param>
        /// <param name="companyId">The company identifier.</param>
        void PutCache(InternalKnowhowAccessCache internalKnowhowAccessData, int companyId);

        /// <summary>
        /// Expires all cache.
        /// </summary>
        void ExpireAllCache();

        /// <summary>
        /// Expires the cache.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        void ExpireCache(int companyId);

        #endregion
    }
}
