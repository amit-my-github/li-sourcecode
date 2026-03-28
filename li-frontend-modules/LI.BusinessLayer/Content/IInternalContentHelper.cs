using LI.BusinessLayer.Content.Data;
using LI.BusinessLayer.Crab.Data;

namespace LI.BusinessLayer.Content
{
    /// <summary>
    /// Internal content helper interface
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IInternalContentHelper : IBusinessBase
    {
        #region Methods
                
        /// <summary>
        /// Sends the XML.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return status of operation
        /// </returns>
        CrabServiceResponse SendXml(InternalContentXmlRequest request);

        /// <summary>
        /// Deletes the specified company name.
        /// </summary>
        /// <param name="companyName">Name of the company.</param>
        /// <param name="documentId">The document id.</param>
        /// <returns>Return crab service operation response</returns>
        CrabServiceResponse Delete(string companyName, string documentId);

        /// <summary>
        /// Removes the internal content attachment.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="internalContentId">The internal content identifier.</param>
        /// <param name="fileLocation">The file location.</param>
        /// <param name="isBatchRequest">if set to <c>true</c> when request coming from multiple delete record process.</param>
        /// <returns>
        /// Return status of remove attachment of internal content
        /// </returns>
        bool RemoveInternalContentAttachment(int companyId, long internalContentId, string fileLocation, bool isBatchRequest);

        /// <summary>
        /// Logs the user action.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="remarks">The remarks.</param>
        void LogUserAction(int companyId, int userId, int eventId, string remarks);

        #endregion
    }
}