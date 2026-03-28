using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;

namespace LI.Data.Repository.Awareness
{
    /// <summary>
    /// Awareness sent repository class
    /// </summary>
    public class AwarenessSentRepository : RepositoryBase, IAwarenessSentRepository
    {

        /// <summary>
        /// Updates the view identifier.
        /// </summary>
        /// <param name="awarenessSent">The awareness sent.</param>
        public void Add(AwarenessSent awarenessSent)
        {
            if (awarenessSent != null)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    awarenessSent.DateCreated = DateTime.Now;
                    ctx.AwarenessSents.Add(awarenessSent);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the users.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <param name="alertIds">The alert ids.</param>
        /// <returns>
        /// Returns those users which are eligible for receiving mails
        /// </returns>
        public ICollection<int> GetUsers(ICollection<int> userIds, ICollection<int> alertIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                if (userIds.HasItem() && alertIds.HasItem())
                {
                    return ctx.AwarenessSents.Where(x => x.TimeSent.Equals(null) && (userIds.Contains(x.UserId) || alertIds.Contains(x.AlertId))).Select(x => x.UserId).Distinct().ToList();
                }
                if (userIds.HasItem())
                {
                    return ctx.AwarenessSents.Where(x => x.TimeSent.Equals(null) && userIds.Contains(x.UserId)).Select(x => x.UserId).Distinct().ToList();
                }
                return alertIds.HasItem() ? ctx.AwarenessSents.Where(x => x.TimeSent.Equals(null) && alertIds.Contains(x.AlertId)).Select(x => x.UserId).Distinct().ToList() : ctx.AwarenessSents.Where(x => x.TimeSent.Equals(null)).Select(x => x.UserId).Distinct().ToList();
            }
        }

        /// <summary>
        /// Updates the specified view identifier.
        /// </summary>
        /// <param name="viewId">The view identifier.</param>
        public void Update(string viewId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var awarenessSentItem = ctx.AwarenessSents.Where(x => x.ViewId == viewId).Select(x => x).FirstOrDefault();
                if (awarenessSentItem == null) return;
                awarenessSentItem.TimeSent = DateTime.Now;
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Gets the latest view identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns latest view identifier
        /// </returns>
        public AwarenessSentDTO GetLatestViewId(int userId, int alertId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AwarenessSents.Where(item => item.UserId == userId && item.AlertId == alertId && item.TimeSent.HasValue).OrderByDescending(item => item.TimeSent).Select(item => new AwarenessSentDTO { ViewId = item.ViewId, TimeSent = item.TimeSent }).FirstOrDefault();
            }
        }
        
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
        public DataSet GetAwarenessSentDetails(int awarenessId, int userId, int startRow, int endRow)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("WITH Awareness AS (SELECT AlertId As AwarenessId,ViewId,TimeSent,ROW_NUMBER() OVER(PARTITION BY AlertId ORDER BY TimeSent DESC) AS MostRecent FROM AwarenessSent WHERE TimeSent IS NOT NULL AND UserId=@UserId AND AlertId=@AwarenessId) ");
            sqlQuery.Append("SELECT Awareness.ViewId,Awareness.TimeSent FROM Awareness WHERE MostRecent BETWEEN @StartRow AND @EndRow ;");
            sqlQuery.Append("SELECT COUNT(AlertId) AS TotalCount FROM AwarenessSent WHERE TimeSent IS NOT NULL AND UserId=@UserId AND AlertId=@AwarenessId GROUP BY AlertId");
            DataSet alertsSent;
            using (var db = new DatabaseHelper(ConnectionString))
            {
                db.AddParameter("@UserID", userId);
                db.AddParameter("@AwarenessId", awarenessId);
                db.AddParameter("@StartRow", startRow);
                db.AddParameter("@EndRow", endRow);
                alertsSent = db.ExecuteDataSet(sqlQuery.ToString());
            }
            return alertsSent;
        }


