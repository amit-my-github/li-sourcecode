using System.Collections.Generic;

namespace FirstLogOnDateUpdaterTool
{
    /// <summary>
    /// Interface for the application usage log provider./// 
    /// </summary>
    public interface IApplicationUsageLogProvider
    {
        #region Methods

        /// <summary>
        /// Provides the specified user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <returns>
        /// Returns users first logon details.
        /// </returns>
        ICollection<UserFirstLogOnDetails> Provide(ICollection<int> userIds);

        #endregion
    }
}
