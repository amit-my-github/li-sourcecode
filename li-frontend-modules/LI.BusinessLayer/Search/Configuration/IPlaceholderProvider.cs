using System.Collections.Generic;

namespace LI.BusinessLayer.Search.Configuration
{
    /// <summary>
    /// Interface for the placeholder provider.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IPlaceholderProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the placeholder.
        /// </summary>
        /// <param name="files">The files.</param>
        /// <returns>Returns placeholders</returns>
        IDictionary<string, string> GetPlaceholder(ICollection<string> files);

        #endregion
    }
}
