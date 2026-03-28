using System.Collections.Generic;

namespace LI.ServiceProxy.Content
{
    /// <summary>
    /// Interface for the web content service proxy.
    /// </summary>
    public interface IWebContentServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the web content by keys.
        /// </summary>
        /// <param name="keys">The keys.</param>
        /// <returns>
        /// Returns content list
        /// </returns>
        Dictionary<string, string> GetWebContentByKeys(List<string> keys);

        /// <summary>
        /// Gets the web content by key.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <returns>
        /// Returns content
        /// </returns>
        string GetWebContentByKey(string key);

        /// <summary>
        /// Gets the content of the reset password page.
        /// </summary>
        /// <returns>
        /// Returns reset password content list
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        Dictionary<string, string> GetResetPasswordPageContent();

        #endregion
    }
}
