using System;
using System.Data;

namespace LI.Data.Repository.Document
{
    /// <summary>
    /// Interface for the i document metadata repository.
    /// </summary>
    public interface IDocumentMetadataRepository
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
        /// Gets the deleted documents.
        /// </summary>
        /// <param name="fromDate">From date.</param>
        /// <param name="toDate">To date.</param>
        /// <param name="startRow">The start row.</param>
        /// <param name="endRow">The end row.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        DataSet GetDeletedDocuments(DateTime fromDate, DateTime toDate, int startRow, int endRow);

        #endregion
    }
}