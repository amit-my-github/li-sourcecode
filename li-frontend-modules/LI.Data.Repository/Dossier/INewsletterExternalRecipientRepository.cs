using System.Collections.Generic;

namespace LI.Data.Repository.Dossier
{
    /// <summary>
    /// Interface for newsletter external recipient repository.
    /// </summary>
    public interface INewsletterExternalRecipientRepository
    {
        #region Properties

        /// <summary>
        /// Gets or sets the connection string.
        /// </summary>
        /// <value>
        /// The connection string.
        /// </value>
        string ConnectionString { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Deletes the external recipients.
        /// </summary>
        /// <param name="newsletterId">The newsletter identifier.</param>
        void DeleteExternalRecipients(long newsletterId);

        /// <summary>
        /// Deletes the external recipient by email.
        /// </summary>
        /// <param name="newsletterId">The newsletter identifier.</param>
        /// <param name="externalRecipientEmails">The external recipient emails.</param>
        void DeleteExternalRecipientByEmail(long newsletterId, ICollection<string> externalRecipientEmails);

        /// <summary>
        /// Saves the external recipient.
        /// </summary>
        /// <param name="newsletterId">The newsletter identifier.</param>
        /// <param name="email">The email.</param>
        void SaveExternalRecipient(long newsletterId, string email);

        /// <summary>
        /// Gets the external recipients.
        /// </summary>
        /// <param name="newsletterId">The newsletter identifier.</param>
        /// <returns>Returns all the external recipients of given newsletter id.</returns>
        ICollection<string> GetExternalRecipients(long newsletterId);

        /// <summary>
        /// Determines whether recipient exist to the specified newsletter identifier.
        /// </summary>
        /// <param name="newsletterId">The newsletter identifier.</param>
        /// <param name="email">The email.</param>
        /// <returns>
        /// True, if recipient exist to the specified newsletter identifier; otherwise, false.
        /// </returns>
        bool IsRecipientExist(long newsletterId, string email);

        /// <summary>
        /// Delete the by user cleanup.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteByUserId(ICollection<int> userIds);

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Deletes the dossier by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteDossierByUserId(ICollection<int> userIds);

        #endregion
    }
}
