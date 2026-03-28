using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.SearchV2;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Document provider interface
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IDocumentProvider : IBusinessBase
    {
        #region Methods
        
        /// <summary>
        /// Searches the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Return search response.</returns>
        SearchResponse Search(EmailSearchResultRequest request);
        
        #endregion

    }
}
