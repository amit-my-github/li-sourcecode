using LI.Data.Entity;
using System.Collections.Generic;
using System.Data;

namespace LI.Data.Repository.User
{
    /// <summary>
    /// Interface for the share preselection profile department
    /// </summary>
    public interface ISharePreSelectionProfileDepartmentRepository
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
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        void Delete(int userId);

        /// <summary>
        /// Deletes by custom filter identifier.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        void DeleteByCustomFilterId(int customFilterId);

        /// <summary>
        /// Gets the departments.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns departments.
        /// </returns>
        DataSet GetDepartments(long customFilterId, int companyId);

        /// <summary>
        /// Gets the share pre selection profile department data.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="profileId">The profile identifier.</param>
        /// <returns>
        /// Returns shared preselection profile department data.
        /// </returns>
        DataSet GetSharePreSelectionProfileDepartmentData(int userId, int profileId);

        /// <summary>
        /// Gets the department list.
        /// </summary>
        /// <param name="profileId">The profile identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns department list.
        /// </returns>
        DataSet GetDepartmentList(long profileId, int companyId);

        /// <summary>
        /// Gets the sharing information for pre selection profile.
        /// </summary>
        /// <param name="profileId">The profile identifier.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        DataSet GetSharingInformationForPreSelectionProfile(int profileId);

        /// <summary>
        /// Gets the shared department.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <returns>Return department names</returns>
        ICollection<string> GetSharedDepartment(int customFilterId);

        /// <summary>
        /// Deletes the pre selection profile department.
        /// </summary>
        /// <param name="profileId">The profile identifier.</param>
        void DeletePreSelectionProfileDepartment(int profileId);

        /// <summary>
        /// Saves the specified share pre selection profile department.
        /// </summary>
        /// <param name="sharePreSelectionProfileDepartment">The share pre selection profile department.</param>
        void Save(ICollection<SharePreSelectionProfileDept> sharePreSelectionProfileDepartment);

        #endregion
    }
}