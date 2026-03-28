using LI.BusinessLayer.Citation.Data;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Document;
using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Integrations.PDFNet;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Globalization;
using LI.Core.IO;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.Dossier;
using LI.Resources.Localization;
using pdftron.PDF;
using pdftron.PDF.Annots;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace LI.BusinessLayer.Citation
{
	/// <summary>
	/// PDF annotator class
	/// </summary>
	/// <seealso cref="BusinessBase" />
	/// <seealso cref="IPdfAnnotator" />
	[ExcludeFromCodeCoverage]
	public class PdfAnnotator : BusinessBase, IPdfAnnotator
	{
		#region Member variables

		/// <summary>
		/// The file wrapper
		/// </summary>
		private readonly IFileWrapper _fileWrapper;

		/// <summary>
		/// The citation extraction
		/// </summary>
		private const string CitationExtraction = "Content\\CitationExtraction.html";

		/// <summary>
		/// The dossier permalink
		/// </summary>
		private readonly IDossierPermalink _dossierPermalink;

		#endregion

		#region Constructors & Finalizers

		/// <summary>
		/// Initializes a new instance of the <see cref="PdfAnnotator" /> class.
		/// </summary>
		/// <param name="subSiteCode">The sub site code.</param>
		/// <param name="fileWrapper">The file wrapper.</param>
		/// <param name="dossierPermalink">The dossier permalink.</param>
		public PdfAnnotator(string subSiteCode, IFileWrapper fileWrapper, IDossierPermalink dossierPermalink)
		{
			_fileWrapper = fileWrapper;
			_dossierPermalink = dossierPermalink;
			SubSiteCode = subSiteCode;
		}

		#endregion

		/// <summary>
		/// Called when sub site code changed.
		/// </summary>
		/// <param name="subSiteCode">The sub site code.</param>
		public override void OnSubSiteCodeChange(string subSiteCode)
		{
			_dossierPermalink.SubSiteCode = subSiteCode;
			base.OnSubSiteCodeChange(subSiteCode);
		}

		/// <summary>
		/// Called when UI culture code changed.
		/// </summary>
		/// <param name="uiCultureCode">The UI culture code.</param>
		public override void OnUiCultureCodeChange(string uiCultureCode)
		{
			_dossierPermalink.UiCultureCode = uiCultureCode;
			base.OnUiCultureCodeChange(uiCultureCode);
		}

		#region Method

		/// <summary>
		/// Generates the highlighted text PDF.
		/// </summary>
		/// <param name="citations">The citations.</param>
		/// <param name="fileData">The file data.</param>
		/// <returns>
		/// Returns bytes of highlighted text Pdf
		/// </returns>
		/// <exception cref="WebException"></exception>
		[SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "RemoteApplicationUrl")]
		public byte[] GenerateHighlightedTextPdf(ICollection<Citations> citations, byte[] fileData)
		{
			
			ConfigurationManager.ConfigureLicense(ApplicationConfigurationManager.GetKey(ConfigKeys.AprysePDFNetLicense, SubSiteCode, string.Empty));
			PDFDoc document = null;
			var data = new byte[0];
			try
			{
				data = GenerateAnnotatedPdf(citations, fileData, ref document);
			}
			catch (WebException ex)
			{
				var remoteApplicationUrl = Environment.NewLine + ErrorLogDetails.RemoteApplicationUrl;
				throw new WebException("Exception occurred while highlighting the pdf" + ex.Message + remoteApplicationUrl, ex);
			}
			finally
			{
				document?.Dispose();

			}
			return data;
		}

		/// <summary>
		/// Generates the annotated PDF.
		/// </summary>
		/// <param name="citations">The citations.</param>
		/// <param name="fileData">The file data.</param>
		/// <param name="document">The document.</param>
		/// <returns>
		/// Returns bytes of the annotated pdf.
		/// </returns>
		private byte[] GenerateAnnotatedPdf(ICollection<Citations> citations, byte[] fileData, ref PDFDoc document)
		{
			var data = new byte[0];
			if (citations != null && citations.Count > 0)
			{
				document = new PDFDoc(new MemoryStream(fileData));
				int pageNumber = 0;
				string resultText = string.Empty;
				string ambientText = string.Empty;
				Highlights hits = new Highlights();
				TextSearch textSearch = new TextSearch();
#pragma warning disable S3265 // Non-flags enums should not be used in bitwise operations
				int mode = (int)(TextSearch.SearchMode.e_whole_word | TextSearch.SearchMode.e_highlight);
#pragma warning restore S3265 // Non-flags enums should not be used in bitwise operations
				textSearch.SetMode(mode);
				var unusedCitationExtractions = new List<UnusedCitationExtraction>();
				foreach (var citation in citations)
				{
					var documentUrl = _dossierPermalink.GetDocumentPermalink(DocumentUtility.GetDocumentUrl(citation.DocumentId));
					if (citation.Text.HasItem())
					{
						foreach (var text in citation.Text)
						{
							var pattern = text;
							textSearch.SetPattern(pattern);
							textSearch.Begin(document, pattern, mode, -1, -1);
							var isCitationFound = false;
							while (true)
							{
								TextSearch.ResultCode code = textSearch.Run(ref pageNumber, ref resultText, ref ambientText, hits);
								if (code == TextSearch.ResultCode.e_found)
								{
									hits.Begin(document);
									while (hits.HasNext())
									{
										Page cur_page = document.GetPage(hits.GetCurrentPageNumber());
										double[] quads = hits.GetCurrentQuads();
										int quad_count = quads.Length / 8;
										for (int i = 0; i < quad_count; ++i)
										{
											int offset = 8 * i;
											double x1 = Math.Min(Math.Min(Math.Min(quads[offset + 0], quads[offset + 2]), quads[offset + 4]), quads[offset + 6]);
											double x2 = Math.Max(Math.Max(Math.Max(quads[offset + 0], quads[offset + 2]), quads[offset + 4]), quads[offset + 6]);
											double y1 = Math.Min(Math.Min(Math.Min(quads[offset + 1], quads[offset + 3]), quads[offset + 5]), quads[offset + 7]);
											double y2 = Math.Max(Math.Max(Math.Max(quads[offset + 1], quads[offset + 3]), quads[offset + 5]), quads[offset + 7]);

											Link hyper_link = Link.Create(document, new Rect(x1 - 1, y1, x2 + 1, y2), pdftron.PDF.Action.CreateURI(document, documentUrl));
											hyper_link.SetColor(new ColorPt(255, 0, 0));
											hyper_link.SetBorderStyle(new Annot.BorderStyle(Annot.BorderStyle.Style.e_solid, 1.5));
											hyper_link.RefreshAppearance();
											cur_page.AnnotPushBack(hyper_link);
											isCitationFound = true;
										}
										hits.Next();
									}
								}
								else
								{
									break;
								}
							}
							if (!isCitationFound)
							{
								var unusedCitationExtraction = new UnusedCitationExtraction
								{
									Text = text,
									DocumentUrl = documentUrl
								};
								unusedCitationExtractions.Add(unusedCitationExtraction);
							}
						}
					}
				}
				using (var stream = new MemoryStream())
				{
					if (unusedCitationExtractions != null && unusedCitationExtractions.Count > 0)
					{
						using (PDFDoc newDocument = new PDFDoc())
						{
							AddUnusedCitationExtractionDetail(document, newDocument, unusedCitationExtractions);
							newDocument.Save(stream, pdftron.SDF.SDFDoc.SaveOptions.e_linearized);
							data = stream.ToArray();
						}
					}
					else
					{
						document.Save(stream, pdftron.SDF.SDFDoc.SaveOptions.e_linearized);
						data = stream.ToArray();
					}
				}
			}
			return data; 
		}

		/// <summary>
		/// Adds the unused citation extraction detail.
		/// </summary>
		/// <param name="document">The document.</param>
		/// <param name="newDocument">The new document.</param>
		/// <param name="details">The details.</param>
		private void AddUnusedCitationExtractionDetail(PDFDoc document, PDFDoc newDocument, ICollection<UnusedCitationExtraction> details)
		{
			var pdfData = GeneratePdf(details);
			newDocument.InitSecurityHandler();
			newDocument.InsertPages(0, document, 1, document.GetPageCount(), PDFDoc.InsertFlag.e_none);
			using (PDFDoc pdfDocument = new PDFDoc(new MemoryStream(pdfData)))
			{
				newDocument.InsertPages(newDocument.GetPageCount() + 1, pdfDocument, 1, pdfDocument.GetPageCount(), PDFDoc.InsertFlag.e_none);
			}
		}

		/// <summary>
		/// Generates the PDF.
		/// </summary>
		/// <param name="details">The details.</param>
		private byte[] GeneratePdf(ICollection<UnusedCitationExtraction> details)
		{
			var htmlTemplate = GetHtmlTemplateContent();
			htmlTemplate = Regex.Replace(htmlTemplate, @"\{PAGE_HEADER\}", TextResourceManager.GetResource(TextResourceKeys.CitationExtractionOtherOptionsText, UiCultureCode), RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
			htmlTemplate = Regex.Replace(htmlTemplate, @"\{DOCUMENT_DATE\}", CultureHelper.GetShortDate(UiCultureCode, DateTime.Now), RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
			var annotationText = new StringBuilder();
			if (details != null && details.Count > 0)
			{
				foreach (var data in details)
				{
					annotationText.Append($"<a href=\"{data.DocumentUrl}\" class=\"annotation-link\">{data.Text}</a>");
				}
			}
			htmlTemplate = Regex.Replace(htmlTemplate, @"\{PAGE_CONTENT\}", annotationText.ToString(), RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
			ApplicationLogManager.Logger.Info("Pdf with additional page of unmatched citations has been created");
			return Integrations.Itext.PdfGenerator.Generate(htmlTemplate);
		}

		/// <summary>
		/// Gets the content of the HTML template.
		/// </summary>
		/// <returns>Returns the HTML template content</returns>
		private string GetHtmlTemplateContent()
		{
			var htmlFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, CitationExtraction);
			return _fileWrapper.Exists(htmlFilePath)
				? _fileWrapper.ReadAllText(htmlFilePath)
				: string.Empty;
		}

		#endregion
	}
}