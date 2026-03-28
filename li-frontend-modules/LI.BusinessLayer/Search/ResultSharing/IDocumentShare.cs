using LI.Model.BusinessModel.Search;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search.ResultSharing
{
    /// <summary>
    /// Interface for document share
    /// </summary>
    public interface IDocumentShare: IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Shares the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="documents">The documents.</param>
        void Share(EmailSearchResultRequest request, ICollection<Model.BusinessModel.SearchV2.Document> documents);

        #endregion
    }
}