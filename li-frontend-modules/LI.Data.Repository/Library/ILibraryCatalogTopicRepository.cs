using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.Data.Repository.Library
{
    /// <summary>
    /// Interface for the library catalog topic repository.
    /// </summary>
    public interface ILibraryCatalogTopicRepository
    {
        #region Properties

        /// <summary>
        /// Gets or sets the connection string.
        /// </summary>
        /// <value>
        /// The connection string.
        /// </value>
        string ConnectionString { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the topics.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the topics 
        /// </returns>
        ICollection<string> GetTopics(int companyId);

        /// <summary>
        /// Gets the topics.
        /// </summary>
        /// <param name="startOffset">The start offset.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the collection of topics
        /// </returns>
        ICollection<LibraryCatalogTopicDTO> GetTopics(int startOffset, int pageSize, int companyId);

        /// <summary>
        /// Gets the topics.
        /// </summary>
        /// <param name="catalogId">The catalog identifier.</param>
        /// <returns>Returns the topics</returns>
        ICollection<LibraryCatalogTopicMappingDTO> GetTopics(long catalogId);

        /// <summary>
        /// Adds the specified library catalog topic.
        /// </summary>
        /// <param name="libraryCatalogTopic">The library catalog topic.</param>
        void Add(LibraryCatalogTopic libraryCatalogTopic);

        /// <summary>
        /// Adds the specified library catalog topics.
        /// </summary>
        /// <param name="libraryCatalogTopics">The library catalog topics.</param>
        void Add(ICollection<LibraryCatalogTopicMapping> libraryCatalogTopics);

        /// <summary>
        /// Deletes the topic for specified identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        void Delete(int id, int companyId);

        /// <summary>
        /// Deletes the specified ids.
        /// </summary>
        /// <param name="ids">The ids.</param>
        void Delete(ICollection<long> ids);

        /// <summary>
        /// Gets the total topics.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns total topics.
        /// </returns>
        int GetTotalTopics(int companyId);

        /// <summary>
        /// Determines whether the topic exist for the specified topic name.
        /// </summary>
        /// <param name="topicName">Name of the topic.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        ///   <c>true</c> if it topic exist for the specified topic name; otherwise, <c>false</c>.
        /// </returns>
        bool IsTopicExist(string topicName, int companyId);

        /// <summary>
        /// Updates the specified library catalog topic.
        /// </summary>
        /// <param name="libraryCatalogTopic">The library catalog topic.</param>
        /// <returns>
        /// Returns true if the topic value is updated.
        /// </returns>
        bool Update(LibraryCatalogTopic libraryCatalogTopic);

        /// <summary>
        /// Deletes by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyId(ICollection<int> companyIds);

        #endregion
    }
}
