using System.Collections.Generic;

namespace LI.Data.Repository.Awareness
{
    /// <summary>
    /// Interface for the alert pre selection profile mapping repository.
    /// </summary>
    public interface IAlertPreSelectionProfileMappingRepository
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
        /// Gets the custom filter ids.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns custom filter ids
        /// </returns>
        ICollection<int> GetCustomFilterIds(int alertId);

        /// <summary>
        /// Deletes the custom filter mappings.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="customFilterIds">The custom filter ids.</param>
        void DeleteCustomFilterMappings(int alertId, ICollection<int> customFilterIds);

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Deletes the by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteByUserId(ICollection<int> userIds);

        /// <summary>
        /// Deletes the pre selection mapping.
        /// </summary>
        /// <param name="userIds">The company ids.</param>
        void DeleteCustomFilterMappingByUserId(ICollection<int> userIds);

        /// <summary>
        /// Deletes the alert custom filter mapping.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        void DeleteAlertCustomFilterMapping(int alertId);

        /// <summary>
        /// Saves the alert custom filter mapping.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="customFilterIds">The custom filter ids.</param>
        void SaveAlertCustomFilterMapping(int alertId, ICollection<int> customFilterIds);

        /// <summary>
        /// Deletes the custom filter mapping.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="profileId">The profile identifier.</param>
        void DeleteCustomFilterMapping(int alertId, int profileId);
        
        /// <summary>
        /// Deletes the alert preSelection profile mapping.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="profileId">The profile identifier.</param>
        void DeleteAlertPreSelectionProfileMapping(int alertId, int profileId);

        #endregion
    }
}