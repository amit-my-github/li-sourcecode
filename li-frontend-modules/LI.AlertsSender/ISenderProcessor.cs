using System.Collections.Generic;

namespace LI.AlertsSender
{
    /// <summary>
    /// Interface for the sender processor.
    /// </summary>
    public interface ISenderProcessor
    {
        #region Methods

        /// <summary>
        /// Initiates the process.
        /// </summary>
        /// <param name="alertIds">The alert ids.</param>
        /// <param name="userIds">The user ids.</param>
        void InitiateProcess(List<int> alertIds, List<int> userIds);

        #endregion
    }
}