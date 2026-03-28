using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.Data.Repository.Content
{
    /// <summary>
    /// Interface for the content repository.
    /// </summary>
    public interface IContentRepository
    {
        #region Methods

        /// <summary>
        /// Gets the contents.
        /// </summary>
        /// <returns>
        /// Returns contents
        /// </returns>
        ICollection<ContentDTO> GetContents();

        /// <summary>
        /// Gets the contents.
        /// </summary>
        /// <param name="startOffset">The start page.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <returns>
        /// Returns contents
        /// </returns>
        List<ContentDTO> GetContents(int startOffset, int pageSize, int? subSiteId, string cultureCode);

        /// <summary>
        /// Saves the specified content data.
        /// </summary>
        /// <param name="contentData">The content data.</param>
        void Save(Entity.Content contentData);

        /// <summary>
        /// Gets the content.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns Content
        /// </returns>
        ContentDTO GetContent(int id);

        /// <summary>
        /// Deletes the specified content identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns true if success; otherwise false.
        /// </returns>
        bool Delete(int id);

        /// <summary>
        /// Determines whether the specified text content is exist.
        /// </summary>
        /// <param name="contentData">The content data.</param>
        /// <returns>
        /// Returns true if exists; otherwise false.
        /// </returns>
        bool IsContentExist(Entity.Content contentData);

        /// <summary>
        /// Totals the record.
        /// </summary>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <returns>
        /// Returns total
        /// </returns>
        int TotalRecord(int? subSiteId, string cultureCode);

        #endregion

    }
}
