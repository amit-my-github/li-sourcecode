using LI.Data.Entity;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace LI.Data.Repository.Awareness
{
    /// <summary>
    /// Pre selection profile group repository class
    /// </summary>
    public class PreSelectionProfileGroupRepository : RepositoryBase, IPreSelectionProfileGroupRepository
    {
        #region Methods

        /// <summary>
        /// Gets the custom filter groups.
        /// </summary>
        /// <param name="groupIds">The group ids.</param>
        /// <returns>
        /// Returns custom filter groups
        /// </returns>
        public ICollection<PreselectionProfileGroup> GetCustomFilterGroups(ICollection<int> groupIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.PreselectionProfileGroups.Where(item => groupIds.Contains(item.ID)).Select(item => item).ToList();
            }
        }

        /// <summary>
        /// Gets the preSelection profile group.
        /// </summary>
        /// <param name="groupName">Name of the group.</param>
        /// <returns>Return pre selection profile data</returns>
        public DataSet GetPreSelectionProfileGroup(string groupName)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT ID FROM PreselectionProfileGroup WHERE Name COLLATE SQL_Latin1_General_CP1_CS_AS like @GroupName ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@GroupName", groupName);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the pre selection profile group.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Return pre selection profile collection data </returns>
        public DataSet GetPreSelectionProfileGroup(int companyId)
        {
            const string sqlQuery = "Select ID,Name,SortingPrio FROM PreselectionProfileGroup WHERE ID IN (Select GroupID From PreSelectionProfiles Where GroupID IS NOT NULL AND UserID IN (Select UserID From AppUser Where CompID=@CompanyId AND MarkDeleted='N') AND PreSelectionProfiles.MarkDeleted = 0) order by Name";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CompanyId", companyId);
                return objDb.ExecuteDataSet(sqlQuery);
            }
        }

        /// <summary>
        /// Saves the specified preSelection profile group.
        /// </summary>
        /// <param name="preSelectionProfileGroup">The preSelection profile group.</param>
        /// <returns>Return preSelection profile inserted id</returns>
        public int Save(PreselectionProfileGroup preSelectionProfileGroup)
        {
            if (preSelectionProfileGroup != null)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    ctx.PreselectionProfileGroups.Add(preSelectionProfileGroup);
                    ctx.SaveChanges();
                }
                return preSelectionProfileGroup.ID;
            }
            return 0;
        }

        /// <summary>
        /// Updates the custom filter group sorting priority.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="sortingPriority">The sorting priority.</param>
        public void UpdateCustomFilterGroupSortingPriority(int id, int sortingPriority)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var preSelectionProfileGroup = ctx.PreselectionProfileGroups.FirstOrDefault(x => x.ID == id);
                if (preSelectionProfileGroup != null)
                {
                    preSelectionProfileGroup.SortingPrio = sortingPriority;
                    ctx.SaveChanges();
                }
            }
        }

        #endregion

    }
}