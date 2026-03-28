using System.Collections.Generic;

namespace LI.Web.Core.Logging
{
    /// <summary>
    /// Interface for the visited source.
    /// </summary>
    public interface IVisitedSource
    {
        #region Methods

        /// <summary>
        /// Logs the usage for visited source.
        /// </summary>
        /// <param name="sources">The sources.</param>
        void LogUsageForVisitedSource(ICollection<string> sources);

        #endregion
    }
}