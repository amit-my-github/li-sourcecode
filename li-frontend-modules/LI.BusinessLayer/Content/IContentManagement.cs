using LI.Model.BusinessModel.Content;

namespace LI.BusinessLayer.Content
{
    /// <summary>
    /// Interface for the content management.
    /// </summary>
    public interface IContentManagement : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Saves the specified text content.
        /// </summary>
        /// <param name="textContent">Content of the text.</param>
        /// <returns>Returns status of operation</returns>
        string Save(TextContent textContent);

        /// <summary>
        /// Gets the content.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns Text content
        /// </returns>
        TextContent GetContent(int id);

        /// <summary>
        /// Deletes the specified content.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Returns status of operation</returns>
        string Delete(int id);
        
        #endregion

    }
}
