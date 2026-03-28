using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.SearchV2;

namespace LI.BusinessLayer.Mail
{
    /// <summary>
    /// Email sender interface.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IEmailSender : IBusinessBase
    {

        #region Methods
        
        /// <summary>
        /// Sends the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="searchResponse">The search response.</param>
        /// <returns>Returns status of sending status.</returns>
        string Send(EmailSearchResultRequest request, SearchResponse searchResponse); 
        
        #endregion

    }
}
