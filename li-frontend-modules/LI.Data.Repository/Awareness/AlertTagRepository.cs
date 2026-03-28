using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.Data.Repository.Awareness
{
    /// <summary>
    /// Alert tag repository class.
    /// </summary>
    public class AlertTagRepository : RepositoryBase, IAlertTagRepository
    {
        #region Methods

        /// <summary>
        /// Gets the tags identifier by alert identifier.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns alert tags id.
        /// </returns>
        public ICollection<int> GetTagsIdByAlertId(int alertId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AlertTags.Join(ctx.AlertTagMappings, at => at.ID, atm => atm.AlertTagID, (at, atm) => new { AlertTag = at, AlertTagMapping = atm }).Where(item => item.AlertTagMapping.AlertID == alertId).Select(item => item.AlertTagMapping.AlertTagID).ToList();
            }
        }

        /// <summary>
        /// Gets the alert tags.
        /// </summary>
        /// <param name="alertTags">The alert tags.</param>
        /// <returns>
        /// Returns alert tags.
        /// </returns>
        public ICollection<AlertTag> GetTags(ICollection<string> alertTags)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AlertTags.Where(item => alertTags.Contains(item.TagName)).Select(item => item).ToList();
            }
        }

        /// <summary>
        /// Gets the tags by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns alerts tags for a specific user.
        /// </returns>
        public ICollection<AlertTagMappingDTO> GetTagsByUserId(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AlertTags.Join(ctx.AlertTagMappings, at => at.ID, atm => atm.AlertTagID, (at, atm) => new { AlertTag = at, AlertTagMapping = atm }).Where(x => x.AlertTagMapping.UserID == userId).Select(x => new AlertTagMappingDTO { ID = x.AlertTag.ID, TagName = x.AlertTag.TagName }).Distinct().ToList();
            }
        }

        /// <summary>
        /// Deletes the company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteCompanyId(ICollection<int> companyIds)
        {
            const string sqlQueryAlertTagMapping = "DELETE FROM AlertTagMapping where AlertId in(select ID from Alert where userID in (select UserID from AppUser where CompID IN ({0})))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQueryAlertTagMapping, param));
            }
        }

        #endregion

    }
}
