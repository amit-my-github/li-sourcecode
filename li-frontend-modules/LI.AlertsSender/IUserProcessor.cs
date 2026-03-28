using System.Collections.Generic;

namespace LI.AlertsSender
{
    /// <summary>
    /// Interface for the user processor.
    /// </summary>
    public interface IUserProcessor
    {
        #region Methods

        /// <summary>
        /// Processes the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="alertIds">The alert ids.</param>
        void Process(int userId, List<int> alertIds);

        #endregion
    }
}