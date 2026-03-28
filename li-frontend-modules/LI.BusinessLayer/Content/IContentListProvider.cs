using LI.Model.BusinessModel.Content;

namespace LI.BusinessLayer.Content
{
    /// <summary>
    /// Interface for the content list provider.
    /// </summary>
    public interface IContentListProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the contents.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Text content list response
        /// </returns>
        TextContentListResponse GetContents(TextContentListRequest requestData);

        #endregion

    }
}   
