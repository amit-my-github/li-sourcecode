using LI.BusinessLayer.Integrations.Itext;
using LI.Core.IO;
using LI.Resources.Localization;
using System;
using System.IO;
using System.Text.RegularExpressions;

namespace LI.BusinessLayer.Dossier.FileGenerator
{
    /// <summary>
    /// PDF generator class
    /// </summary>
    [CLSCompliant(false)]
    public class PdfGenerator : BusinessBase, IFileGenerator
    {
        #region Member variables

        /// <summary>
        /// The PDF header footer
        /// </summary>
        private readonly IPdfHeaderFooter _pdfHeaderFooter;

        /// <summary>
        /// The PDF body
        /// </summary>
        private readonly IPdfBody _pdfBody;

        /// <summary>
        /// The file wrapper
        /// </summary>
        private readonly IFileWrapper _fileWrapper;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="PdfGenerator" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="pdfHeaderFooter">The PDF header footer.</param>
        /// <param name="pdfBody">The PDF body.</param>
        /// <param name="fileWrapper">The file wrapper.</param>
        public PdfGenerator(string subSiteCode, IPdfHeaderFooter pdfHeaderFooter, IPdfBody pdfBody, IFileWrapper fileWrapper)
        {
            _pdfHeaderFooter = pdfHeaderFooter;
            _pdfBody = pdfBody;
            _fileWrapper = fileWrapper;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Properties

        /// <summary>
        /// The PDF dossier version 2
        /// </summary>
        private const string PdfDossierVersion2 = "Content\\PdfDossier_v2.html";

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _pdfHeaderFooter.SubSiteCode = subSiteCode;
            _pdfBody.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _pdfHeaderFooter.UiCultureCode = uiCultureCode;
            _pdfBody.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Generates the document.
        /// </summary>
        /// <param name="dossier">The dossier.</param>
        /// <returns>
        /// Returns byte array of generated document
        /// </returns>
        public byte[] GenerateDocument(DossierData dossier)
        {
            var pdfData = new byte[0];
            if (dossier == null)
            {
                return pdfData;
            }

            var htmlTemplate = GetHtmlTemplateContent();
            if (!string.IsNullOrWhiteSpace(htmlTemplate))
            {
                var dossierName = _pdfHeaderFooter.GetDossierName(dossier);
                htmlTemplate = Regex.Replace(htmlTemplate, @"\{DOSSIER_NAME\}", dossierName, RegexOptions.None, TimeSpan.FromSeconds(60));
                var dossierShortDate = _pdfHeaderFooter.GetDossierShortDate(dossier);
                htmlTemplate = Regex.Replace(htmlTemplate, @"\{DOSSIER_DATE\}", dossierShortDate, RegexOptions.None, TimeSpan.FromSeconds(60));
                var dossierPdfBody = _pdfBody.GetPdfBody(dossier);
                htmlTemplate = Regex.Replace(htmlTemplate, @"\{DOSSIER_BODY\}", dossierPdfBody, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
                ItextConfigurationManager.Initialize();
                var logoPath = _pdfHeaderFooter.GetEncodedHeaderLogo(dossier.UserId);
                htmlTemplate = Regex.Replace(htmlTemplate, @"\{DOSSIER_PDF_PAGE\}", TextResourceManager.GetResource(TextResourceKeys.PdfPageNumber, UiCultureCode), RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
                htmlTemplate = Regex.Replace(htmlTemplate, @"\{OF\}", TextResourceManager.GetResource(TextResourceKeys.PdfFooterOfText, UiCultureCode), RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
                htmlTemplate = Regex.Replace(htmlTemplate, @"\{DOSSIER_LOGO_IMAGE\}", logoPath, RegexOptions.None, TimeSpan.FromSeconds(60));
                pdfData = Integrations.Itext.PdfGenerator.Generate(htmlTemplate);
            }
            return pdfData;
        }

        /// <summary>
        /// Gets the content of the HTML template.
        /// </summary>
        /// <returns>Returns the HTML template content</returns>
        private string GetHtmlTemplateContent()
        {
            var htmlFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, PdfDossierVersion2);
            return _fileWrapper.Exists(htmlFilePath)
                ? _fileWrapper.ReadAllText(htmlFilePath)
                : string.Empty;
        }

        #endregion

    }
}