using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.PersonalHomepage;
using LI.Model.BusinessModel.Search;
using System.Collections.Generic;

namespace LI.ServiceProxy.Dossier
{
	/// <summary>
	/// Interface for the dossier management service proxy.
	/// </summary>
	public interface IDossierManagementServiceProxy : IServiceProxyBase
	{
		#region Methods

		/// <summary>
		/// Deletes the dossier.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns response status
		/// </returns>
		string DeleteDossier(DeleteDossierRequest requestData);

		/// <summary>
		/// Saves the documents in dossier.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns Response
		/// </returns>
		AddDocumentInDossierResponse SaveDocumentsInDossier(SaveDocumentInDossierRequest requestData);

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
		ExistingDossiersData GetExistingDossiersList(int userId, long? excludedDossierId, bool isCollection, bool isOnlyNoteMove);

		/// <summary>
		/// Gets the dossier list.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns Dossier response
		/// </returns>
		DossierResponse GetDossierList(DossierListRequest requestData);

		/// <summary>
		/// Gets the dossier preview.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Return dossier preview response model
		/// </returns>
		DossierPreviewResponse GetDossierPreview(DossierPreviewRequest requestData);

		/// <summary>
		/// Gets the dossier for update.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <returns>
		/// Returns Change dossier response
		/// </returns>
		ChangeDossierResponse GetDossierForUpdate(int userId, long dossierId);

		/// <summary>
		/// Updates the dossier.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns Status
		/// </returns>
		string UpdateDossier(ChangeDossierRequest requestData);

		/// <summary>
		/// Updates the share dossier.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns response status
		/// </returns>
		string UpdateShareDossier(UpdateShareDossier requestData);

		/// <summary>
		/// Deletes the dossier document.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns response status
		/// </returns>
		string DeleteDossierDocument(DeleteDocumentRequest requestData);

		/// <summary>
		/// Gets the dossier tag details.
		/// </summary>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns Dossier tag response
		/// </returns>
		DossierTagResponse GetDossierTagDetails(long dossierId, int userId);

		/// <summary>
		/// Saves the dossier tag request.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns response status
		/// </returns>
		string SaveDossierTagRequest(DossierTagRequest requestData);

		/// <summary>
		/// Gets the shared dossier details.
		/// </summary>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <param name="companyId">The company identifier.</param>
		/// <returns>
		/// Returns Shared dossier response
		/// </returns>
		SharedDossierResponse GetSharedDossierDetails(long dossierId, int companyId);

		/// <summary>
		/// Saves the shared dossier request.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns Save shared dossier response
		/// </returns>
		SaveSharedDossierResponse SaveSharedDossierRequest(SharedDossierRequest requestData);

		/// <summary>
		/// Gets the dossier owner information.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns List
		/// </returns>
		ICollection<DossierOwnerResponse> GetDossierOwnerInformation(DossierOwnerRequest requestData);

		/// <summary>
		/// Changes the dossier owner.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns response status
		/// </returns>
		string ChangeDossierOwner(ChangeDossierOwnerRequest requestData);

		/// <summary>
		/// Gets the document tag details.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns Document tag response
		/// </returns>
		DocumentTagResponse GetDocumentTagDetails(DocumentTagRequest requestData);

		/// <summary>
		/// Saves the document tag.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns response status
		/// </returns>
		string SaveDocumentTag(DocumentTagRequest requestData);

		/// <summary>
		/// Creates the new dossier.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns status
		/// </returns>
		CreateDossierResponse CreateNewDossier(DossierRequest requestData);

		/// <summary>
		/// Gets the dossier delete options.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns response with delete options
		/// </returns>
		DeleteDossierResponse GetDossierDeleteOptions(DeleteDossierRequest requestData);

		/// <summary>
		/// Sends the newsletter.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns Boolean
		/// </returns>
		string SendNewsletter(SendNewsletterRequest requestData);

		/// <summary>
		/// Exports the dossier.
		/// </summary>
		/// <param name="dossierPdfExportRequest">The dossier PDF export request.</param>
		string ExportDossier(DossierPdfExportRequest dossierPdfExportRequest);

		/// <summary>
		/// Moves the dossier document.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>Return the status</returns>
		string MoveDossierDocument(MoveDossierDocumentRequest requestData);

