using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.SearchV2;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Dossier document provider interface
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IDossierDocumentProvider: IBusinessBase
    {
        
        #region Methods
        
        /// <summary>
        /// Processes the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="response">The response.</param>
        void Process(EmailSearchResultRequest request, SearchResponse response); 
        
        #endregion

    }
}
