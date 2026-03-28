using System.Collections.Generic;

namespace LI.Data.Repository.Dossier
{
    /// <summary>
    /// Interface for newsletter recipient dept repository
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Dept")]
    public interface INewsletterRecipientDeptRepository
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
        /// Gets the newsletter recipient departments.
        /// </summary>
        /// <param name="newsletterId">The newsletter identifier.</param>
        /// <returns>
        /// Returns newsletter recipient departments.
        /// </returns>
        ICollection<string> GetNewsletterRecipientDepartments(long newsletterId);

        /// <summary>
        /// Removes the newsletter recipient department data.
        /// </summary>
        /// <param name="newsletterId">The newsletter identifier.</param>
        void RemoveNewsletterRecipientDepartmentData(long newsletterId);

        /// <summary>
        /// Gets the shared department user ids.
        /// </summary>
        /// <param name="sharedDepartments">The shared departments.</param>
        /// <param name="newsletterId">The newsletter identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns user ids.
        /// </returns>
        ICollection<int> GetSharedDepartmentUserIds(ICollection<string> sharedDepartments, long newsletterId, int userId, int companyId);

        /// <summary>
        /// Saves the department newsletter recipients.
        /// </summary>
        /// <param name="departments">The departments.</param>
        /// <param name="newsletterId">The newsletter identifier.</param>
        void SaveDepartmentNewsletterRecipients(ICollection<string> departments, long newsletterId);

        #endregion

    }
}
