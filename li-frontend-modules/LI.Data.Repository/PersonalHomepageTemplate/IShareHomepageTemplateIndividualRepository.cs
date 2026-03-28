using System.Collections.Generic;

namespace LI.Data.Repository.PersonalHomepageTemplate
{
    /// <summary>
    /// Interface for the share homepage template individual repository.
    /// </summary>
    public interface IShareHomepageTemplateIndividualRepository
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
        /// Add share homepage template individual.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="userId">The user identifier.</param>
        void AddShareHomepageTemplateIndividual(int homepageTemplateId, int userId);

        /// <summary>
        /// Edits the share homepage template individual.
        /// </summary>
        /// <param name="shareHomepageTemplateIndividualsId">The share homepage template individuals identifier.</param>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="userId">The user identifier.</param>
        void EditShareHomepageTemplateIndividual(int shareHomepageTemplateIndividualsId, int homepageTemplateId, int userId);

        /// <summary>
        /// Deletes the share homepage template individual.
        /// </summary>
        /// <param name="shareHomepageTemplateIndividualsId">The share homepage template individuals identifier.</param>
        void DeleteShareHomepageTemplateIndividual(int shareHomepageTemplateIndividualsId);

        /// <summary>
        /// Gets the shared homepage template individual user list.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Return userid list
        /// </returns>
        ICollection<int> GetSharedHomepageTemplateIndividualUserList(int homepageTemplateId);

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

        #endregion
    }
}
