using System.Collections.Generic;

namespace FixSearchSuggestionLogTool.Support
{
    /// <summary>
    /// Interface for the application usage log provider.
    /// </summary>
    public interface IApplicationUsageLogProvider
    {
        #region Methods

        /// <summary>
        /// Provides the specified category.
        /// </summary>
        /// <param name="category">The category.</param>
        /// <returns>Returns usage log identifiers based on the category</returns>
        ICollection<string> Provide(string category);

        #endregion
    }
}