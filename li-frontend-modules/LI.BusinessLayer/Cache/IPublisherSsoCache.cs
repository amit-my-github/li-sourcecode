using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.BusinessLayer.Cache
{
    /// <summary>
    /// Interface for the publisher sso cache.
    /// </summary>
    public interface IPublisherSsoCache : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Expires this instance.
        /// </summary>
        void Expire();

        /// <summary>
        /// Gets the publisher sso information cache.
        /// </summary>
        /// <returns>Return sso details</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<SsoDetailDTO> GetPublisherSsoInformationCache();

        #endregion
    }
}