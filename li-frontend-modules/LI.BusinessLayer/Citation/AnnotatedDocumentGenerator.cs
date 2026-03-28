using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.FileUpload;
using LI.Core.IO;
using LI.Core.IO.Data;
using LI.Data.Repository.Dossier;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.Dossier;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Net;
using System.Threading.Tasks;

namespace LI.BusinessLayer.Citation
{
	/// <summary>
	/// Annotated document generator class
	/// </summary>
	/// <seealso cref="BusinessBase" />
	/// <seealso cref="IAnnotatedDocumentGenerator" />
	public class AnnotatedDocumentGenerator : BusinessBase, IAnnotatedDocumentGenerator
	{
		#region Member variables

		/// <summary>
		/// The citation acknowledgment unit of work
		/// </summary>
		private readonly ICitationAcknowledgmentUnitOfWork _citationAcknowledgmentUnitOfWork;

		/// <summary>
		/// The web dav request handler
		/// </summary>
		private readonly IWebDavRequestHandler _webDavRequestHandler;

		/// <summary>
		/// The PDF annotator
		/// </summary>
		private readonly IPdfAnnotator _pdfAnnotator;

		private readonly ICitationDocumentCleaner _citationDocumentCleaner;

		#endregion

		#region Constructors & Finalizers

		/// <summary>
		/// Initializes a new instance of the <see cref="AnnotatedDocumentGenerator" /> class.
		/// </summary>
		/// <param name="subSiteCode">The sub site code.</param>
		/// <param name="citationAcknowledgmentUnitOfWork">The citation acknowledgment unit of work.</param>
		/// <param name="webDavRequestHandler">The web dav request handler.</param>
		/// <param name="pdfAnnotator">The PDF annotator.</param>
		/// <param name="citationDocumentCleaner">The citation document cleaner.</param>
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Dav")]
		public AnnotatedDocumentGenerator(string subSiteCode, ICitationAcknowledgmentUnitOfWork citationAcknowledgmentUnitOfWork, IWebDavRequestHandler webDavRequestHandler, IPdfAnnotator pdfAnnotator, ICitationDocumentCleaner citationDocumentCleaner)
		{
			_citationAcknowledgmentUnitOfWork = citationAcknowledgmentUnitOfWork;
			_webDavRequestHandler = webDavRequestHandler;
			_pdfAnnotator = pdfAnnotator;
			_citationDocumentCleaner = citationDocumentCleaner;
			SubSiteCode = subSiteCode;
		}

		#endregion

		#region Methods

		/// <summary>
		/// Called when sub site code changed.
		/// </summary>
		/// <param name="subSiteCode">The sub site code.</param>
		public override void OnSubSiteCodeChange(string subSiteCode)
		{
			base.OnSubSiteCodeChange(subSiteCode);
			_pdfAnnotator.SubSiteCode = subSiteCode;
			_citationDocumentCleaner.SubSiteCode = subSiteCode;
		}

		/// <summary>
		/// Called when UI culture code changed.
		/// </summary>
		/// <param name="uiCultureCode">The UI culture code.</param>
		public override void OnUiCultureCodeChange(string uiCultureCode)
		{
			base.OnUiCultureCodeChange(uiCultureCode);
			_pdfAnnotator.UiCultureCode = uiCultureCode;
			_citationDocumentCleaner.UiCultureCode = uiCultureCode;
		}

		/// <summary>
		/// Uploads the specified unique identifier.
		/// </summary>
		/// <param name="uniqueId">The unique identifier.</param>
		/// <param name="citations">The citations.</param>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns whether the file has been uploaded or not.
		/// </returns>
		public bool Upload(string uniqueId, ICollection<Citations> citations, int userId)
		{
			var isFileUploaded = false;
			if (!string.IsNullOrWhiteSpace(uniqueId))
			{
				var companyId = _citationAcknowledgmentUnitOfWork.CompanyRepository.GetCompanyId(userId);
				var baseUrl = AnnotatedFileHelper.GetBaseUrl(companyId, SubSiteCode);
				var file = GetUploadedFile(uniqueId, baseUrl);
				if (file != null && file.Length > 0)
				{
					var annotatedFile = _pdfAnnotator.GenerateHighlightedTextPdf(citations, file);
					if (annotatedFile != null && annotatedFile.Length > 0)
					{
						isFileUploaded = UploadFile(annotatedFile, companyId, uniqueId);
						var fileLocation = string.Format(CultureInfo.InvariantCulture, "{0}/{1}{2}", baseUrl, uniqueId, FileExtension.Pdf);
						var isFileDeleted = _citationDocumentCleaner.IsFileDeleted(uniqueId, fileLocation, baseUrl);
						if (isFileDeleted)
						{
							_citationAcknowledgmentUnitOfWork.CitationAcknowledgmentRepository.UpdateOriginalDocumentDeletedOn(uniqueId);
							ApplicationLogManager.Logger.Info("Original file has been deleted.");
						}
					}
				}
			}
			else
			{
				ApplicationLogManager.Logger.Info("Uploading of file has been failed.");
			}
			return isFileUploaded;
		}

