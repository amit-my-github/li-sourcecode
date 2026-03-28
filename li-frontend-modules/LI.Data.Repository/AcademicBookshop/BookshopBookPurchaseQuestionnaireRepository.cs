using LI.Data.Entity;
using LI.Data.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Text;

namespace LI.Data.Repository.AcademicBookshop
{
    /// <summary>
    /// Bookshop book purchase questionnaire repository class
    /// </summary>
    public class BookshopBookPurchaseQuestionnaireRepository : RepositoryBase, IBookshopBookPurchaseQuestionnaireRepository
    {
        #region Methods

        /// <summary>
        /// Saves the specified bookshop book purchase questionnaires.
        /// </summary>
        /// <param name="bookshopBookPurchaseQuestionnaires">The bookshop book purchase questionnaires.</param>
        public void Save(ICollection<BookshopBookPurchaseQuestionnaire> bookshopBookPurchaseQuestionnaires)
        {
            if (bookshopBookPurchaseQuestionnaires != null && bookshopBookPurchaseQuestionnaires.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    ctx.BookshopBookPurchaseQuestionnaires.AddRange(bookshopBookPurchaseQuestionnaires);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Deletes the by user ids.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteByUserIds(ICollection<int> userIds)
        {
            if (userIds != null && userIds.Count > 0)
            {
                const string sqlQuery = "DELETE FROM BookshopBookPurchaseQuestionnaire WHERE UserId IN ({0})";
                using (var db = new DatabaseHelper(ConnectionString))
                {
                    var param = db.AddParameters("c", userIds);
                    db.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
                }
            }
        }

        /// <summary>
        /// Gets the bookshop teacher questionnaire details.
        /// </summary>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        /// <param name="startOffset">The start offset.</param>
        /// <param name="endOffset">The end offset.</param>
        /// <returns>
        /// Returns bookshop teacher questionnaire details
        /// </returns>
        public DataSet GetBookshopTeacherQuestionnaireDetails(DateTime startDate, DateTime endDate, int startOffset, int endOffset)
        {
            var sqlQuery = new StringBuilder();
            var countQuery = new StringBuilder();
            sqlQuery.Append("SELECT BPQ.* FROM ( ");
            sqlQuery.Append("SELECT AU.UserId, AU.FullName, AU.Email AS EmailAddress, C.Name AS CompanyName, BBPQ.QuestionCode, BBPQ.Answer, BBPQ.ProductId, BBPQ.ProductName, BBPQ.Publisher, BBPQ.DateAdded, ");
            sqlQuery.Append("ROW_NUMBER() OVER(ORDER BY BBPQ.DateAdded DESC) AS RowNum FROM BookshopBookPurchaseQuestionnaire BBPQ ");
            sqlQuery.Append("LEFT OUTER JOIN AppUser AS AU ON AU.UserID=BBPQ.UserId LEFT OUTER JOIN Company AS C ON C.CompID=AU.CompID ");
            sqlQuery.Append("WHERE CAST(CONVERT(VARCHAR(10), BBPQ.DateAdded, 101) AS DATETIME) >= @StartDate AND CAST(CONVERT(VARCHAR(10), BBPQ.DateAdded, 101) AS DATETIME) <= @EndDate ) AS BPQ  ");
            if (endOffset != 0)
            {
                sqlQuery.Append("WHERE BPQ.RowNum BETWEEN  " + startOffset.ToString(CultureInfo.InvariantCulture) + " AND " + endOffset.ToString(CultureInfo.InvariantCulture));
            }
            else
            {
                sqlQuery.Append("ORDER BY DateAdded DESC");
            }
            countQuery.Append("SELECT COUNT(*) AS TotalRows FROM BookshopBookPurchaseQuestionnaire ");
            countQuery.Append("WHERE CAST(CONVERT(VARCHAR(10), DateAdded, 101) AS DATETIME) >= @StartDate AND CAST(CONVERT(VARCHAR(10), DateAdded, 101) AS DATETIME) <= @EndDate ");
            var questionnaireData = GetData(startDate, endDate, sqlQuery);
            var totalCount = GetData(startDate, endDate, countQuery);
            var dsFinal = new DataSet
            {
                Locale = CultureInfo.InvariantCulture
            };
            if (questionnaireData != null && questionnaireData.Tables.Count > 0)
            {
                questionnaireData.Tables[0].TableName = "BookshopQuestionnaire";
                dsFinal.Tables.Add(questionnaireData.Tables[0].Copy());
            }
            if (totalCount != null && totalCount.Tables.Count > 0)
            {
                totalCount.Tables[0].TableName = "TotalCount";
                dsFinal.Tables.Add(totalCount.Tables[0].Copy());
            }
            return dsFinal;
        }

        /// <summary>
        /// Gets the data.
        /// </summary>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        /// <param name="sqlQuery">The SQL query.</param>
        /// <returns>
        /// Returns data
        /// </returns>
        private DataSet GetData(DateTime startDate, DateTime endDate, StringBuilder sqlQuery)
        {
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@StartDate", startDate);
                objDb.AddParameter("@EndDate", endDate);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        #endregion
    }
}
