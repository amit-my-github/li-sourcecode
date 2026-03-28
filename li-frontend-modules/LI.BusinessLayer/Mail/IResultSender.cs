using LI.Model.BusinessModel.Search;

namespace LI.BusinessLayer.Mail
{
    /// <summary>
    /// Result sender interface.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IResultSender : IBusinessBase
    {

        #region Methods

        /// <summary>
        /// Sends the specified email with results.
        /// </summary>
        /// <param name="request">The email search request.</param>
        /// <returns>Returns the status of sending result email.</returns>
        string Send(EmailSearchResultRequest request); 
        
        #endregion

    }
}
