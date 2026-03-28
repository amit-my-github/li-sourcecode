using iText.Html2pdf;
using iText.Kernel.Pdf;
using System.IO;

namespace LI.BusinessLayer.Integrations.Itext
{
    /// <summary>
    /// PDF generator class
    /// </summary>
    public static class PdfGenerator
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes the <see cref="PdfGenerator"/> class.
        /// </summary>
        static PdfGenerator()
        {
            ItextConfigurationManager.Initialize();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Generates the specified HTML template.
        /// </summary>
        /// <param name="htmlTemplate">The HTML template.</param>
        /// <returns>
        /// Returns the bytes of generated PDF
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2202:Do not dispose objects multiple times")]
        public static byte[] Generate(string htmlTemplate)
        {
            MemoryStream memoryStream = null;
            try
            {
                memoryStream = new MemoryStream();
                using (var pdfWriter = new PdfWriter(memoryStream))
                {
                    var pdfDocument = new PdfDocument(pdfWriter);
                    HtmlConverter.ConvertToPdf(htmlTemplate, pdfDocument, ItextConfigurationManager.ConverterProperties);
                    return memoryStream.ToArray();
                }
            }
            finally
            {
                memoryStream?.Dispose();
            }
        }

        #endregion
    }
}
