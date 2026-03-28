using LI.Model.BusinessModel.Search.SourceSearch;
using System.Collections.Generic;

namespace LI.ServiceProxy.Search
{
    /// <summary>
    /// Interface for the publisher service proxy.
    /// </summary>
    public interface IPublisherServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the publishers.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns publishers
        /// </returns>
        SourceCategoryResponse GetPublishers(SourceCategoryRequest requestData);

        /// <summary>
        /// Gets the publishers.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns publishers
        /// </returns>
        ICollection<string> GetPublishers(int userId);

        #endregion
    }
}
