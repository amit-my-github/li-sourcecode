using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Messaging.Communication;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Repository.Dossier;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.Messaging.Communication;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Citation
{
	/// <summary>
	/// Citation acknowledgment processor class
	/// </summary>
	/// <seealso cref="BusinessBase" />
	/// <seealso cref="ICitationAcknowledgmentProcessor" />
	public class CitationAcknowledgmentProcessor : BusinessBase, ICitationAcknowledgmentProcessor
	{
		#region Member variables

		/// <summary>
		/// The dossier management
		/// </summary>
		private readonly IDossierManagement _dossierManagement;

		/// <summary>
		/// The citation acknowledgment unit of work
		/// </summary>
		private readonly ICitationAcknowledgmentUnitOfWork _citationAcknowledgmentUnitOfWork;

		/// <summary>
		/// The citation email sender
		/// </summary>
		private readonly ICitationEmailSender _citationEmailSender;

		/// <summary>
		/// The notification manager
		/// </summary>
		private readonly INotificationManager _notificationManager;

		/// <summary>
		/// The annotated document generator
		/// </summary>
		private readonly IAnnotatedDocumentGenerator _annotatedDocumentGenerator;

		/// <summary>
		/// The citation document cleaner
		/// </summary>
		private readonly ICitationDocumentCleaner _citationDocumentCleaner;

		#endregion

		#region Constructors & Finalizers

		/// <summary>
		/// Initializes a new instance of the <see cref="CitationAcknowledgmentProcessor" /> class.
		/// </summary>
		/// <param name="subSiteCode">The sub site code.</param>
		/// <param name="dossierManagement">The dossier management.</param>
		/// <param name="citationAcknowledgmentUnitOfWork">The citation acknowledgment unit of work.</param>
		/// <param name="notificationManager">The notification manager.</param>
		/// <param name="annotatedDocumentGenerator">The annotated document generator.</param>
		/// <param name="citationEmailSender">The citation email sender.</param>
		/// <param name="citationDocumentCleaner">The citation document cleaner.</param>
		public CitationAcknowledgmentProcessor(string subSiteCode, IDossierManagement dossierManagement, ICitationAcknowledgmentUnitOfWork citationAcknowledgmentUnitOfWork, INotificationManager notificationManager, IAnnotatedDocumentGenerator annotatedDocumentGenerator, ICitationEmailSender citationEmailSender, ICitationDocumentCleaner citationDocumentCleaner)
		{
			_dossierManagement = dossierManagement;
			_citationAcknowledgmentUnitOfWork = citationAcknowledgmentUnitOfWork;
			_notificationManager = notificationManager;
			_annotatedDocumentGenerator = annotatedDocumentGenerator;
			_citationEmailSender = citationEmailSender;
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
			_dossierManagement.SubSiteCode = subSiteCode;
			_notificationManager.SubSiteCode = subSiteCode;
			_annotatedDocumentGenerator.SubSiteCode = subSiteCode;
			_citationEmailSender.SubSiteCode = SubSiteCode;
			_citationDocumentCleaner.SubSiteCode = SubSiteCode;
		}

		/// <summary>
		/// Called when UI culture code changed.
		/// </summary>
		/// <param name="uiCultureCode">The UI culture code.</param>
		public override void OnUiCultureCodeChange(string uiCultureCode)
		{
			base.OnUiCultureCodeChange(uiCultureCode);
			_dossierManagement.UiCultureCode = uiCultureCode;
			_notificationManager.UiCultureCode = uiCultureCode;
			_annotatedDocumentGenerator.UiCultureCode = uiCultureCode;
			_citationEmailSender.UiCultureCode = uiCultureCode;
			_citationDocumentCleaner.UiCultureCode = uiCultureCode;
		}

		/// <summary>
		/// Processes the citations.
		/// </summary>
		/// <param name="uniqueId">The unique identifier.</param>
		/// <param name="citations">The citations.</param>
		public void ProcessCitations(string uniqueId, ICollection<Citations> citations)
		{
			if (!string.IsNullOrWhiteSpace(uniqueId))
			{
				var citationAcknowledgment = _citationAcknowledgmentUnitOfWork.CitationAcknowledgmentRepository.GetAcknowledgment(uniqueId, CitationAcknowledgmentStatus.Pending);
				if (citationAcknowledgment != null)
				{
					var email = _citationAcknowledgmentUnitOfWork.AppUserRepository.GetEmailByUserId(citationAcknowledgment.UserId);
					if (citations != null && citations.Count > 0)
					{
						ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "Citation acknowledgment request received with {0} citations. Citation acknowledgment unique identifier is {1}.", citations.Count, uniqueId));
						var citationJson = JsonConvert.SerializeObject(citations);
						ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "Citation acknowledgment unique identifier: {0} - Citations: {1}", uniqueId, citationJson));
						var documentIds = citations.Select(x => x.DocumentId).ToList();
						var filteredDocumentIds = documentIds.HasItem() ? documentIds.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()).Distinct().ToList() : new List<string>();
						if (filteredDocumentIds.Count > 0)
						{
							var isFileUploaded = _annotatedDocumentGenerator.Upload(citationAcknowledgment.UniqueId, citations, citationAcknowledgment.UserId);
							UploadFile(isFileUploaded, citationAcknowledgment, email, filteredDocumentIds);
						}
					}
					else
					{
						var companyId = _citationAcknowledgmentUnitOfWork.CompanyRepository.GetCompanyId(citationAcknowledgment.UserId);
						var baseUrl = AnnotatedFileHelper.GetBaseUrl(companyId, SubSiteCode);
						var fileLocation = string.Format(CultureInfo.InvariantCulture, "{0}/{1}{2}", baseUrl, uniqueId, FileExtension.Pdf);
						_citationAcknowledgmentUnitOfWork.CitationAcknowledgmentRepository.Acknowledged(citationAcknowledgment.Id, null, CitationAcknowledgmentStatus.Processed);
						_citationEmailSender.SendNoCitationsFoundMail(email, citationAcknowledgment.UiCultureCode);
						var isFileDeleted = _citationDocumentCleaner.IsFileDeleted(uniqueId, fileLocation, baseUrl);
						if (isFileDeleted)
						{
							_citationAcknowledgmentUnitOfWork.CitationAcknowledgmentRepository.UpdateOriginalDocumentDeletedOn(uniqueId);
							ApplicationLogManager.Logger.Info("Original file has been deleted.");
						}
						ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "Citation acknowledgment request received without any citations. Original file has been deleted. Citation acknowledgment unique identifier is {0}.", uniqueId));
					}

				}
				else
				{
					ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "Requested unique identifier not found in pending citation acknowledgment. Citation acknowledgment unique identifier is {0}.", uniqueId));
				}
			}
			else
			{
				ApplicationLogManager.Logger.Info("Citation acknowledgment request is invalid.");
			}
		}

		/// <summary>
		/// Uploads the file.
		/// </summary>
		/// <param name="isFileUploaded">if set to <c>true</c> [is file uploaded].</param>
		/// <param name="citationAcknowledgment">The citation acknowledgment.</param>
		/// <param name="email">The email.</param>
		/// <param name="filteredDocumentIds">The filtered document ids.</param>
		private void UploadFile(bool isFileUploaded, CitationAcknowledgment citationAcknowledgment, string email, List<string> filteredDocumentIds)
		{
			if (isFileUploaded)
			{
				if (citationAcknowledgment.WantToCreateDossier)
				{
					var dossierDetails = CreateDossier(citationAcknowledgment.UniqueId, citationAcknowledgment, filteredDocumentIds);
					if (dossierDetails != null && string.Equals(dossierDetails.Status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
					{
						_citationAcknowledgmentUnitOfWork.CitationAcknowledgmentRepository.Acknowledged(citationAcknowledgment.Id, dossierDetails.DossierId, CitationAcknowledgmentStatus.Processed);
						_citationEmailSender.SendMail(citationAcknowledgment, email, filteredDocumentIds.Count, dossierDetails.DossierId, Template.CitationExtractionEmailNotification);
						ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "Acknowledged. A new dossier(Name:{0}) has been successfully created with document(s) inside. And also mail has been sent with a link to download pdf with highlighted text. Citation acknowledgment unique identifier is {1}.", citationAcknowledgment.DossierName, citationAcknowledgment.UniqueId));
					}
					else
					{
						_citationEmailSender.SendMail(citationAcknowledgment, email, filteredDocumentIds.Count, null, Template.CitationExtractionEmailNotificationWithoutDossier);
						ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "Dossier creation operation failed. Mail has been sent with a link to download pdf with highlighted text. Citation acknowledgment unique identifier is {0}.", citationAcknowledgment.UniqueId));
					}
				}
				else
				{
					_citationAcknowledgmentUnitOfWork.CitationAcknowledgmentRepository.Acknowledged(citationAcknowledgment.Id, null, CitationAcknowledgmentStatus.Processed);
					_citationEmailSender.SendMail(citationAcknowledgment, email, filteredDocumentIds.Count, null, Template.CitationExtractionEmailNotificationWithoutDossier);
					ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "As user requested dossier has not been created. Mail has been sent with a link to download pdf with highlighted text. Citation acknowledgment unique identifier is {0}.", citationAcknowledgment.UniqueId));
				}
			}
			else
			{
				if (citationAcknowledgment.WantToCreateDossier)
				{
					var dossierDetails = CreateDossier(citationAcknowledgment.UniqueId, citationAcknowledgment, filteredDocumentIds);
					if (dossierDetails != null && string.Equals(dossierDetails.Status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
					{
						_citationAcknowledgmentUnitOfWork.CitationAcknowledgmentRepository.Acknowledged(citationAcknowledgment.Id, dossierDetails.DossierId, CitationAcknowledgmentStatus.Pending);
						ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "Acknowledged.A new dossier(Name:{0}) has been successfully created with document(s) inside. Citation acknowledgment unique identifier is {1}.", citationAcknowledgment.DossierName, citationAcknowledgment.UniqueId));
					}
				}
				else
				{
					ApplicationLogManager.Logger.Info("Acknowledged.Dossier couldn't be created. Citation acknowledgment unique identifier is {1}." + citationAcknowledgment.UniqueId);
				}

			}
		}

		/// <summary>
		/// Creates the dossier.
		/// </summary>
		/// <param name="uniqueId">The unique identifier.</param>
		/// <param name="citationAcknowledgment">The citation acknowledgment.</param>
		/// <param name="filteredDocumentIds">The filtered document ids.</param>
		/// <returns>
		/// Returns Create dossier response
		/// </returns>
		private CreateDossierResponse CreateDossier(string uniqueId, CitationAcknowledgment citationAcknowledgment, List<string> filteredDocumentIds)
		{
			var createDossierResponse = _dossierManagement.CreateDossier(new DossierRequest { DossierName = citationAcknowledgment.DossierName, DossierType = DossierType.Citation, UserId = citationAcknowledgment.UserId });
			if (createDossierResponse != null)
			{
				if (string.Equals(createDossierResponse.Status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase) && createDossierResponse.DossierId > 0 && filteredDocumentIds.Count > 0)
				{
					var dossierDocs = new List<DossierDoc>();
					var sortingPriority = 0;
					foreach (var documentId in filteredDocumentIds)
					{
						dossierDocs.Add(new DossierDoc { DossierID = createDossierResponse.DossierId, DocumentID = documentId, DocAddedDate = DateTime.Now, DocType = DossierDocumentType.General, SortingPrio = sortingPriority });
						sortingPriority++;
					}
					_citationAcknowledgmentUnitOfWork.DossierDocRepository.AddDossierDocument(dossierDocs);
					var notificationRequestData = new NotificationData { DossierId = createDossierResponse.DossierId, DossierName = citationAcknowledgment.DossierName };
					_notificationManager.AddCitationDossierNotification(citationAcknowledgment.UserId, notificationRequestData);
				}
				else
				{
					_citationAcknowledgmentUnitOfWork.CitationAcknowledgmentRepository.Acknowledged(citationAcknowledgment.Id, null, CitationAcknowledgmentStatus.Pending);
					ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "Acknowledged. Dossier creation operation is failed with status code {0}. Citation acknowledgment unique identifier is {1}.", createDossierResponse.Status, uniqueId));
				}
			}
			else
			{
				ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "Acknowledged. Dossier creation operation is failed. Please check dossier overview and citation acknowledgment details. Citation acknowledgment unique identifier is {0}.", uniqueId));
			}
			return createDossierResponse;
		}

		#endregion

	}
}
