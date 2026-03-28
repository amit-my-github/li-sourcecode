using iText.Licensing.Base;
using System;
using System.IO;
using iText.Html2pdf;
using iText.Html2pdf.Resolver.Font;
using iText.StyledXmlParser.Css.Media;

namespace LI.BusinessLayer.Integrations.Itext
{
    /// <summary>
    /// Itext configuration manager class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Itext")]
    public static class ItextConfigurationManager
    {
        #region Member variables

        /// <summary>
        /// Is itext configured?
        /// </summary>
        private static bool _isItextConfigured;

        #endregion

        #region Methods

        /// <summary>
        /// Initializes this instance.
        /// </summary>
        public static void Initialize()
        {
            if (_isItextConfigured)
                return;
            var basePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"Config\iText");
            var coreFilePath = Path.Combine(basePath, @"45aec701b3d68db5ad7c238cefb00f6018c9e560f260214f3247621f8258b298.json");
            var pdfHtmlFilePath = Path.Combine(basePath, @"8ba3ac1f60115ae6baa42248cb12f89c08d835dc0246ab969c1e3d0ad2f08b3c.json");
            if (File.Exists(coreFilePath) && File.Exists(pdfHtmlFilePath))
            {
                LicenseKey.LoadLicenseFile(new FileInfo(coreFilePath));
                LicenseKey.LoadLicenseFile(new FileInfo(pdfHtmlFilePath));
            }
            else
            {
                LI.Logging.Log4NetLogger.ApplicationLogManager.Logger.Warn("Itext license files are not found.");
            }
            _isItextConfigured = true;
        }

        /// <summary>
        /// Gets the converter properties.
        /// </summary>
        /// <returns>
        /// The converter properties.
        /// </returns>
        #pragma warning disable CS3003 // Type is not CLS-compliant
        public static ConverterProperties ConverterProperties
        {
            get
            {
                var properties = new ConverterProperties();
                var mediaDeviceDescription = new MediaDeviceDescription(MediaType.PRINT);
                properties.SetMediaDeviceDescription(mediaDeviceDescription);
                var fontPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"Font\Pdf");
                var fontProvider = new DefaultFontProvider();
                fontProvider.AddDirectory(fontPath);
                properties.SetFontProvider(fontProvider);
                return properties;
            }
        }

        #endregion
    }
}
