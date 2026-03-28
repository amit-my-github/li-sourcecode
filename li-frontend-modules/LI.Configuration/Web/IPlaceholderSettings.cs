using System.Collections.Generic;

namespace LI.Configuration.Web
{
    /// <summary>
    /// Interface for the placeholder settings.
    /// </summary>
    public interface IPlaceholderSettings
    {
        #region Properties

        /// <summary>
        /// Gets or sets the files.
        /// </summary>
        /// <value>
        /// The files.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        Dictionary<int, string> Files { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Reads the placeholder settings.
        /// </summary>
        void ReadPlaceholderSettings();

        #endregion
    }
}
