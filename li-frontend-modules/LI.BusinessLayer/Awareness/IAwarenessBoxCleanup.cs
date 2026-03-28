using System.Net;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Interface for the awareness box cleanup.
    /// </summary>
    public interface IAwarenessBoxCleanup : IBusinessBase
    {
       #region Methods

        /// <summary>
        /// Clean unsent documents entries from awarenessbox based on user id.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns HTTP status code
        /// </returns>
        HttpStatusCode RemoveByUserId(int userId);

        /// <summary>
        /// Clean unsent documents entries from awarenessbox based on alertId and source.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="source">The source.</param>
        /// <returns>
        /// Returns HTTP status code
        /// </returns>
        HttpStatusCode RemoveByAlertId(int alertId, int? userId, string source);
        
        #endregion
    }
}