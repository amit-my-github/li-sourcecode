using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.PersonalHomepage;
using LI.Model.BusinessModel.Search;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.Dossier
{
	/// <summary>
	/// Dossier management service proxy class
	/// </summary>
	public class DossierManagementServiceProxy : ServiceProxyBase, IDossierManagementServiceProxy
	{
		#region Constructors & Finalizers

		/// <summary>
		/// Initializes a new instance of the <see cref="DossierManagementServiceProxy"/> class.
		/// </summary>
		/// <param name="siteCode">The site code.</param>
		public DossierManagementServiceProxy(string siteCode)
		{
			ServiceUrlPrefix = "api/Dossier/DossierManagement/";
			SubSiteCode = siteCode;
		}

		#endregion

		#region Methods

		/// <summary>
		/// Deletes the dossier.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns response status
		/// </returns>
		public string DeleteDossier(DeleteDossierRequest requestData)
		{
			return MakeRequest<string, DeleteDossierRequest>("DeleteDossier", ServiceRequestType.Post, requestData);
		}

		/// <summary>
		/// Gets the dossier list.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns Dossier response
		/// </returns>
		public DossierResponse GetDossierList(DossierListRequest requestData)
		{
			return MakeRequest<DossierResponse, DossierListRequest>("GetDossierList", ServiceRequestType.Post, requestData);
		}

		/// <summary>
		/// Gets the dossier preview.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Return dossier preview response model
		/// </returns>
		public DossierPreviewResponse GetDossierPreview(DossierPreviewRequest requestData)
		{
			return MakeRequest<DossierPreviewResponse, DossierPreviewRequest>("GetDossierPreview", ServiceRequestType.Post, requestData);
		}

		/// <summary>
		/// Saves the documents in dossier.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns Response
		/// </returns>
		public AddDocumentInDossierResponse SaveDocumentsInDossier(SaveDocumentInDossierRequest requestData)
		{
			return MakeRequest<AddDocumentInDossierResponse, SaveDocumentInDossierRequest>("SaveDocumentsInDossier", ServiceRequestType.Post, requestData);
		}

		/// <summary>
		/// Gets the existing dossiers list.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <param name="excludedDossierId">The excluded dossier identifier.</param>
		/// <param name="isCollection">if collection then true else false</param>
		/// <param name="isOnlyNoteMove">if only note move set true otherwise false.</param>
		/// <returns>
		/// Returns existing dossiers data
		/// </returns>
		public ExistingDossiersData GetExistingDossiersList(int userId, long? excludedDossierId, bool isCollection, bool isOnlyNoteMove)
		{
			var queryParam = new Dictionary<string, string>
				{
					{"userId", userId.ToString(CultureInfo.InvariantCulture)},
					{"excludedDossierId", excludedDossierId.HasValue ? excludedDossierId.Value.ToString(CultureInfo.InvariantCulture) : null },
					{"isCollection", isCollection.ToString(CultureInfo.InvariantCulture)},
					{"isOnlyNoteMove", isOnlyNoteMove.ToString(CultureInfo.InvariantCulture)}
				};
			return GetRequest<ExistingDossiersData>("GetExistingDossiersList", queryParam);
		}

		/// <summary>
		/// Gets the dossier for update.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <returns>
		/// Returns Change dossier response
		/// </returns>
		public ChangeDossierResponse GetDossierForUpdate(int userId, long dossierId)
		{
			var queryParam = new Dictionary<string, string>
				{
					{"userId", userId.ToString(CultureInfo.InvariantCulture)},
					{"dossierId", dossierId.ToString(CultureInfo.InvariantCulture)}
				};
			return GetRequest<ChangeDossierResponse>("GetDossierForUpdate", queryParam);
		}

		/// <summary>
		/// Updates the dossier.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns Status
		/// </returns>
		public string UpdateDossier(ChangeDossierRequest requestData)
		{
			return MakeRequest<string, ChangeDossierRequest>("UpdateDossier", ServiceRequestType.Post, requestData);
		}

		/// <summary>
		/// Updates the share dossier.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns response status
		/// </returns>
		public string UpdateShareDossier(UpdateShareDossier requestData)
		{
			return MakeRequest<string, UpdateShareDossier>("UpdateShareDossier", ServiceRequestType.Post, requestData);
		}

		/// <summary>
		/// Deletes the dossier document.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns response status
		/// </returns>
		public string DeleteDossierDocument(DeleteDocumentRequest requestData)
		{
			return MakeRequest<string, DeleteDocumentRequest>("DeleteDossierDocument", ServiceRequestType.Post, requestData);
		}


		/// <summary>
		/// Gets the dossier tag details.
		/// </summary>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns Dossier tag response
		/// </returns>
		public DossierTagResponse GetDossierTagDetails(long dossierId, int userId)
		{
			var queryParam = new Dictionary<string, string>
				{
					{"userId", userId.ToString(CultureInfo.InvariantCulture)},
					{"dossierId", dossierId.ToString(CultureInfo.InvariantCulture)}
				};
			return GetRequest<DossierTagResponse>("GetDossierTagDetails", queryParam);
		}

		/// <summary>
		/// Saves the dossier tag request.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns response status
		/// </returns>
		public string SaveDossierTagRequest(DossierTagRequest requestData)
		{
			return MakeRequest<string, DossierTagRequest>("SaveDossierTagRequest", ServiceRequestType.Post, requestData);
		}

		/// <summary>
		/// Gets the shared dossier details.
		/// </summary>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <param name="companyId">The company identifier.</param>
		/// <returns>
		/// Returns Shared dossier response
		/// </returns>
		public SharedDossierResponse GetSharedDossierDetails(long dossierId, int companyId)
		{
			var queryParam = new Dictionary<string, string>
				{
					{"dossierId", dossierId.ToString(CultureInfo.InvariantCulture)},
					{"companyId", companyId.ToString(CultureInfo.InvariantCulture)}
				};
			return GetRequest<SharedDossierResponse>("GetSharedDossierDetails", queryParam);
		}

		/// <summary>
		/// Saves the shared dossier request.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns Save shared dossier response
		/// </returns>
		public SaveSharedDossierResponse SaveSharedDossierRequest(SharedDossierRequest requestData)
		{
			return MakeRequest<SaveSharedDossierResponse, SharedDossierRequest>("SaveSharedDossierRequest", ServiceRequestType.Post, requestData);
		}

		/// <summary>
		/// Gets the dossier owner information.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns list of dossier owner
		/// </returns>
		public ICollection<DossierOwnerResponse> GetDossierOwnerInformation(DossierOwnerRequest requestData)
		{
			return MakeRequest<List<DossierOwnerResponse>, DossierOwnerRequest>("GetDossierOwnerInformation", ServiceRequestType.Post, requestData);
		}

		/// <summary>
		/// Changes the dossier owner.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns response status
		/// </returns>
		public string ChangeDossierOwner(ChangeDossierOwnerRequest requestData)
		{
			return MakeRequest<string, ChangeDossierOwnerRequest>("ChangeDossierOwner", ServiceRequestType.Post, requestData);
		}

		/// <summary>
		/// Changes the dossier owner by admin.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>Return dossier owner updated detail</returns>
		public ChangeDossierOwnerResponse ChangeDossierOwnerByAdmin(ChangeDossierOwnerRequest requestData)
		{
			return MakeRequest<ChangeDossierOwnerResponse, ChangeDossierOwnerRequest>("ChangeDossierOwnerByAdmin", ServiceRequestType.Post, requestData);
		}

		/// <summary>
		/// Gets the document tag details.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns Document tag response
		/// </returns>
		public DocumentTagResponse GetDocumentTagDetails(DocumentTagRequest requestData)
		{
			return MakeRequest<DocumentTagResponse, DocumentTagRequest>("GetDocumentTagDetails", ServiceRequestType.Post, requestData);
		}

		/// <summary>
		/// Saves the document tag.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns response status
		/// </returns>
		public string SaveDocumentTag(DocumentTagRequest requestData)
		{
			return MakeRequest<string, DocumentTagRequest>("SaveDocumentTag", ServiceRequestType.Post, requestData);
		}


		/// <summary>
		/// Creates the new dossier.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns response
		/// </returns>
		public CreateDossierResponse CreateNewDossier(DossierRequest requestData)
		{
			return MakeRequest<CreateDossierResponse, DossierRequest>("CreateNewDossier", ServiceRequestType.Post, requestData);
		}

		/// <summary>
		/// Gets the dossier delete options.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns response with delete options
		/// </returns>
		public DeleteDossierResponse GetDossierDeleteOptions(DeleteDossierRequest requestData)
		{
			return MakeRequest<DeleteDossierResponse, DeleteDossierRequest>("GetDossierDeleteOptions", ServiceRequestType.Post, requestData);
		}
		/// <summary>
		/// Gets the dossier sharing information.
		/// </summary>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// return sharing information
		/// </returns>
		public SharingInformation GetSharingInformation(long dossierId, int userId)
		{
			var queryParam = new Dictionary<string, string>
				{
					{"dossierId", dossierId.ToString(CultureInfo.InvariantCulture)},
					{"userId", userId.ToString(CultureInfo.InvariantCulture)}
				};
			return GetRequest<SharingInformation>("GetSharingInformation", queryParam);
		}

		/// <summary>
		/// Sends the newsletter.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns Boolean
		/// </returns>
		public string SendNewsletter(SendNewsletterRequest requestData)
		{
			return MakeRequest<string, SendNewsletterRequest>("SendNewsletter", ServiceRequestType.Post, requestData);
		}

		/// <summary>
		/// Exports the dossier.
		/// </summary>
		/// <param name="dossierPdfExportRequest">The dossier PDF export request.</param>
		public string ExportDossier(DossierPdfExportRequest dossierPdfExportRequest)
		{
			return MakeRequest<string, DossierPdfExportRequest>("ExportDossier", ServiceRequestType.Post, dossierPdfExportRequest);
		}

		/// <summary>
		/// Moves the dossier document.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Return the status
		/// </returns>
		public string MoveDossierDocument(MoveDossierDocumentRequest requestData)
		{
			return MakeRequest<string, MoveDossierDocumentRequest>("MoveDossierDocument", ServiceRequestType.Post, requestData);
		}

		/// <summary>
		/// Moves to sub dossier.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns true if success; otherwise false.
		/// </returns>
		public bool MoveToSubDossier(MoveDossierDocumentRequest requestData)
		{
			return MakeRequest<bool, MoveDossierDocumentRequest>("MoveToSubDossier", ServiceRequestType.Post, requestData);
		}

		/// <summary>
		/// Gets the dossiers.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns list of dossiers
		/// </returns>
		public Dictionary<long, string> GetDossiers(int userId)
		{
			var queryParam = new Dictionary<string, string>
				{
					{"userId", userId.ToString(CultureInfo.InvariantCulture)}
				};
			return GetRequest<Dictionary<long, string>>("GetDossiers", queryParam);
		}

		/// <summary>
		/// Adds the dossiers on homepage.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Return add dossier on homepage response model class
		/// </returns>
		public AddDossierOnHomepageResponse CheckHomepageStatusForDossiers(AddDossierOnHomepageRequest requestData)
		{
			return MakeRequest<AddDossierOnHomepageResponse, AddDossierOnHomepageRequest>("CheckHomepageStatusForDossiers", ServiceRequestType.Post, requestData);
		}

		/// <summary>
		/// Adds the selected dossiers on homepage.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Return status
		/// </returns>
		public string AddDossiersOnHomepage(AddDossierOnHomepageRequest requestData)
		{
			return MakeRequest<string, AddDossierOnHomepageRequest>("AddDossiersOnHomepage", ServiceRequestType.Post, requestData);
		}

		/// <summary>
		/// Removes the dossier from homepage.
		/// </summary>
		/// <param name="removeDossierFromHomepageRequest">The remove dossier from homepage request.</param>
		/// <returns>Return status of removing dossier from homepage.</returns>
		public string RemoveDossierFromHomepage(RemoveDossierFromHomepageRequest removeDossierFromHomepageRequest)
		{
			return MakeRequest<string, RemoveDossierFromHomepageRequest>("RemoveDossierFromHomepage", ServiceRequestType.Post, removeDossierFromHomepageRequest);
		}

		/// <summary>
		/// Confirms the dossier sharing.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns status
		/// </returns>
		public string ConfirmDossierShareRequest(ConfirmShareRequest requestData)
		{
			return MakeRequest<string, ConfirmShareRequest>("ConfirmDossierShareRequest", ServiceRequestType.Post, requestData);
		}

		/// <summary>
		/// Grants the dossier share request.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns status
		/// </returns>
		public string GrantDossierShareRequest(GrantDossierShareRequest requestData)
		{
			return MakeRequest<string, GrantDossierShareRequest>("GrantDossierShareRequest", ServiceRequestType.Post, requestData);
		}

		/// <summary>
		/// Shares the documents.
		/// </summary>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <returns>
		/// Returns status
		/// </returns>
		public string ShareDocuments(long dossierId)
		{
			return MakeRequest<string, long>("ShareDocuments", ServiceRequestType.Post, dossierId);
		}

		/// <summary>
		/// Validates the dossier.
		/// </summary>
		/// <param name="shareViaLinkRequest">The share via link request data</param>
		/// <returns>
		/// Returns ShareViaLinkResponse contains valid dossierId and status
		/// </returns>
		public ShareViaLinkResponse SaveContentInDossier(ShareViaLinkRequest shareViaLinkRequest)
		{
			return MakeRequest<ShareViaLinkResponse, ShareViaLinkRequest>("SaveContentInDossier", ServiceRequestType.Post, shareViaLinkRequest);
		}

		/// <summary>
		/// Gets the dossier option.
		/// </summary>
		/// <param name="request">The dossier option request.</param>
		/// <returns>
		/// Returns dossier option response
		/// </returns>
		public DossierOptionResponse GetDossierOption(DossierOptionRequest request)
		{
			return MakeRequest<DossierOptionResponse, DossierOptionRequest>("GetDossierOption", ServiceRequestType.Post, request);
		}

		/// <summary>
		/// Gets the dossier result option.
		/// </summary>
		/// <param name="dossierResultOptionRequest">The dossier result option request.</param>
		/// <returns>Returns dossier result option response.</returns>
		public DossierResultOptionResponse GetDossierResultOption(DossierResultOptionRequest dossierResultOptionRequest)
		{
			return MakeRequest<DossierResultOptionResponse, DossierResultOptionRequest>("GetDossierResultOption", ServiceRequestType.Post, dossierResultOptionRequest);
		}

		/// <summary>
		/// Gets the last dossier identifier by user identifier.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Retrun dossier id.
		/// </returns>
		public long GetLastDossierIdByUserId(int userId)
		{
			var queryParam = new Dictionary<string, string>
				{
					{"userId", userId.ToString(CultureInfo.InvariantCulture)}
				};
			return GetRequest<long>("GetLastDossierIdByUserId", queryParam);
		}

		/// <summary>
		/// Gets the dossier names.
		/// </summary>
		/// <param name="searchText">The search text.</param>
		/// <param name="userId">The user identifier.</param>
		/// <param name="companyId">The company identifier.</param>
		/// <returns>Returns dossier name list</returns>
		public ICollection<string> GetDossierNames(string searchText, int userId, int companyId)
		{
			var queryParam = new Dictionary<string, string>
			{
				{"searchText", searchText},
				{"userId", userId.ToString(CultureInfo.InvariantCulture)},
				{"companyId", companyId.ToString(CultureInfo.InvariantCulture)}
			};
			return GetRequest<ICollection<string>>("GetDossierNameList", queryParam);
		}

		/// <summary>
		/// Gets the existing dossiers summary.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <param name="excludedDossierId">The excluded dossier identifier.</param>
		/// <param name="isOnlyNoteMove">if set to <c>true</c> it is only note move.</param>
		/// <returns>
		/// Returns Existing dossiers summary
		/// </returns>
		public ExistingDossiersSummary GetExistingDossiersSummary(int userId, long? excludedDossierId, bool isOnlyNoteMove)
		{
			var queryParam = new Dictionary<string, string>
			{
				{"userId", userId.ToString(CultureInfo.InvariantCulture)},
				{"excludedDossierId", excludedDossierId.HasValue ? excludedDossierId.Value.ToString(CultureInfo.InvariantCulture) : null },
				{"isOnlyNoteMove", isOnlyNoteMove.ToString(CultureInfo.InvariantCulture)}
			};
			return GetRequest<ExistingDossiersSummary>("GetExistingDossiersSummary", queryParam);
		}

		/// <summary>
		/// Gets the collection navigation filters.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns collection navigation filter list.
		/// </returns>
		public ICollection<CollectionNavigationFilterDetail> GetCollectionNavigationFilters(int userId)
		{
			var queryParam = new Dictionary<string, string>
			{
				{"userId", userId.ToString(CultureInfo.InvariantCulture)}
			};
			return GetRequest<ICollection<CollectionNavigationFilterDetail>>("GetCollectionNavigationFilters", queryParam);
		}

		#endregion
	}
}