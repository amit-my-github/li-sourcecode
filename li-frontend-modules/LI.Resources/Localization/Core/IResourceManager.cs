using System.Globalization;

namespace LI.Resources.Localization.Core
{
    /// <summary>
    /// Interface for the resource manager.
    /// </summary>
    public interface IResourceManager
    {
        #region Properties
        
        /// <summary>
        /// Gets or sets the file name suffix.
        /// </summary>
        /// <value>
        /// The file name suffix.
        /// </value>
        string FileNameSuffix { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the resource.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <param name="cultureInfo">The culture information.</param>
        /// <returns>
        /// Returns resource
        /// </returns>
        string GetResource(string key, CultureInfo cultureInfo);

        /// <summary>
        /// Clears this instance.
        /// </summary>
        void Clear();

        #endregion
    }
}
