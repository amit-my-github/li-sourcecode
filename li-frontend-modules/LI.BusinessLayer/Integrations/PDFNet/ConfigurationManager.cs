using pdftron;
using System.Diagnostics.CodeAnalysis;

namespace LI.BusinessLayer.Integrations.PDFNet
{
    /// <summary>
    /// Configuration manager class
    /// </summary>
    [ExcludeFromCodeCoverage]
    public static class ConfigurationManager
    {
        #region Member variables

        /// <summary>
        /// The loader
        /// </summary>
#pragma warning disable S4487 // Unread "private" fields should be removed
        [SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields")]
        private static PDFNetLoader _loader;
#pragma warning restore S4487 // Unread "private" fields should be removed

        /// <summary>
        /// The is license configured
        /// </summary>
        private static bool _isLicenseConfigured;

        #endregion

        #region Methods

        /// <summary>
        /// Initializes this instance.
        /// </summary>
        public static void Initialize()
        {
            _loader = PDFNetLoader.Instance();
        }

        /// <summary>
        /// Configures the license.
        /// </summary>
        /// <param name="license">The license.</param>
        public static void ConfigureLicense(string license)
        {
            if (_isLicenseConfigured)
            {
                return;
            }
            pdftron.PDFNet.Initialize(license);
            _isLicenseConfigured = true;
        }

        #endregion
    }
}
