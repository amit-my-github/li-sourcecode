using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System;
using System.Collections.Generic;
using System.Data;

namespace LI.Data.Repository.Awareness
{
    /// <summary>
    /// Interface for the awareness sent repository.
    /// </summary>
    public interface IAwarenessSentRepository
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
        /// Updates the view identifier.
        /// </summary>
        /// <param name="awarenessSent">The awareness sent.</param>
        void Add(AwarenessSent awarenessSent);

        /// <summary>
        /// Gets the users.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <param name="alertIds">The alert ids.</param>
        /// <returns>
        /// Returns those users which are eligible for receiving mails
        /// </returns>
        ICollection<int> GetUsers(ICollection<int> userIds, ICollection<int> alertIds);
        
        /// <summary>
        /// Updates the specified view identifier.
        /// </summary>
        /// <param name="viewId">The view identifier.</param>
        void Update(string viewId);

        /// <summary>
        /// Gets the latest view identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns latest view id
        /// </returns>
        AwarenessSentDTO GetLatestViewId(int userId, int alertId);

        /// <summary>
        /// Gets the latest alerts sent.
        /// </summary>
        /// <param name="awarenessId">The awareness identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="startRow">The start row.</param>
        /// <param name="endRow">The end row.</param>
        /// <returns>
        /// Returns latest alert sent details
        /// </returns>
        DataSet GetAwarenessSentDetails(int awarenessId, int userId, int startRow, int endRow);

        /// <summary>
        /// Gets the awareness sent.
        /// </summary>
        /// <param name="viewId">The view identifier.</param>
        /// <returns>
        /// Returns awareness sent details
        /// </returns>
        DateTime? GetAwarenessSent(string viewId);

        /// <summary>
        /// Gets the awareness last sent date.
        /// </summary>
        /// <param name="awarenessIds">The awareness ids.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns list of the awareness last sent date.
        /// </returns>
        DataSet GetAwarenessLastSentDate(ICollection<int> awarenessIds, int userId);
        
        /// <summary>
        /// Gets the unsent view identifier of alert.
        /// </summary>
        /// <param name="awarenessSent">The awareness sent.</param>
        /// <returns>
        /// Returns unsent view identifier.
        /// </returns>
        string GetUnsentViewIdOfAlert(AwarenessSentDTO awarenessSent);

        /// <summary>
        /// Gets the unsent view ids.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns unsent view identifier.
        /// </returns>
        ICollection<string> GetUnsentViewIds(AwarenessSentLookupRequest request);

        /// <summary>
        /// Gets the unsent alerts.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <param name="alertIds">The alert ids.</param>
        /// <returns>
        /// Returns unsent alert information
        /// </returns>
        ICollection<AwarenessSent> GetUnsentAlerts(ICollection<int> userIds, ICollection<int> alertIds);

        /// <summary>
        /// Updates the time sent of awareness.
        /// </summary>
        /// <param name="viewId">The view identifier.</param>
        /// <param name="sendDate">The send date.</param>
        void UpdateTimeSentOfAwareness(string viewId, DateTime sendDate);

        /// <summary>
        /// Removes the awareness sent by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        void RemoveAwarenessSentByUserId(int userId);
        
        /// <summary>
        /// Removes the awareness sent by view ids.
        /// </summary>
        /// <param name="viewIds">The view ids.</param>
        void RemoveAwarenessSentByViewIds(ICollection<string> viewIds);

        /// <summary>
        /// Removes the awareness sent by user ids.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void RemoveAwarenessSentByUserIds(ICollection<int> userIds);
      
        /// <summary>
        /// Cleans up record.
        /// </summary>
        /// <param name="cleanupRecordsTillDateTime">The cleanup records till date time.</param>
        void CleanUpRecord(DateTime cleanupRecordsTillDateTime);

        #endregion
    }
}