using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.BusinessLayer.Cache
{
    /// <summary>
    /// Interface for the email placeholder cache.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IEmailPlaceholderCache : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the fixed placeholders.
        /// </summary>
        /// <param name="siteId">The site identifier.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <returns>
        /// Returns fixed placeholders
        /// </returns>
        ICollection<EmailPlaceholderDTO> GetFixedPlaceholders(int siteId, string cultureCode);

        /// <summary>
        /// Expires cache.
        /// </summary>
        void Expire();

        #endregion
    }
}
