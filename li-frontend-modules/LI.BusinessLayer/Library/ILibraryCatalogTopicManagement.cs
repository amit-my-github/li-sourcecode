using LI.Model.BusinessModel.Library;
using System.Collections.Generic;

namespace LI.BusinessLayer.Library
{
    /// <summary>
    /// Interface for the library catalog topic management.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface ILibraryCatalogTopicManagement : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Saves the library catalog topic.
        /// </summary>
        /// <param name="libraryCatalogTopicRequest">The library catalog topic request.</param>
        /// <returns>
        /// Returns the response after saving the topic.
        /// </returns>
        string SaveLibraryCatalogTopic(LibraryCatalogTopicRequest libraryCatalogTopicRequest);

        /// <summary>
        /// Deletes the library catalog topic.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the response after deleting the topic.
        /// </returns>
        string DeleteLibraryCatalogTopic(int id, int companyId);

        /// <summary>
        /// Gets the topics.
        /// </summary>
        /// <param name="startOffset">The start offset.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the collection of topics.
        /// </returns>
        LibraryCatalogTopicResponse GetTopics(int startOffset, int companyId);

        /// <summary>
        /// Gets the topics.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns topics.
        /// </returns>
        ICollection<string> GetTopics(int companyId);

        #endregion

    }
}
