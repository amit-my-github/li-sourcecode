using LI.Data.Entity.DTO;
using System.Collections.Generic;
using System.Data;

namespace LI.Data.Repository.Dossier
{
    /// <summary>
    /// Interface for the newsletter recipient.
    /// </summary>
    public interface INewsletterRecipientRepository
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
        /// Deletes the specified user identifier.
        /// Employee is moved to another company
        /// Delete all previous company-newsletter recipient access 
        /// Delete NewsletterRecipient
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns true if successfully deleted data else false.</returns>
        bool Delete(int userId);

        /// <summary>
        /// Deletes the newsletter recipient by department.
        /// Employee is moved to another department of the same company
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="department">The department.</param>
        void DeleteByDepartment(int userId, string department);

        /// <summary>
        /// Adjusts the newsletter recipient access for new user.
        /// A new employee is created in a company
        /// Get all company/department newsletter recipient of the company - to give access rights to new user 
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="department">The department.</param>
        void AdjustNewsletterRecipientAccessForNewUser(int companyId, int userId, string department);

        /// <summary>
        /// Adjusts the newsletter recipient access edit with move.
        /// Employee is moved to another company
        /// Add new access for all company-newsletter recipient of new company where the user is now moving to
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        void AdjustNewsletterRecipientAccessMoveToAnotherCompany(int companyId, int userId);

        /// <summary>
        /// Adjusts the newsletter recipient access edit with move.
        /// Employee is moved to another department of the same company
        /// Add new access for all department newsletter recipient of new company where the user is now moving to
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="department">The department.</param>
        void AdjustNewsletterRecipientAccessMoveToAnotherDepartment(int companyId, int userId, string department);

        /// <summary>
        /// Saves the external recipient.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        void SaveExternalRecipient(long dossierId, int userId);

        /// <summary>
        /// Determines whether specified recipient exists or not.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="newsletterId">The newsletter identifier.</param>
        /// <returns>
        /// Returns true if recipient exists otherwise false
        /// </returns>
        bool IsRecipientExist(int userId, long newsletterId);

        /// <summary>
        /// Gets the recipients.
        /// </summary>
        /// <param name="newsletterId">The newsletter identifier.</param>
        /// <returns>
        /// Returns external recipient userids
        /// </returns>
        ICollection<int> GetExternalRecipients(long newsletterId);

        /// <summary>
        /// Deletes the external recipients.
        /// </summary>
        /// <param name="newsletterId">The newsletter identifier.</param>
        /// <param name="userIds">The user ids.</param>
        void DeleteExternalRecipients(long newsletterId, ICollection<int> userIds);

        /// <summary>
        /// Gets the external recipient email addresses.
        /// </summary>
        /// <param name="newsletterId">The newsletter identifier.</param>
        /// <returns>
        /// Returns email addresses of recipient
        /// </returns>
        ICollection<string> GetExternalRecipientEmailAddresses(long newsletterId);

        /// <summary>
        /// Gets the recipient count.
        /// </summary>
        /// <param name="newsletterId">The newsletter identifier.</param>
        /// <returns>Returns count of recipients</returns>
        int GetRecipientCount(long newsletterId);

        /// <summary>
        /// Deletes the news letter by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteByUserId(ICollection<int> userIds);

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Deletes the department by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteDepartmentByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Deletes the dossier by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteDossierByUserId(ICollection<int> userIds);

        /// <summary>
        /// Deletes the department by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteDepartmentByUserId(ICollection<int> userIds);

        /// <summary>
        /// Gets the newsletter recipients details.
        /// </summary>
        /// <param name="newsletterId">The newsletter identifier.</param>
        /// <returns>
        ///  Returns the details.
        /// </returns>
        DataSet GetNewsletterRecipientsDetails(long newsletterId);

        /// <summary>
        /// Gets the newsletter recipient details.
        /// </summary>
        /// <param name="newsletterId">The newsletter identifier.</param>
        /// <returns>
        /// Returns newsletter recipient details.
        /// </returns>
        ICollection<NewsletterRecipientDTO> GetNewsletterRecipientDetails(long newsletterId);

        /// <summary>
        /// Removes the newsletter recipients data.
        /// </summary>
        /// <param name="newsletterId">The newsletter identifier.</param>
        void RemoveNewsletterRecipientsData(long newsletterId);

        /// <summary>
        /// Saves the newsletter recipients details.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <param name="newsletterId">The newsletter identifier.</param>
        /// <param name="addedFrom">The added from.</param>
        void SaveNewsletterRecipientsDetails(ICollection<int> userIds, long newsletterId, string addedFrom);

        #endregion
    }
}