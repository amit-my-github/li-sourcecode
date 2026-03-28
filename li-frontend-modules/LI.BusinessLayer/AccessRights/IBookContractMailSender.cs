using LI.Model.BusinessModel.Digibieb;
using LI.Model.BusinessModel.Settings;
using System.Collections.Generic;

namespace LI.BusinessLayer.AccessRights
{
    /// <summary>
    /// Interface for Book Contract Mail Sender
    /// </summary>
    public interface IBookContractMailSender : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Sends the mail.
        /// </summary>
        /// <param name="bookContractDocuments">The book contract documents.</param>
        /// <param name="batchJobRunData">The batch job run data.</param>
        /// <returns>
        /// Returns Response
        /// </returns>
        string SendMail(ICollection<BookContractDocument> bookContractDocuments, BatchJobRunData batchJobRunData);

        #endregion
    }
}