        /// <summary>
        /// Gets the awareness sent.
        /// </summary>
        /// <param name="viewId">The view identifier.</param>
        /// <returns>
        /// Returns awareness sent details
        /// </returns>
        public DateTime? GetAwarenessSent(string viewId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AwarenessSents.Where(x => x.ViewId.Equals(viewId)).Select(x => x.TimeSent).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the awareness last sent date.
        /// </summary>
        /// <param name="awarenessIds">The awareness ids.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns list of the awareness last sent date.
        /// </returns>
        public DataSet GetAwarenessLastSentDate(ICollection<int> awarenessIds, int userId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("WITH Awareness AS (SELECT AlertId As AwarenessId,ViewId,TimeSent,ROW_NUMBER() OVER(PARTITION BY AlertId ORDER BY TimeSent DESC) AS MostRecent FROM AwarenessSent where TimeSent is not null AND (UserId=@UserId AND (AlertId IN ({0})))) ");
            sqlQuery.Append("SELECT Awareness.AwarenessId,Awareness.ViewId,Awareness.TimeSent FROM Awareness WHERE Awareness.MostRecent = 1");
            using (var db = new DatabaseHelper(ConnectionString))
            {
                db.AddParameter("@UserID", userId);
                var ids = db.AddParameters("a", awarenessIds.ToList());
                return db.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, sqlQuery.ToString(), ids));
            }
        }
        
        /// <summary>
        /// Gets the unsent view identifier of alert.
        /// </summary>
        /// <param name="awarenessSent">The awareness sent.</param>
        /// <returns>
        /// Returns unsent view identifier.
        /// </returns>
        public string GetUnsentViewIdOfAlert(AwarenessSentDTO awarenessSent)
        {
            var viewId = string.Empty;
            if (awarenessSent != null)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var query = ctx.AwarenessSents.Where(x => x.AlertId == awarenessSent.AlertId && x.UserId == awarenessSent.UserId && x.TimeSent.Equals(null));
                    if (!string.IsNullOrWhiteSpace(awarenessSent.Source))
                    {
                        query = query.Where(x => x.Source.Equals(awarenessSent.Source));
                    }
                    else if (awarenessSent.IsBookshelfAndDossierAlert)
                    {
                        query = query.Where(x => x.Source == null);
                    }
                    viewId = query.OrderByDescending(x => x.Id).Select(x => x.ViewId).FirstOrDefault();
                } 
            }
            return viewId;
        }

        /// <summary>
        /// Gets the unsent view ids.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns unsent view identifier.
        /// </returns>
        public ICollection<string> GetUnsentViewIds(AwarenessSentLookupRequest request)
        {
            var viewIds = new List<string>();
            if (request != null)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var query = ctx.AwarenessSents.Where(x => x.TimeSent.Equals(null));
                    if (request.AlertId.HasValue && request.AlertId.Value > 0)
                    {
                        query = query.Where(x => x.AlertId == request.AlertId.Value);
                    }
                    if (request.UserId.HasValue && request.UserId.Value > 0)
                    {
                        query = query.Where(x => x.UserId == request.UserId.Value);
                    }
                    if (request.Sources != null && request.Sources.Count > 0)
                    {
                        query = query.Where(x => request.Sources.Contains(x.Source));
                    }
                    else if (request.IsBookshelfDossierAlert)
                    {
                        query = query.Where(x => x.Source == null);
                    }
                    viewIds.AddRange(query.Select(x => x.ViewId).ToList());
                } 
            }
            return viewIds;
        }
        
        /// <summary>
        /// Gets the unsent alerts.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <param name="alertIds">The alert ids.</param>
        /// <returns>
        /// Returns unsent alert information
        /// </returns>
        public ICollection<AwarenessSent> GetUnsentAlerts(ICollection<int> userIds, ICollection<int> alertIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var query = ctx.AwarenessSents.Where(x => x.TimeSent.Equals(null));
                if (alertIds.HasItem())
                {
                    query = query.Where(x => alertIds.Contains(x.AlertId));
                }
                if (userIds.HasItem())
                {
                    query = query.Where(x => userIds.Contains(x.UserId));
                }
                return query.Select(x => x).Distinct().ToList();
            }
        }

        /// <summary>
        /// Updates the time sent of awareness.
        /// </summary>
        /// <param name="viewId">The view identifier.</param>
        /// <param name="sendDate">The send date.</param>
        public void UpdateTimeSentOfAwareness(string viewId, DateTime sendDate)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var awarenessSent = ctx.AwarenessSents.FirstOrDefault(x => x.ViewId.Equals(viewId) && x.TimeSent.Equals(null));
                if (awarenessSent != null)
                {
                    awarenessSent.TimeSent = sendDate;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Removes the awareness sent by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        public void RemoveAwarenessSentByUserId(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var awarenessItemsToRemove = ctx.AwarenessSents.Where(x => x.UserId == userId && x.TimeSent.Equals(null)).ToList();
                if (awarenessItemsToRemove.Count > 0)
                {
                    ctx.AwarenessSents.RemoveRange(awarenessItemsToRemove);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Removes the awareness sent by user identifier.
        /// </summary>
        /// <param name="viewIds">The view ids.</param>
        public void RemoveAwarenessSentByViewIds(ICollection<string> viewIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var awarenessItemsToRemove = ctx.AwarenessSents.Where(x => viewIds.Contains(x.ViewId)).ToList();
                if (awarenessItemsToRemove.Count > 0)
                {
                    ctx.AwarenessSents.RemoveRange(awarenessItemsToRemove);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Removes the awareness sent by user ids.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void RemoveAwarenessSentByUserIds(ICollection<int> userIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var awarenessItemsToRemove = ctx.AwarenessSents.Where(x => userIds.Contains(x.UserId)).ToList();
                if (awarenessItemsToRemove.Count > 0)
                {
                    ctx.AwarenessSents.RemoveRange(awarenessItemsToRemove);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Cleans up record.
        /// </summary>
        /// <param name="cleanupRecordsTillDateTime">The cleanup records till date time.</param>
        public void CleanUpRecord(DateTime cleanupRecordsTillDateTime)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var data = ctx.AwarenessSents.Where(x => x.DateCreated <= cleanupRecordsTillDateTime).Select(x => x).ToList();
                if (data.Count > 0)
                {
                    ctx.AwarenessSents.RemoveRange(data);
                    ctx.SaveChanges();
                }
            }
        }

    }
}