		/// <summary>
		/// Gets the uploaded file.
		/// </summary>
		/// <param name="uniqueId">The unique identifier.</param>
		/// <param name="baseUrl">The base URL.</param>
		/// <returns>
		/// Returns file data of uploaded file
		/// </returns>
		private byte[] GetUploadedFile(string uniqueId, string baseUrl)
		{
			var fileData = new byte[0];
			var fileName = string.Format(CultureInfo.InvariantCulture, "{0}{1}", uniqueId, FileExtension.Pdf);
			var clientConnection = new WebDavClientConnection { Credentials = new NetworkCredential { UserName = ApplicationConfigurationManager.GetKey(ConfigKeys.OwnCloudUserNameForFileUpload, SubSiteCode, string.Empty), Password = ApplicationConfigurationManager.GetKey(ConfigKeys.OwnCloudPasswordForFileUpload, SubSiteCode, string.Empty) }, Timeout = new TimeSpan(0, 0, 30, 0), BaseAddress = new Uri(baseUrl) };
			Task.Run(async () => { fileData = await _webDavRequestHandler.DownloadFile(clientConnection, baseUrl, fileName); }).Wait();
			if (fileData.Length == 0)
			{
				ApplicationLogManager.Logger.Warn(string.Format(CultureInfo.InvariantCulture, "File is empty so couldn't download. [FileName]: {0}", fileName));
			}
			return fileData;
		}

		/// <summary>
		/// Determines whether directory is created or not for the specified client connection.
		/// </summary>
		/// <param name="clientConnection">The client connection.</param>
		/// <param name="directory">The directory.</param>
		/// <param name="basePath">The base path.</param>
		/// <returns>
		///  True, if directory is created for the specified client connection; otherwise false.
		/// </returns>
		private bool IsDirectoryCreated(WebDavClientConnection clientConnection, string directory, string basePath)
		{
			var isDirectoryCreated = false;
			Task.Run(async () => { isDirectoryCreated = await _webDavRequestHandler.CreateDirectory(clientConnection, directory, basePath); }).Wait();
			return isDirectoryCreated;
		}
		/// <summary>
		/// Uploads the file.
		/// </summary>
		/// <param name="fileData">The file data.</param>
		/// <param name="companyId">The company identifier.</param>
		/// <param name="uniqueId">The unique identifier.</param>
		/// <returns>
		/// Returns the uploaded file path.
		/// </returns>
		private bool UploadFile(byte[] fileData, int companyId, string uniqueId)
		{
			var isFileUploaded = false;
			ApplicationLogManager.Logger.Info("Uploading of file with highlighted texts has been started.");
			var basePath = ApplicationConfigurationManager.GetKey(ConfigKeys.OwnCloudPathForFileUpload, SubSiteCode, string.Empty);
			var fileName = AnnotatedFileHelper.GetAnnotatedFileName(uniqueId);
			var directories = new List<string> { companyId.ToString(CultureInfo.InvariantCulture), FileUploadBaseDirectory.Citations };
			var fileDetails = new MemoryStream(fileData);
			var webDavRequestData = new WebDavRequestData { FileData = fileDetails, FilePath = fileName };
			var clientConnection = new WebDavClientConnection
			{
				Credentials = new NetworkCredential
				{
					UserName = ApplicationConfigurationManager.GetKey(ConfigKeys.OwnCloudUserNameForFileUpload, SubSiteCode, string.Empty),
					Password = ApplicationConfigurationManager.GetKey(ConfigKeys.OwnCloudPasswordForFileUpload, SubSiteCode, string.Empty)
				},
				Timeout = new TimeSpan(0, 0, 30, 0)
			};
			var fileUploadPath = string.Empty;
			if (!string.IsNullOrWhiteSpace(basePath))
			{
				fileUploadPath = basePath.TrimEnd('/') + "/";
			}
			foreach (var directory in directories)
			{
				clientConnection.BaseAddress = new Uri(fileUploadPath);
				if (IsDirectoryCreated(clientConnection, directory, fileUploadPath))
				{
					fileUploadPath = $"{fileUploadPath}{directory}/";
				}
			}
			ApplicationLogManager.Logger.Info("File directories for citation has been created.");
			try
			{
				if (!string.IsNullOrWhiteSpace(fileUploadPath))
				{
					clientConnection.BaseAddress = new Uri(fileUploadPath);
					Task.Run(async () => { isFileUploaded = await _webDavRequestHandler.UploadFile(clientConnection, webDavRequestData, fileUploadPath); }).Wait();
					if (isFileUploaded)
					{
						_citationAcknowledgmentUnitOfWork.CitationAcknowledgmentRepository.UpdateHighlightedDocumentUploadedOn(uniqueId);
					}
				}
			}
			catch (Exception ex)
			{
				ApplicationLogManager.Logger.Error($"{fileName} couldn't be uploaded", ex);
				throw;
			}
			ApplicationLogManager.Logger.Info(isFileUploaded ? $"{fileName} has been uploaded successfully." : $"{fileName} couldn't be uploaded.");

			ApplicationLogManager.Logger.Info("Uploading of file with highlighted texts has been completed");
			return isFileUploaded;
		}

		#endregion
	}
}
