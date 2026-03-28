using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.IO;
using LI.Core.IO.Data;
using LI.Data.Repository.Citation;
using LI.Logging.Log4NetLogger;
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace LI.BusinessLayer.Citation
{
	/// <summary>
	/// Citation document cleaner class
	/// </summary>
	/// <seealso cref="BusinessBase" />
	/// <seealso cref="ICitationDocumentCleaner" />
	public class CitationDocumentCleaner : BusinessBase, ICitationDocumentCleaner
	{
		#region Member variables

		/// <summary>
		/// The citation acknowledgment repository
		/// </summary>
		private readonly ICitationAcknowledgmentRepository _citationAcknowledgmentRepository;

		/// <summary>
		/// The web dav request handler
		/// </summary>
		private readonly IWebDavRequestHandler _webDavRequestHandler;

		/// <summary>
		/// The annotated document suffix
		/// </summary>
		private const string AnnotatedDocumentSuffix = "highlighted";

		#endregion

		#region Constructors & Finalizers

		/// <summary>
		/// Initializes a new instance of the <see cref="CitationDocumentCleaner" /> class.
		/// </summary>
		/// <param name="subSiteCode">The sub site code.</param>
		/// <param name="citationAcknowledgmentRepository">The citation acknowledgment repository.</param>
		/// <param name="webDavRequestHandler">The web dav request handler.</param>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Dav")]
		public CitationDocumentCleaner(string subSiteCode, ICitationAcknowledgmentRepository citationAcknowledgmentRepository, IWebDavRequestHandler webDavRequestHandler)
		{
			_citationAcknowledgmentRepository = citationAcknowledgmentRepository;
			_webDavRequestHandler = webDavRequestHandler;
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
		}

		/// <summary>
		/// Called when UI culture code changed.
		/// </summary>
		/// <param name="uiCultureCode">The UI culture code.</param>
		public override void OnUiCultureCodeChange(string uiCultureCode)
		{
			base.OnUiCultureCodeChange(uiCultureCode);
		}

		/// <summary>
		/// Cleanups citation extraction related pdf.
		/// </summary>
		public void Cleanup()
		{
			ApplicationLogManager.Logger.Info("Citation extraction annotated pdf cleanup service has been started");
			var cleanupHours = ApplicationConfigurationManager.GetKey<int>(ConfigKeys.CleanupCitationDocumentsBeforeHours, SubSiteCode);
			ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "Citation pdf(s) older than {0} hours will be deleted", cleanupHours));
			var cleanupDetails = _citationAcknowledgmentRepository.GetHighlightedCitations(cleanupHours);
			if (cleanupDetails.HasItem())
			{
				ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "{0} Pdf(s) found for cleanup", cleanupDetails.Count));
				var companies = cleanupDetails.Select(x => x.CompanyId).Distinct();
				foreach (var company in companies)
				{
					ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "Citation pdf cleanup for [Company Id: {0}] has been started ", company));
					var details = cleanupDetails.Where(x => x.CompanyId == company).Select(x => x.UniqueId).ToList();
					foreach(var uniqueId in details)
					{
						
						var baseUrl = AnnotatedFileHelper.GetBaseUrl(company, SubSiteCode);
						var fileLocation = string.Format(CultureInfo.InvariantCulture, "{0}/{1}_{2}{3}", baseUrl, uniqueId, AnnotatedDocumentSuffix, FileExtension.Pdf);
						var isFileDeleted = IsFileDeleted(uniqueId, fileLocation, baseUrl);
						if (isFileDeleted)
						{
							_citationAcknowledgmentRepository.UpdateHighlightedDocumentDeletedOn(uniqueId);
							ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "Citation pdf of [Company Id: {0}] has been deleted", company));
						}
					}	
				}
			}
			else
			{
				ApplicationLogManager.Logger.Info("No document found for cleanup");
			}
		}

		/// <summary>
		/// Determines whether file is deleted for the specified unique identifier.
		/// </summary>
		/// <param name="uniqueId">The unique identifier.</param>
		/// <param name="fileLocation">The file location.</param>
		/// <param name="baseUrl">The base URL.</param>
		/// <returns>
		/// True, if file is deleted for the specified unique identifier; otherwise false.
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
		public bool IsFileDeleted(string uniqueId, string fileLocation, string baseUrl)
		{
			var isFileDeleted = false;
			var clientConnection = new WebDavClientConnection
			{
				Credentials = new NetworkCredential
				{
					UserName = ApplicationConfigurationManager.GetKey(ConfigKeys.OwnCloudUserNameForFileUpload, SubSiteCode, string.Empty),
					Password = ApplicationConfigurationManager.GetKey(ConfigKeys.OwnCloudPasswordForFileUpload, SubSiteCode, string.Empty)
				},
				Timeout = new TimeSpan(0, 0, 30, 0)
			};
			try
			{				
				clientConnection.BaseAddress = new Uri(fileLocation);
				var fileName = Path.GetFileName(fileLocation);
				Task.Run(async () => { isFileDeleted = await _webDavRequestHandler.DeleteFile(clientConnection, baseUrl, fileName); }).Wait();
				if (isFileDeleted)
				{
					ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "Citation related pdf [File name: {0}] has been deleted successfully. Citation acknowledgment unique identifier is {1}", fileName, uniqueId));
				}
				else
				{
					ApplicationLogManager.Logger.Error(string.Format(CultureInfo.InvariantCulture, "Citation related pdf [File name: {0}] could not be deleted. Citation acknowledgment unique identifier is {1}", fileName, uniqueId));
				}
			}
			catch (Exception ex)
			{
				ApplicationLogManager.Logger.Error(string.Format(CultureInfo.InvariantCulture, "Citation related pdf couldn't be deleted: [Error Message: ]{0}", ex.Message));
			}
			return isFileDeleted;
		}

		#endregion
	}
}
