using LI.BusinessLayer.Report.SourceUsage;
using System.Collections.Generic;

namespace LI.BusinessLayer.Cache
{
    /// <summary>
    /// Interface for the usage log publisher and publication cache.
    /// </summary>
    public interface IUsageLogPublisherAndPublicationCache : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the publisher with title cache.
        /// </summary>
        /// <param name="publishers">The publishers.</param>
        /// <returns>
        /// Returns the publication list
        /// </returns>
        ICollection<PublicationData> GetPublisherWithTitleCache(ICollection<string> publishers);

        /// <summary>
        /// Expires cache.
        /// </summary>
        void Expire();

        #endregion
    }
}
