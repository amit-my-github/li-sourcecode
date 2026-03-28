using LI.Model.BusinessModel.Documents.Content;

namespace LI.BusinessLayer.Document.Content
{
    /// <summary>
    /// Interface for the content type detector class.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IContentTypeDetector : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the type of the content.
        /// </summary>
        /// <param name="documentContentTypeRequest">The document content type request.</param>
        /// <returns>Return content type details</returns>
        DocumentContentTypeResponse GetContentType(DocumentContentTypeRequest documentContentTypeRequest);

        #endregion
    }
}