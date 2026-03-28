using LI.Model.BusinessModel.Search.SourceSearch;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search.Source
{
    /// <summary>
    /// Interface for the publisher provider.
    /// </summary>
    public interface IPublisherProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// get the publishers
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns publisher list</returns>
        SourceCategoryResponse GetPublishers(SourceCategoryRequest request);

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
