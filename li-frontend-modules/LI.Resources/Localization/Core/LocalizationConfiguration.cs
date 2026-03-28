using System.Globalization;

namespace LI.Resources.Localization.Core
{
    /// <summary>
    /// Localization configuration class
    /// </summary>
    public static class LocalizationConfiguration
    {
        #region Properties

        /// <summary>
        /// Gets or sets the base directory.
        /// </summary>
        /// <value>
        /// The base directory.
        /// </value>
        public static string BaseDirectory { get; set; }

        /// <summary>
        /// Gets or sets the default culture.
        /// </summary>
        /// <value>
        /// The default culture.
        /// </value>
        public static CultureInfo DefaultCulture { get; set; } = CultureInfo.CreateSpecificCulture("nl-NL");

        #endregion
    }
}
