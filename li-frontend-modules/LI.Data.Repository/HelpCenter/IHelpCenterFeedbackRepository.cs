using LI.Data.Entity;
using System.Collections.Generic;
using System.Data;


namespace LI.Data.Repository.HelpCenter
{
    /// <summary>
    /// Interface for the help center feedback repository
    /// </summary>
    public interface IHelpCenterFeedbackRepository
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
        /// Saves the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Save feedback.
        /// </returns>
        long Save(HelpCenterFeedback request);


        /// <summary>
        /// Gets the feedback.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="feedbackId">The feedback identifier.</param>
        /// <param name="isHappy">if set to <c>true</c> [is happy].</param>
        /// <param name="sortOrder">The sort order.</param>
        /// <param name="startRow">The start row.</param>
        /// <param name="endRow">The end row.</param>
        /// <returns>
        /// Returns feedback of users.
        /// </returns>
        DataSet GetFeedback(int? companyId, long? feedbackId, bool? isHappy, string sortOrder, long startRow, long endRow);

        /// <summary>
        /// Deletes the by user identifier.
        /// </summary>
        /// <param name="userIds">
        /// The user ids.
        /// </param>
        void DeleteByUserId(ICollection<int> userIds);

        #endregion

    }
}
