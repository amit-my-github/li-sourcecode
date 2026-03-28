using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Text;


namespace LI.Data.Repository.HelpCenter
{
    /// <summary>
    /// Help center feedback repository class
    /// </summary>

    public class HelpCenterFeedbackRepository : RepositoryBase, IHelpCenterFeedbackRepository
    {
        #region Methods

        /// <summary>
        /// Saves the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the value of save function
        /// </returns>
        public long Save(HelpCenterFeedback request)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                request.DateAdded = DateTime.Now;
                ctx.HelpCenterFeedbacks.Add(request);
                ctx.SaveChanges();
                
            }
            return request.Id;
        }


        /// <summary>
        /// Gets the feedback.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="feedbackId">The feedback identifier.</param>
        /// <param name="isHappy">The is happy.</param>
        /// <param name="sortOrder">The sort order.</param>
        /// <param name="startRow">The start row.</param>
        /// <param name="endRow">The end row.</param>
        /// <returns>
        /// Returns collection of feedback.
        /// </returns>
        public DataSet GetFeedback(int? companyId, long? feedbackId, bool? isHappy, string sortOrder, long startRow, long endRow)
        {
            var sqlQuery = new StringBuilder();
            var orderByStatement = string.Format(CultureInfo.InvariantCulture, " ORDER BY {0} ", sortOrder);
            sqlQuery.Append("WITH Feedback AS (")
                .Append("SELECT HelpCenterFeedback.Id, HelpCenterFeedback.DateAdded, AppUser.Email, HelpCenterFeedback.IsHappy, AppUser.FullName as UserFullName, Company.Name as CompanyName, HelpCenterTopic.Title as TopicTitle, HelpCenterSubtopic.Title as SubtopicTitle, HelpCenterFeedback.FeedbackText,")
                .Append($" ROW_NUMBER() OVER ({orderByStatement}) AS RowNumber ")
                .Append(FeedbackBaseQuery)
                .Append(" {0} ")
                .Append(")");

            sqlQuery.AppendLine(string.Format(CultureInfo.InvariantCulture, "SELECT Id, DateAdded, Email, IsHappy, UserFullName, CompanyName, TopicTitle, SubtopicTitle, FeedbackText FROM Feedback WHERE RowNumber BETWEEN {0} AND {1}", startRow, endRow));

            sqlQuery.AppendLine("SELECT COUNT(HelpCenterFeedback.Id) AS TotalCount ")
                .Append(FeedbackBaseQuery)
                .Append(" {0} ");

            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var whereConditions = new List<string>();
                if (companyId.HasValue || feedbackId.HasValue || isHappy.HasValue)
                {   
                    if (companyId.HasValue)
                    {
                        whereConditions.Add("Company.CompID = @CompID");
                        objDb.AddParameter("@CompID", companyId.Value);
                    }
                    if (feedbackId.HasValue)
                    {
                        whereConditions.Add("HelpCenterFeedback.Id = @FeedbackId");
                        objDb.AddParameter("@FeedbackId", feedbackId.Value);
                    }
                    if (isHappy.HasValue)
                    {
                        whereConditions.Add("HelpCenterFeedback.IsHappy = @IsHappy");
                        objDb.AddParameter("@IsHappy", isHappy.Value);
                    }
                }
                var mainSqlQuery = string.Format(CultureInfo.InvariantCulture, sqlQuery.ToString(), whereConditions.HasItem() ? string.Concat(" WHERE ", string.Join(" AND ", whereConditions)) : string.Empty);
                return objDb.ExecuteDataSet(mainSqlQuery);
            }
        }

        /// <summary>
        /// Deletes the by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteByUserId(ICollection<int> userIds)
        {
            const string sqlQueryToRemoveFeedbackOfUsers = "DELETE FROM HelpCenterFeedback where UserId IN ({0})";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)userIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQueryToRemoveFeedbackOfUsers, param));
            }
        }
        
        /// <summary>Gets the feedback base query.</summary>
        /// <value>The feedback base query.</value>
        private static string FeedbackBaseQuery
        {
            get
            {
                var feedbackBaseQuery = new StringBuilder();
                feedbackBaseQuery.Append(" FROM HelpCenterFeedback ")
                    .Append(" INNER JOIN Appuser ON Appuser.UserID = HelpCenterFeedback.UserId AND Appuser.MarkDeleted = 'N'")
                    .Append(" INNER JOIN Company ON Company.CompID = Appuser.CompID AND Company.MarkDeleted = 'N'")
                    .Append(" INNER JOIN HelpCenterSubtopic ON HelpCenterFeedback.HelpCenterSubtopicId = HelpCenterSubtopic.Id ")
                    .Append(" INNER JOIN HelpCenterTopic ON HelpCenterTopic.Id = HelpCenterSubtopic.TopicId ");
                return feedbackBaseQuery.ToString();
            }
        }

        #endregion
    }
}
