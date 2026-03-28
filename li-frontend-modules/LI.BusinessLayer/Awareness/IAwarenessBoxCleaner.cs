using System;
using System.Net;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Interface for the awareness box cleaner.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IAwarenessBoxCleaner : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Deletes the awareness box.
        /// </summary>
        /// <param name="cleanupDocumentsTillDateTime">The cleanup documents till date time.</param>
        /// <returns>
        /// Return http status code
        /// </returns>
        HttpStatusCode Delete(DateTime cleanupDocumentsTillDateTime);

        /// <summary>
        /// Commits the awareness box result.
        /// </summary>
        void Commit();

        /// <summary>
        /// Gets the document count.
        /// </summary>
        /// <param name="cleanupDocumentsTillDateTime">The cleanup documents till date time.</param>
        /// <returns>
        /// Returns count
        /// </returns>
        int GetDocumentCount(DateTime cleanupDocumentsTillDateTime);

        /// <summary>
        /// Sends the report mail.
        /// </summary>
        /// <param name="documentToMoveCount">The document to move count.</param>
        /// <param name="status">The status.</param>
        /// <returns>
        /// Returns true if success; otherwise false.
        /// </returns>
        bool SendReportMail(int documentToMoveCount, bool status);

        #endregion
    }
}
