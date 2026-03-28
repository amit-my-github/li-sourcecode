using LI.Data.Entity;
using System.Collections.Generic;
using System.Data;

namespace LI.Data.Repository.Awareness
{
    /// <summary>
    /// Interface for the pre selection profile group repository.
    /// </summary>
    public interface IPreSelectionProfileGroupRepository 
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
        /// Gets the custom filter groups.
        /// </summary>
        /// <param name="groupIds">The group ids.</param>
        /// <returns>
        /// Returns custom filter groups
        /// </returns>
        ICollection<PreselectionProfileGroup> GetCustomFilterGroups(ICollection<int> groupIds);

        /// <summary>
        /// Gets the preSelection profile group.
        /// </summary>
        /// <param name="groupName">Name of the group.</param>
        /// <returns>Return pre selection profile data</returns>
        DataSet GetPreSelectionProfileGroup(string groupName);

        /// <summary>
        /// Gets the pre selection profile group.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Return pre selection profile collection data </returns>
        DataSet GetPreSelectionProfileGroup(int companyId);

        /// <summary>
        /// Saves the specified preSelection profile group.
        /// </summary>
        /// <param name="preSelectionProfileGroup">The preSelection profile group.</param>
        /// <returns>Return preSelection profile inserted id</returns>
        int Save(PreselectionProfileGroup preSelectionProfileGroup);

        /// <summary>
        /// Updates the custom filter group sorting priority.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="sortingPriority">The sorting priority.</param>
        void UpdateCustomFilterGroupSortingPriority(int id, int sortingPriority);

        #endregion
    }
}