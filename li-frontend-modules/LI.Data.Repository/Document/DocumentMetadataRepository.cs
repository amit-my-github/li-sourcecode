using LI.Data.Framework;
using System;
using System.Data;
using System.Globalization;
using System.Text;

namespace LI.Data.Repository.Document
{
    /// <summary>
    /// Document metadata repository class
    /// </summary>
    /// <seealso cref="RepositoryBase" />
    /// <seealso cref="IDocumentMetadataRepository" />
    public class DocumentMetadataRepository : RepositoryBase, IDocumentMetadataRepository
    {
        #region Methods

        /// <summary>
        /// Gets the deleted documents.
        /// </summary>
        /// <param name="fromDate">From date.</param>
        /// <param name="toDate">To date.</param>
        /// <param name="startRow">The start row.</param>
        /// <param name="endRow">The end row.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        public DataSet GetDeletedDocuments(DateTime fromDate, DateTime toDate, int startRow, int endRow)
        {
            const string whereCondition = " WHERE DeletionDate BETWEEN @FromDate AND @ToDate";

            var sqlQuery = new StringBuilder();

            sqlQuery.Append("SELECT COUNT(DocumentMetadata.DocumentId) AS TotalCount FROM DocumentMetadata WITH (NOLOCK) ");
            sqlQuery.Append(whereCondition);

            if (endRow > 0)
            {
                sqlQuery.AppendLine("; WITH DeletedContent AS (");
                sqlQuery.Append("SELECT DocumentMetadata.DocumentId, ROW_NUMBER() OVER (ORDER BY DocumentMetadata.DeletionDate desc) as RowNumber FROM DocumentMetadata WITH (NOLOCK)");
                sqlQuery.Append(whereCondition);
                sqlQuery.Append(")");
                sqlQuery.AppendLine(string.Format(CultureInfo.InvariantCulture, " SELECT DocumentId from DeletedContent WHERE RowNumber BETWEEN {0} AND {1}", startRow, endRow));
            }

            using (var db = new DatabaseHelper(ConnectionString))
            {
                db.AddParameter("@FromDate", fromDate);
                db.AddParameter("@ToDate", toDate);
                return db.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        #endregion
    }
}
