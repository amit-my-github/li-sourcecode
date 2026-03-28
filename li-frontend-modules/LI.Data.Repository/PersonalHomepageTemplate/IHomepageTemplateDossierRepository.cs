using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System.Collections.Generic;
using System.Data;

namespace LI.Data.Repository.PersonalHomepageTemplate
{
    /// <summary>
    /// Interface for the homepage template dossier repository.
    /// </summary>
    public interface IHomepageTemplateDossierRepository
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
        /// Adds the homepage template dossier.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        void AddHomepageTemplateDossier(HomepageTemplateDossier requestData);

        /// <summary>
        /// Deletes the homepage template dossier.
        /// </summary>
        /// <param name="homepageTemplateDossierId">The homepage template dossier identifier.</param>
        void DeleteHomepageTemplateDossier(int homepageTemplateDossierId);

        /// <summary>
        /// Gets the homepage template dossier list.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns homepage template dossier list
        /// </returns>
        DataSet GetHomepageTemplateDossierList(int homepageTemplateId, int companyId);

        /// <summary>
        /// Gets the add to homepage template dossier list.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns homepage template dossier list to add on home page
        /// </returns>
        DataSet GetAddToHomepageTemplateDossierList(HomepageTemplateDossierDTO request);

        /// <summary>
        /// Gets the dossiers count added on homepage template.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Returns count of total dossiers added on home page template
        /// </returns>
        int GetDossiersCountAddedOnHomepageTemplate(int homepageTemplateId);

        /// <summary>
        /// Gets the add to dossiers count.
        /// </summary>
        /// <param name="dossierIds">The dossier ids.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns dossier count
        /// </returns>
        int GetAddToDossiersCount(ICollection<long> dossierIds, int companyId);

        /// <summary>
        /// Gets the delete dossier count check.
        /// </summary>
        /// <param name="dossierIds">The dossier ids.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="homepageTemplateDossierId">The homepage template dossier identifier.</param>
        /// <returns>
        /// Returns dossier count
        /// </returns>
        int GetDeleteDossierCountCheck(ICollection<long> dossierIds, int companyId, int homepageTemplateDossierId);

        /// <summary>
        /// Check whether dossier already added.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns true if added else return false
        /// </returns>
        bool IsDossierAlreadyAdded(HomepageTemplateDossier requestData);

        /// <summary>
        /// Deletes by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Deletes the specified dossier identifier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        void Delete(long dossierId);

        /// <summary>
        /// Deletes the dossier by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteDossierByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Deletes the dossier by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteDossierByUserId(ICollection<int> userIds);

        /// <summary>
        /// Deletes the by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteByUserId(ICollection<int> userIds);

        /// <summary>
        /// Delete by sub dossier document identifier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="subDossierDocId">The sub dossier document identifier.</param>
        void DeleteBySubDossierDocId(long dossierId, long subDossierDocId);

        #endregion
    }
}
