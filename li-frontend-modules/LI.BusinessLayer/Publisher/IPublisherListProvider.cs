using LI.Model.BusinessModel.Publisher;
using System.Collections.Generic;

namespace LI.BusinessLayer.Publisher
{
    /// <summary>
    /// Interface for the publisher list provider.
    /// </summary>
    public interface IPublisherListProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the publisher details.
        /// </summary>
        /// <returns>
        /// Returns publishers
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        List<PublisherDetail> GetPublishers();

        /// <summary>
        /// Gets all publisher.
        /// </summary>
        /// <returns>
        /// Returns List of publisher.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<PublisherData> GetAllPublisher();

        /// <summary>
        /// Gets the publisher.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Publisher data
        /// </returns>
        PublisherData GetPublisher(int userId);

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
