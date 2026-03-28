using LI.Model.BusinessModel.Search;

namespace LI.ServiceProxy.Mail
{
    /// <summary>
    /// Result sender service proxy interface
    /// </summary>
    public interface IResultSenderServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Sends the specified email with results.
        /// </summary>
        /// <param name="emailSearchRequest">The email search request.</param>
        /// <returns>Returns the status of sending result email.</returns>
        string Send(EmailSearchResultRequest emailSearchRequest); 

        #endregion
    }
}
