using LI.Model.BusinessModel.Publisher;
using System.Collections.Generic;

namespace LI.ServiceProxy.Publisher
{
    /// <summary>
    /// Interface for the publisher service.
    /// </summary>
    public interface IPublisherServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the publishers.
        /// </summary>
        /// <returns>
        /// Returns Publishers 
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        List<PublisherDetail> GetAllPublishers();

        /// <summary>
        /// Gets the publishers from solr.
        /// </summary>
        /// <returns>
        /// Returns publishers.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<string> GetPublishersFromSolr();

        #endregion
    }
}