		/// <summary>
		/// Moves to sub dossier.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>Returns true if success; otherwise false.</returns>
		bool MoveToSubDossier(MoveDossierDocumentRequest requestData);

		/// <summary>
		/// Gets the dossiers.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>Returns list of dossiers</returns>
		Dictionary<long, string> GetDossiers(int userId);

		/// <summary>
		/// Adds the dossiers on homepage.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Return add dossier on homepage response model class
		/// </returns>
		AddDossierOnHomepageResponse CheckHomepageStatusForDossiers(AddDossierOnHomepageRequest requestData);

		/// <summary>
		/// Adds the selected dossiers on homepage.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Return status
		/// </returns>
		string AddDossiersOnHomepage(AddDossierOnHomepageRequest requestData);

		/// <summary>
		/// Removes the dossier from homepage.
		/// </summary>
		/// <param name="removeDossierFromHomepageRequest">The remove dossier from homepage request.</param>
		/// <returns>Return status of removing dossier from homepage.</returns>
		string RemoveDossierFromHomepage(RemoveDossierFromHomepageRequest removeDossierFromHomepageRequest);

		/// <summary>
		/// Confirms the dossier sharing.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns status
		/// </returns>
		string ConfirmDossierShareRequest(ConfirmShareRequest requestData);

		/// <summary>
		/// Grants the dossier share request.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns status
		/// </returns>
		string GrantDossierShareRequest(GrantDossierShareRequest requestData);

		/// <summary>
		/// Shares the documents.
		/// </summary>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <returns>
		/// Returns status
		/// </returns>
		string ShareDocuments(long dossierId);
		/// <summary>
		/// Gets the dossier sharing informations.
		/// </summary>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <param name="userId">The user identifier.</param>
		/// <returns></returns>
		SharingInformation GetSharingInformation(long dossierId, int userId);

		/// <summary>
		/// Validates the dossier.
		/// </summary>
		/// <param name="shareViaLinkRequest">The share via link request data</param>
		/// <returns>Returns ShareViaLinkResponse contains valid dossierId and status </returns>
		ShareViaLinkResponse SaveContentInDossier(ShareViaLinkRequest shareViaLinkRequest);

		/// <summary>
		/// Gets the dossier option.
		/// </summary>
		/// <param name="request">The dossier option request.</param>
		/// <returns>
		/// Returns dossier option response 
		/// </returns>
		DossierOptionResponse GetDossierOption(DossierOptionRequest request);

		/// <summary>
		/// Gets the dossier result option.
		/// </summary>
		/// <param name="dossierResultOptionRequest">The dossier result option request.</param>
		/// <returns>Returns dossier result option response.</returns>
		DossierResultOptionResponse GetDossierResultOption(DossierResultOptionRequest dossierResultOptionRequest);

		/// <summary>
		/// Gets the last dossier identifier by user identifier.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>Return dossier id.</returns>
		long GetLastDossierIdByUserId(int userId);

		/// <summary>
		/// Gets the dossier names.
		/// </summary>
		/// <param name="searchText">The search text.</param>
		/// <param name="userId">The user identifier.</param>
		/// <param name="companyId">The company identifier.</param>
		/// <returns>Returns dossier name list</returns>
		ICollection<string> GetDossierNames(string searchText, int userId, int companyId);

		/// <summary>
		/// Gets the existing dossiers summary.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <param name="excludedDossierId">The excluded dossier identifier.</param>
		/// <param name="isOnlyNoteMove">if set to <c>true</c> it is only note move.</param>
		/// <returns>
		/// Returns Existing dossiers summary
		/// </returns>
		ExistingDossiersSummary GetExistingDossiersSummary(int userId, long? excludedDossierId, bool isOnlyNoteMove);

		/// <summary>
		/// Changes the dossier owner by admin.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>Return dossier owner updated detail</returns>
		ChangeDossierOwnerResponse ChangeDossierOwnerByAdmin(ChangeDossierOwnerRequest requestData);

		/// <summary>
		/// Gets the collection navigation filters.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns collection navigation filter list.
		/// </returns>
		ICollection<CollectionNavigationFilterDetail> GetCollectionNavigationFilters(int userId);

		#endregion
	}
}