using LI.Data.Entity;
using System;
using System.Collections.Generic;
using System.Data;

namespace LI.Data.Repository.PersonalHomepage
{
    /// <summary>
    /// Interface for the newsletter recipient.
    /// </summary>
    public interface IHomepageDossierRepository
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
        /// Deletes the specified user identifier.
        /// Employee is moved to another company
        /// Delete all previous company homepage dossier access 
        /// Delete home page dossier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Retruns true if successfully deleted data else false.</returns>
        bool Delete(int userId);

        /// <summary>
        /// Deletes the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        void Delete(int userId, long dossierId);

        /// <summary>
        /// Deletes the specified dossier identifier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        void Delete(long dossierId);

        /// <summary>
        /// Deletes the by department.
        /// Employee is moved to another department of the same company
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="department">The department.</param>
        /// <returns>Retruns true if successfully deleted data else false.</returns>
        bool DeleteByDepartment(int userId, string department);

        /// <summary>
        /// Deletes by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Deletes by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteByUserId(ICollection<int> userIds);

        /// <summary>
        /// Removes the unpinned homepage dossier suggestion.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        void RemoveUnpinnedHomepageDossierSuggestion(int userId);

        /// <summary>
        /// Gets the dossiers.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Dossiers list.
        /// </returns>
        DataSet GetDossiers(int userId);

        /// <summary>
        /// Gets the newly added document count.
        /// </summary>
        /// <param name="dossierDocumentId">The dossier document identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="fromDate">The from date.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return Newly added document count.
        /// </returns>
        int GetNewlyAddedDocumentCount(long dossierDocumentId, long dossierId, DateTime? fromDate, int userId);

        /// <summary>
        /// Updates the dossier last search date.
        /// </summary>
        /// <param name="homepageDossier">The homepage dossier.</param>
        void UpdateDossierLastSearchDate(HomepageDossier homepageDossier);

        /// <summary>
        /// Deletes the dossier homepage.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteDossierByUserId(ICollection<int> userIds);

        /// <summary>
        /// Gets the added dossier on homepage count.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return dossier count which are added to personal home page
        /// </returns>
        int GetAddedDossierOnHomepageCount(int userId);

        /// <summary>
        /// Adds the dossier on homepage.
        /// </summary>
        /// <param name="homepageDossier">The homepage dossier.</param>
        void AddDossierOnHomepage(HomepageDossier homepageDossier);

        /// <summary>
        /// Adds the dossiers on homepage.
        /// </summary>
        /// <param name="homepageDossiers">The homepage dossiers.</param>
        void AddMultipleDossiersOnHomepage(ICollection<HomepageDossier> homepageDossiers);

        /// <summary>
        /// Adds the dossier on homepage from template.
        /// </summary>
        /// <param name="userIds">The userIds identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="subDossierId">The sub dossier identifier.</param>
        /// <param name="maxLimitForDossier">The maximum limit for dossier.</param>
        /// <returns>
        /// Return userIds
        /// </returns>
        ICollection<int> AddDossierOnHomepageFromTemplate(ICollection<int> userIds, long dossierId, long? subDossierId, int maxLimitForDossier);

        /// <summary>
        /// Deletes the homepage dossier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        void DeleteHomepageDossier(int userId);

        /// <summary>
        /// Changes the pinned dossier status of personal homepage.
        /// </summary>
        /// <param name="homepageDossier">The homepage dossier.</param>
        void ChangePinnedDossierStatusOfPersonalHomepage(HomepageDossier homepageDossier);

        /// <summary>
        /// Gets the added unpinned dossier on homepage count.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns></returns>
        int GetAddedUnpinnedDossierOnHomepageCount(int userId);

        /// <summary>
        /// Determines whether is dossier exist on homepage
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="subDossierId">The sub dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns true if dossier exists on homepage else false</returns>
        bool IsDossierExistOnHomepage(long dossierId, long? subDossierId, int userId);

        /// <summary>
        /// Updates the dossier on homepage.
        /// </summary>
        /// <param name="homepageDossier">The homepage dossier.</param>
        void UpdateDossierOnHomepage(HomepageDossier homepageDossier);

        /// <summary>
        /// Updates the unpinned item.
        /// </summary>
        /// <param name="homepageDossier">The homepage dossier.</param>
        void UpdateUnpinnedItem(HomepageDossier homepageDossier);

        /// <summary>
        /// Determines whether [is un pinned dossier deleted] [the specified homepage dossier].
        /// </summary>
        /// <param name="homepageDossier">The homepage dossier.</param>
        /// <returns>Returns the status of deleted dossier exist or not.</returns>
        bool IsUnpinnedDossierDeleted(HomepageDossier homepageDossier);

        /// <summary>
        /// Removes the unused unpinned dossier items.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns the list of all removal homepage dossier Ids.</returns>
        ICollection<long> RemoveUnusedUnpinnedDossierItems(int userId);

        /// <summary>
        /// Gets the homepage dossier identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>Returns the homepage dossier Id.</returns>
        int GetHomepagePinnedDossierId(int userId, long dossierId);

        /// <summary>
        /// Gets the dossier on homepage count.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns></returns>
        int GetDossierOnHomepageCount(int userId);

        /// <summary>
        /// Delete by sub dossier document identifier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="subDossierDocId">The sub dossier document identifier.</param>
        void DeleteBySubDossierDocId(long dossierId, long subDossierDocId);

        #endregion
    }
}