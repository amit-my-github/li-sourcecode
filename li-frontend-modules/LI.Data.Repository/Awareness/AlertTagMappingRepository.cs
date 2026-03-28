using LI.Data.Entity;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.Data.Repository.Awareness
{
    /// <summary>
    /// Alert tag mapping repository class.
    /// </summary>
    public class AlertTagMappingRepository : RepositoryBase, IAlertTagMappingRepository
    {
        #region Methods

        /// <summary>
        /// Removes all alert tags mapping.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        public void RemoveAllAlertTagsMapping(int alertId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var existingAlertTagIds = ctx.AlertTagMappings.Where(itm => itm.AlertID != alertId).Select(itm => itm.AlertTagID).ToList();
                var alertTagMappings = ctx.AlertTagMappings.Where(itm => itm.AlertID == alertId).Select(itm => itm).ToList();
                if (alertTagMappings.Count > 0)
                {
                    var alertTagIds = alertTagMappings.Select(itm => itm.AlertTagID).ToList();
                    var removeAlertTagsIds = alertTagIds.Where(itm => !existingAlertTagIds.Contains(itm)).Select(itm => itm).ToList();
                    var alertTags = ctx.AlertTags.Where(itm => removeAlertTagsIds.Contains(itm.ID)).Select(itm => itm).ToList();
                    ctx.AlertTagMappings.RemoveRange(alertTagMappings);
                    ctx.SaveChanges();
                    if (alertTags.Count > 0)
                    {
                        ctx.AlertTags.RemoveRange(alertTags);
                        ctx.SaveChanges();
                    }
                }
            }
        }

        /// <summary>
        /// Removes the mapping.
        /// </summary>
        /// <param name="tagIds">The tag ids.</param>
        /// <param name="alertId">The alert identifier.</param>
        public void RemoveMapping(ICollection<int> tagIds, int alertId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var alertTagMappings = ctx.AlertTagMappings.Where(item => item.AlertID == alertId && tagIds.Contains(item.AlertTagID)).Select(item => item).ToList();
                var existingAlertTagIDs = ctx.AlertTagMappings.Where(item => item.AlertID != alertId).Select(item => item.AlertTagID).ToList();
                if (alertTagMappings.Count > 0)
                {
                    var removeAlertTagsIDs = tagIds.Where(item => !existingAlertTagIDs.Contains(item)).Select(item => item).ToList();
                    ctx.AlertTagMappings.RemoveRange(alertTagMappings);
                    ctx.SaveChanges();
                    var alertTags = ctx.AlertTags.Where(item => removeAlertTagsIDs.Contains(item.ID)).Select(item => item).ToList();
                    ctx.AlertTags.RemoveRange(alertTags);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Creates the mapping.
        /// </summary>
        /// <param name="tagIds">The tag ids.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="alertId">The alert identifier.</param>
        public void CreateMapping(ICollection<int> tagIds, int userId, int alertId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                if (tagIds != null && tagIds.Count > 0)
                {
                    var alertTagMappings = tagIds.Select(alertTag => new AlertTagMapping { AlertTagID = alertTag, AlertID = alertId, UserID = userId }).ToList();
                    ctx.AlertTagMappings.AddRange(alertTagMappings);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Saves the specified tags.
        /// </summary>
        /// <param name="tags">The tags.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="alertId">The alert identifier.</param>
        public void Save(ICollection<string> tags, int userId, int alertId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                if (tags != null && tags.Count > 0)
                {
                    foreach (var tag in tags)
                    {
                        var alertTag = new AlertTag { TagName = tag };
                        ctx.AlertTags.Add(alertTag);
                        ctx.SaveChanges();
                        if (alertTag.ID > 0)
                        {
                            var alertTagMapping = new AlertTagMapping { AlertTagID = alertTag.ID, AlertID = alertId, UserID = userId };
                            ctx.AlertTagMappings.Add(alertTagMapping);
                            ctx.SaveChanges();
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQueryAlertTagMapping = "DELETE FROM AlertTagMapping where AlertId in(select ID from Alert where userID in (select UserID from AppUser where CompID IN ({0})))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQueryAlertTagMapping, param));
            }
        }

        /// <summary>
        /// Deletes the by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteByUserId(ICollection<int> userIds)
        {
            const string sqlQueryAlertTagMapping = "DELETE FROM AlertTagMapping where AlertId in(select ID from Alert where userID IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)userIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQueryAlertTagMapping, param));
            }
        }

        #endregion
    }
}