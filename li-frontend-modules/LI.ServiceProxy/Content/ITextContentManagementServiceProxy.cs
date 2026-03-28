using LI.Model.BusinessModel.Content;

namespace LI.ServiceProxy.Content
{
    /// <summary>
    /// Interface for the text content management service proxy.
    /// </summary>
    public interface ITextContentManagementServiceProxy : IServiceProxyBase
    {

        #region Methods

        /// <summary>
        /// Gets the contents.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns content list
        /// </returns>
        TextContentListResponse GetContents(TextContentListRequest requestData);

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
        /// Deletes the specified identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Returns status of operation</returns>
        string Delete(int id);

        #endregion

    }
}
