using LI.Data.Entity;
using System.Collections.Generic;

namespace LI.Data.Repository.Awareness
{
    /// <summary>
    /// Interface for the share alert dept repository.
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Dept")]
    public interface IShareAlertDeptRepository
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
        /// Deletes the by alert identifier.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        void DeleteByAlertId(int alertId);

        /// <summary>
        /// Adds the specified shared alert departments.
        /// </summary>
        /// <param name="sharedAlertDepartments">The shared alert departments.</param>
        void Add(ICollection<ShareAlertDept> sharedAlertDepartments);

        /// <summary>
        /// Gets the shared alert departments.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns shared alert department details
        /// </returns>
        ICollection<Entity.DTO.ShareAlertDepartmentDTO> GetSharedAlertDepartments(int alertId);

        /// <summary>
        /// Deletes the department sharing.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteDepartmentSharing(ICollection<int> userIds);


        #endregion
    }
}
