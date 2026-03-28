using LI.Core.Common.Enums;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.CodeAnalysis;

namespace LI.Data.Repository.Dossier
{
    /// <summary>
    /// Interface for the dossier repository.
    /// </summary>
    public interface IDossierRepository
    {
        #region Properties

        /// <summary>
        /// Gets or sets the connection string.
        /// </summary>
        /// <value>
        /// The connection string.
        /// </value>
        string ConnectionString { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Deletes the archive dossier by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteArchiveDossierByUserId(ICollection<int> userIds);

        /// <summary>
        /// Gets the name of the dossier owner.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns></returns>
        string GetDossierOwnerName(long dossierId);

        /// <summary>
        /// Gets the type of the dossier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The dossier identifier.</param>
        /// <param name="type">The dossier identifier.</param>
        /// <returns>
        /// Returns dossier type.
        /// </returns>
        int GetNewOwnerUserId(long dossierId, int userId, string type);

        /// <summary>
        /// Deletes the specified dossier identifier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        void DeletePermanent(long dossierId);

        /// <summary>
        ///  Change Dossier OwnerInformation the specified dossier identifier.
        /// </summary>
        /// <param name="newOwnerUserId">The dossier identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        void ChangeOwnerInformation(int newOwnerUserId, long dossierId);

        /// <summary>
        /// Change dossier is shared.
        /// </summary>
        /// <param name="dossierId">The dossier id.</param>
        bool CheckDossierIsShared(long dossierId);

        /// <summary>
        /// Updates the type of the dossier sharing.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="applyNewSharingType">Type of the apply new sharing.</param>
        /// <param name="privateSharingType">Type of the private sharing.</param>
        void UpdateDossierSharingType(long dossierId, int applyNewSharingType, int privateSharingType);

        /// <summary>
        /// Gets the accessible dossiers.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierIds">The dossier ids.</param>
        /// <param name="dossierAuthorizationMode">The dossier authorization mode.</param>
        /// <returns>
        /// Returns accessible dossiers
        /// </returns>
        DataSet GetAccessibleDossiers(int userId, ICollection<long> dossierIds, DossierAuthorizationMode dossierAuthorizationMode);

        /// <summary>
        /// Gets the pending notes.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="noteIds">The note ids.</param>
        /// <returns>Returns pending dossier note</returns>
        DataSet GetPendingNotes(long dossierId, int userId, ICollection<long> noteIds);

        /// <summary>
        /// Gets the dossier owner email.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Dossier owner email address
        /// </returns>
        AppUser GetDossierOwnerInformation(long dossierId);

        /// <summary>
        /// Gets the name of the dossier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Get dossier name
        /// </returns>
        string GetDossierName(long dossierId);

        /// <summary>
        /// Gets the shared pado list by user ids.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Pado")]
        DataSet GetSharedPadoListByUserIds(ICollection<int> userIds);

        /// <summary>
        /// Gets the dossier notes.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        DataSet GetDossierNotes(int dossierId, int userId);

        /// <summary>
        /// Deletes the dossiers.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierIds">The dossier ids.</param>
        void DeleteDossiers(int userId, ICollection<long> dossierIds);

        /// <summary>
        /// Checks the type of the dossier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>return true when dossier is collection type otherwise false </returns>
        bool IsDossierCollectionType(long dossierId);

        /// <summary>
        /// Gets the dossier overview report data.
        /// </summary>
        /// <param name="dossierOverviewReport">The dossier overview report.</param>
        /// <returns>
        /// Returns dossier overview data along with total count
        /// </returns>
        DataSet GetDossierOverviewReportData(DossierOverviewReportCriteria dossierOverviewReport);

        /// <summary>
        /// Changes the dossier owner on delete.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="newOwnerId">The new owner identifier.</param>
        /// <param name="dossierIds">The dossier ids.</param>
        void ChangeDossierOwnerOnDelete(int userId, int newOwnerId, ICollection<long> dossierIds);

        /// <summary>
        /// Gets the external dossier data.
        /// </summary>
        /// <param name="externalDossierCriteria">The external dossier overview report.</param>
        /// <returns>
        /// Returns external dossier data along with total count
        /// </returns>
        DataSet GetExternalDossierData(ExternalDossierReportCriteria externalDossierCriteria);

        /// <summary>
        /// Gets the related dossiers.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>
        /// Returns related dossiers
        /// </returns>
        DataSet GetRelatedDossiers(int userId, string documentId);

        /// <summary>
        /// Gets the dossier information.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns dossier information
        /// </returns>
        DossierDTO GetDossierInformation(long dossierId);

        /// <summary>
        /// Gets the owner company identifier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns owner companyid
        /// </returns>
        int GetOwnerCompanyId(long dossierId);

        /// <summary>
        /// Validdates the dossier.
        /// </summary>
        /// <param name="dossier">The dossier.</param>
        /// <returns>Returns the valid doosier id</returns>
        long GetDossierByNameOrId(Entity.Dossier dossier);

        /// <summary>
        /// Updates the dossier.
        /// </summary>
        /// <param name="dossier">The dossier.</param>
        /// <returns>Returns true if dossier updated else false.</returns>
        bool UpdateDossier(Entity.Dossier dossier);

        /// <summary>
        /// Gets the user collections.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns collection
        /// </returns>
        DataSet GetUserCollections(int userId);

        /// <summary>
        /// Gets the collection detail.
        /// </summary>
        /// <param name="collectionId">The collection identifier.</param>
        /// <returns>
        /// Returns collection detail
        /// </returns>
        ICollection<DossierDocDTO> GetCollectionDetail(ICollection<long> collectionId);

        /// <summary>
        /// Gets the sub dossier details.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns sub dossier details
        /// </returns>
        ICollection<DossierDocDTO> GetSubDossierDetails(long dossierId);

        /// <summary>
        /// Gets the sub dossier details.
        /// </summary>
        /// <param name="subDossierIds">The sub dossier ids.</param>
        /// <returns>Returns sub dossier details</returns>
        DataSet GetSubDossierDetails(ICollection<long> subDossierIds);

        /// <summary>
        /// Gets the dossier sharing informations.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns dossier
        /// </returns>
        DossierDTO GetSharingInformation(long dossierId);

        /// <summary>
        /// Totals the dossiers by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns total number of dossiers w.r.t user id</returns>
        int TotalDossiersByUserId(int userId);

        /// <summary>
        /// Creates the new dossier.
        /// </summary>
        /// <param name="dossier">The dossier.</param>
        /// <returns>Return the new create dossier id</returns>
        long CreateNewDossier(Entity.Dossier dossier);

        /// <summary>
        /// Gets the add to homepage dossiers.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns add to homepage dossiers.
        /// </returns>
        DataSet GetAddToHomepageDossiers(int userId, int companyId);

        /// <summary>
        /// Gets the type of the dossier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns dossier type.
        /// </returns>
        string GetDossierType(long dossierId);

        /// <summary>
        /// Gets the dossier preview information.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns dataset containing the information of dossier</returns>
        DataSet GetDossierPreviewInformation(long dossierId, int userId, int companyId);

        /// <summary>
        /// Gets the dossier access rights.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>Returns the dossier access right</returns>
        string GetDossierAccessRights(int userId, long dossierId);

        /// <summary>
        /// Checks the shared dossier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns the number of shared dossier (approved) with respect to given dossier identifer and user identifier
        /// </returns>
        int CheckSharedDossier(int userId, long dossierId);

        /// <summary>
        /// Gets the parent news letter identifier by dossier identifier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>Returns the parent news letter id by given dossier id</returns>
        long? GetParentNewsletterIdByDossierId(long dossierId);

        /// <summary>
        /// Gets the sub dossier items.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>Return dataset containing sub dossier with respect to dossier id</returns>
        DataSet GetSubDossiers(long dossierId);

        /// <summary>
        /// Gets the existing dossiers.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="excludedDossierId">The excluded dossier identifier.</param>
        /// <param name="isCollection">if collection then true else false</param>
        /// <param name="isOnlyNoteMove">if set to <c>true</c> [is only note move].</param>
        /// <returns>Returns data set of existing dossiers and sub dossier with respect to given user identifier</returns>
        DataSet GetExistingDossiers(int userId, long? excludedDossierId, bool isCollection, bool isOnlyNoteMove);

        /// <summary>
        /// Gets the dossier details.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns dossier details with respect to given dossier id and user id</returns>
        DataSet GetDossierDetails(long dossierId, int userId);

        /// <summary>
        /// Gets the sub dossier detail.
        /// </summary>
        /// <param name="subDossierDocumentId">The sub dossier document identifier.</param>
        /// <returns>Return dossier header detail.</returns>
        DataSet GetSubDossierDetail(long subDossierDocumentId);

        /// <summary>
        /// Gets the user dossiers.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="selectedDossierIds">The selected dossier ids.</param>
        /// <returns>
        /// Returns user's dossiers in data set.
        /// </returns>
        DataSet GetUserDossiers(int userId, ICollection<long> selectedDossierIds);

        /// <summary>
        /// Deletes the specified dossier identifier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        void Delete(long dossierId);

        /// <summary>
        /// Deletes the archive dossiers.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        void DeleteArchiveDossiers(long dossierId);

        /// <summary>
        /// Gets the dossier headers.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>Returns dossier header with respect to dossier id.</returns>
        DataSet GetDossierHeaders(long dossierId);

        /// <summary>
        /// Gets the dossier option information.
        /// </summary>
        /// <param name="dossierIds">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Data set</returns>
        DataSet GetDossierOptionInformation(ICollection<long> dossierIds, int userId);


        /// <summary>
        /// Gets the count of dossiers by user identifier.
        /// </summary>
        /// <returns>
        /// Returns total number of dossiers by user id
        /// </returns>
        int GetCountOfDossiersByUserId(int userId);

        /// <summary>
        /// Gets the dossier document count.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>Returns total number of sub dossier and document in given dossier id</returns>
        int GetSubDossierDocumentCount(long dossierId);

        /// <summary>
        /// Updates the newsletter detail.
        /// </summary>
        /// <param name="dossier">The dossier.</param>
        void UpdateNewsletterDetail(Entity.Dossier dossier);

        /// <summary>
        /// Gets the dossier for newsletter.
        /// </summary>
        /// <param name="dossierIds">The dossier ids.</param>
        /// <returns>Returns data set with required values</returns>
        DataSet GetDossierForNewsletter(ICollection<long> dossierIds);

        /// <summary>
        /// Gets the last dossier identifier by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return dossier id
        /// </returns>
        long GetLastDossierIdByUserId(int userId);

        /// <summary>
        /// Gets the email address of the user.
        /// </summary>
        /// <param name="userId">The userid identifier.</param>
        /// <returns>
        /// Returns user email address.
        /// </returns>
        string GetUserEmailAddressByUserId(int userId);

        /// <summary>
        /// Gets the dossier information.
        /// </summary>
        /// <param name="userId">The dossier identifier.</param>
        /// <returns>
        /// Returns dossier information
        /// </returns>
        ICollection<DossierDTO> GetDossierInformationByUserId(int userId);

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteExternalDossierEmailByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteDossierByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Deletes the user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteByUserId(ICollection<int> userIds);

        /// <summary>
        /// Deletes the delete archiveDossier By CompanyId.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteArchiveDossierByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Deletes the dossier by archive created by.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteDossierByArchiveCreatedBy(ICollection<int> userIds);

        /// <summary>
        /// Updates the dossier last change date.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        void UpdateDossierLastChangeDate(long dossierId);

        /// <summary>
        /// Gets the dossier information.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Return the dossier information.
        /// </returns>
        DossierDTO GetDossierInfo(long dossierId);

        /// <summary>
        /// Gets the structured dossier data.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns the structured dossier data.
        /// </returns>
        DataSet GetStructuredDossierData(long dossierId);

        /// <summary>
        /// Updates the use BCC to send newsletter.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="useBccToSendNewsletter">if set to true use BCC to send newsletter else false</param>
        void UpdateUseBccToSendNewsletter(long dossierId, bool useBccToSendNewsletter);

        /// <summary>
        /// Gets the dossier use BCC to send newsletter.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns></returns>
        bool GetDossierUseBccToSendNewsletter(long dossierId);

        /// <summary>
        /// Gets the dossier count by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns dossier count for user</returns>
        int GetDossierCountByUserId(int userId);

        /// <summary>
        /// Gets the dossiers for admin.
        /// </summary>
        /// <param name="dossierIds">The dossier ids.</param>
        /// <returns>
        /// Returns dataSet containing dossiers information
        /// </returns>
        DataSet GetDossiersForAdmin(ICollection<long> dossierIds);

        /// <summary>
        /// Gets the dossiers for user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="pageIndex">Index of the page.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="typeClause">The type clause.</param>
        /// <param name="sharingTypeClause">The sharing type clause.</param>
        /// <param name="sortByClause">The sort by clause.</param>
        /// <param name="dossierNameClause">The dossier name clause.</param>
        /// <param name="tagNameClause">The tag name clause.</param>
        /// <param name="ownerNameClause">The owner name clause.</param>
        /// <param name="dossierTypeClause">The dossier type clause.</param>
        /// <param name="parentNewsletterId">The parent newsletter identifier.</param>
        /// <returns>
        /// Returns the dossiers for user.
        /// </returns>
        DataSet GetDossiersForUser(int userId, int companyId, int pageIndex, int pageSize, string typeClause, string sharingTypeClause, string sortByClause, string dossierNameClause, string tagNameClause, string ownerNameClause, string dossierTypeClause, long? parentNewsletterId);

        /// <summary>
        /// Gets the dossier names.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns list of dossier names for specific user</returns>
        ICollection<string> GetDossierNames(string searchText, int userId, int companyId);

        /// <summary>
        /// Determines whether it allows deletion after newsletter sent for the specified dossier identifier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// <c>true</c> if it allows deletion after newsletter sent for the specified dossier identifier; otherwise, <c>false</c>.
        /// </returns>
        bool IsAllowDeletionAfterNewsletterSent(long dossierId);

        /// <summary>
        /// Gets the sub dossier data.
        /// </summary>
        /// <param name="subDossierId">The sub dossier identifier.</param>
        /// <returns>
        /// Returns sub dossier data
        /// </returns>
        DossierDocDTO GetSubDossierData(long subDossierId);

        /// <summary>
        /// Gets the dossiers.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Get dossier list of particular user 
        /// </returns>
        Dictionary<long, string> GetDossiers(int userId);

        /// <summary>
        /// Gets the dossiers.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierIds">The dossier ids.</param>
        /// <returns>Returns dataSet containing dossiers information</returns>
        DataSet GetDossiers(int userId, ICollection<long> dossierIds);

        /// <summary>
        /// Gets the alerts.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>Returns details of mapped alerts</returns>
        ICollection<AlertDTO> GetAlerts(int userId, long dossierId);

        /// <summary>
        /// Gets the dossier names with identifier.
        /// </summary>
        /// <param name="dossierIds">The dossier ids.</param>
        /// <returns>Returns dossier names with Id</returns>
        IDictionary<long, string> GetDossierNamesWithId(ICollection<long> dossierIds);

        /// <summary>
        /// Updates the dossier owner information.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="newOwnerId">The new owner identifier.</param>
        /// <param name="mappedAlertIds">The mapped alert ids.</param>
        /// <param name="isPreventShareAccessToOldOwner">set to <c>true</c> if it prevents share access to old owner.</param>
        void UpdateDossierOwnerInformation(long dossierId, int userId, int newOwnerId, ICollection<int> mappedAlertIds, bool isPreventShareAccessToOldOwner);

        /// <summary>
        /// Gets the existing dossiers count.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="excludedDossierId">The excluded dossier identifier.</param>
        /// <param name="isOnlyNoteMove"> set to <c>true</c> if it is only note move.</param>
        /// <returns>
        /// Returns existing dossiers count
        /// </returns>
        int GetExistingDossiersCount(int userId, long? excludedDossierId, bool isOnlyNoteMove);

        /// <summary>
        /// Gets the existing bookshelf count.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="excludedDossierId">The excluded dossier identifier.</param>
        /// <param name="isOnlyNoteMove">if set to <c>true</c> it is only note move.</param>
        /// <returns>
        /// Returns existing bookshelf count
        /// </returns>
        int GetExistingBookshelfCount(int userId, long? excludedDossierId, bool isOnlyNoteMove);

        /// <summary>
        /// Gets the home page dossiers.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Return the home page dossiers</returns>
        ICollection<HomepageDossierDTO> GetHomepageDossiers(int userId);

        /// <summary>
        /// Gets the dossiers.
        /// </summary>
        /// <param name="dossierIds">The dossier identifiers</param>
        /// <returns>Return the dossiers</returns>
        ICollection<DossierDTO> GetDossiersById(ICollection<long> dossierIds);

        /// <summary>
        /// Gets the departments.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns list of departments.
        /// </returns>
        DataSet GetDepartments(int companyId, long dossierId);

        /// <summary>
        /// Gets the current tags.
        /// </summary>
        /// <param name="documentIds">The document ids.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>Returns dataSet</returns>
        DataSet GetCurrentTags(ICollection<string> documentIds, long dossierId);

        /// <summary>
        /// Gets the other tags.
        /// </summary>
        /// <param name="documentIds">The document ids.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="excludeTagIds">The exclude tag ids.</param>
        /// <returns>Returns dataSet</returns>
        DataSet GetOtherTags(ICollection<string> documentIds, long dossierId, ICollection<long> excludeTagIds);

        /// <summary>
        /// Gets the dossier documents.
        /// </summary>
        /// <param name="documentIds">The document ids.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>Returns the dossier doc Ids</returns>
        DataSet GetDossierDocuments(ICollection<string> documentIds, long dossierId);

        /// <summary>
        /// Checks the name of the tag.
        /// </summary>
        /// <param name="tagName">Name of the tag.</param>
        /// <returns>Returns Tag id</returns>
        long CheckTagName(string tagName);

        /// <summary>
        /// Inserts the new tag.
        /// </summary>
        /// <param name="tagId">The tag identifier.</param>
        /// <param name="dossDocId">The doss document identifier.</param>
        /// <param name="tagName">Name of the tag.</param>
        /// <returns>
        /// Returns tag identifier.
        /// </returns>
        long InsertNewTag(long tagId, long dossDocId, string tagName);

        /// <summary>
        /// Performs the existing checked tags operation.
        /// </summary>
        /// <param name="tagId">The tag identifier.</param>
        /// <param name="dossDocId">The doss document identifier.</param>
        void PerformExistingCheckedTagsOperation(long tagId, long dossDocId);

        /// <summary>
        /// Performs the existing not checked tags operation.
        /// </summary>
        /// <param name="tagIdValue">The tag identifier value.</param>
        /// <param name="dossDocId">The doss document identifier.</param>
        void PerformExistingNotCheckedTagsOperation(long tagIdValue, long dossDocId);

        /// <summary>
        /// Gets the documents added in dossier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="documentIds">The document ids.</param>
        /// <returns>Return document added dossier</returns>
        DataSet GetDocumentsAddedInDossier(int userId, ICollection<string> documentIds);

        /// <summary>
        /// Determines whether is enable sharing with external company the specified dossier identifier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        ///   Return true,if is enable sharing with external company otherwise return false.
        /// </returns>
        bool IsEnableSharingWithExternalCompany(long dossierId);

        /// <summary>
        /// Gets the dossier owner detail by dossier identifier.
        /// </summary>
        /// <param name="dossierIds">The dossier ids.</param>
        /// <returns>Return owner detail</returns>
        DossierDTO GetDossierOwnerDetailByDossierId(ICollection<long> dossierIds);

        /// <summary>
        /// Gets the user identifier by dossier identifier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>Return userId</returns>
        int GetUserIdByDossierId(long dossierId);

        /// <summary>
        /// Gets the dossier details by dossier identifier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns dossier details.
        /// </returns>
        DossierDTO GetDossierDetailsByDossierId(long dossierId);

        /// <summary>
        /// Updates the last newsletter sent on.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        void UpdateLastNewsletterSentOn(long dossierId);

        /// <summary>
        /// Checks the user with private note from department.
        /// </summary>
        /// <param name="departments">The departments.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Return private note users from removed department
        /// </returns>
        DataSet CheckUserWithPrivateNoteFromDepartment(ICollection<string> departments, long dossierId, int userId, int companyId);

        /// <summary>
        /// Dossiers authorization.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierIds">The dossier ids.</param>
        /// <param name="dossierAuthorizationMode">The dossier authorization mode.</param>
        /// <returns>
        /// true if dossier authorized else false
        /// </returns>
        bool DossierAuthorization(int userId, ICollection<long> dossierIds, DossierAuthorizationMode dossierAuthorizationMode);

        /// <summary>
        /// Gets the removed user identifier with private note.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userIdForRemove">The user identifier for remove.</param>
        /// <returns>
        /// Return private note users as data set
        /// </returns>
        DataSet GetRemovedUserIdWithPrivateNote(int userId, long dossierId, ICollection<int> userIdForRemove);

        /// <summary>
        /// Gets the remove shared user email department.
        /// </summary>
        /// <param name="departments">The departments.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Get shared user email data set from selected department
        /// </returns>
        DataSet GetRemoveSharedUserEmailDepartment(ICollection<string> departments, int userId, int companyId);

        /// <summary>
        /// Gets the shared user email department.
        /// </summary>
        /// <param name="departments">The departments.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Return data set of users from selected department
        /// </returns>
        DataSet GetSharedUserEmailDepartment(ICollection<string> departments, long dossierId, int userId, int companyId);

        /// <summary>
        /// Gets the user email address.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <returns>
        /// Return user email address as data set
        /// </returns>
        DataSet GetUserEmailAddress(ICollection<int> userIds);

        /// <summary>
        /// Gets the user email list.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <returns>
        /// Return user email address as list
        /// </returns>
        ICollection<string> GetUserEmailList(ICollection<int> userIds);

        /// <summary>
        /// Gets the users with private note on remove share.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="removedUserIds">The removed user identifiers.</param>
        /// <returns>
        /// Return private note userId list 
        /// </returns>
        ICollection<int> GetUsersWithPrivateNoteOnRemoveShare(long dossierId, ICollection<int> removedUserIds);

        /// <summary>
        /// Updates the external company sharing status.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="isExternalCompanySharing">true if external company sharing else false.</param>
        void UpdateExternalCompanySharingStatus(long dossierId, bool isExternalCompanySharing);

        /// <summary>
        /// Updates the type of the newsletter distribution access.
        /// </summary>
        /// <param name="newsletterId">The newsletter identifier.</param>
        /// <param name="distributionListType">Type of the distribution list.</param>
        void UpdateNewsletterDistributionAccessType(long newsletterId, int distributionListType);

        /// <summary>
        /// Gets the archive dossiers from past years.
        /// </summary>
        /// <returns>Return the dossiers</returns>
        [SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<DossierDTO> GetArchiveDossiersFromPastYears();

        /// <summary>
        /// Gets the collections.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns collections
        /// </returns>
        DataSet GetCollections(int userId);

        /// <summary>
        /// Gets the collections.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="collectionIds">The collection ids.</param>
        /// <returns>
        /// Return collections
        /// </returns>
        DataSet GetCollections(int userId, ICollection<long> collectionIds);

        /// <summary>
        /// Sets the dossier as private.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        void SetDossierAsPrivate(int userId);

        #endregion
    }
}