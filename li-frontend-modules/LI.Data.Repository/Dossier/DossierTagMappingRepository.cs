using LI.Data.Entity;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.Data.Repository.Dossier
{
    /// <summary>
    /// Dossier tag mapping repository class.
    /// </summary>
    /// <seealso cref="RepositoryBase" />
    /// <seealso cref="IDossierTagMappingRepository" />
    public class DossierTagMappingRepository : RepositoryBase, IDossierTagMappingRepository
    {
        #region Methods

        /// <summary>
        /// Removes the dossier tags mapping.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        public void RemoveDossierTagsMapping(long dossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var existDossierTagsId = ctx.DossierTagMappings.Where(item => item.DossierID != dossierId).Select(item => item.DossierTagID).ToList();
                var dossierTagMapping = ctx.DossierTagMappings.Where(item => item.DossierID == dossierId).Select(item => item).ToList();
                if (dossierTagMapping.Count > 0)
                {
                    var dossierTagsId = dossierTagMapping.Select(item => item.DossierTagID).ToList();
                    var removeDossierTagsId = dossierTagsId.Where(item => !existDossierTagsId.Contains(item)).Select(item => item).ToList();
                    var dossierTag = ctx.DossierTags.Where(item => removeDossierTagsId.Contains(item.ID)).Select(item => item).ToList();
                    foreach (var item in dossierTagMapping)
                    {
                        ctx.DossierTagMappings.Remove(item);
                    }
                    ctx.SaveChanges();
                    if (dossierTag.Count > 0)
                    {
                        foreach (var item in dossierTag)
                        {
                            ctx.DossierTags.Remove(item);
                        }
                        ctx.SaveChanges();
                    }
                }
            }
        }

        /// <summary>
        /// Creates the mapping.
        /// </summary>
        /// <param name="tagIds">The tag ids.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        public void CreateMapping(ICollection<int> tagIds, int userId, long dossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                if (tagIds != null && tagIds.Count > 0)
                {
                    foreach (var tagId in tagIds)
                    {
                        var objDossierTagMap = new DossierTagMapping
                        {
                            DossierTagID = tagId,
                            DossierID = dossierId,
                            UserID = userId
                        };
                        ctx.DossierTagMappings.Add(objDossierTagMap);
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Removes the mapping.
        /// </summary>
        /// <param name="tagIds">The tag ids.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        public void RemoveMapping(ICollection<int> tagIds, long dossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var dossierTagMapping = ctx.DossierTagMappings.Where(x => x.DossierID == dossierId && tagIds.Contains(x.DossierTagID)).Select(x => x).ToList();
                var existDossierTagIds = ctx.DossierTagMappings.Where(x => x.DossierID != dossierId).Select(x => x.DossierTagID).ToList();
                if (dossierTagMapping.Count > 0)
                {
                    var removeDossierTagsIds = tagIds.Where(x => !existDossierTagIds.Contains(x)).Select(x => x).ToList();
                    foreach (var item in dossierTagMapping)
                    {
                        ctx.DossierTagMappings.Remove(item);
                    }
                    ctx.SaveChanges();
                    var dossierTag = ctx.DossierTags.Where(x => removeDossierTagsIds.Contains(x.ID)).Select(x => x).ToList();
                    foreach (var item in dossierTag)
                    {
                        ctx.DossierTags.Remove(item);
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Saves the specified tags.
        /// </summary>
        /// <param name="tags">The tags.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        public void Save(ICollection<string> tags, int userId, long dossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                if (tags != null && tags.Count > 0)
                {
                    foreach (var tag in tags)
                    {
                        var dossierTag = new DossierTag { TagName = tag };
                        ctx.DossierTags.Add(dossierTag);
                        ctx.SaveChanges();
                        if (dossierTag.ID > 0)
                        {
                            var dossierTagMapping = new DossierTagMapping { DossierTagID = dossierTag.ID, DossierID = dossierId, UserID = userId };
                            ctx.DossierTagMappings.Add(dossierTagMapping);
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
            const string sqlDossierTagMapping = "DELETE FROM DossierTagMapping where DossierID in (select ID from Dossier where userID in(select UserID from AppUser where CompID IN ({0})))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlDossierTagMapping, param));
            }
        }

        /// <summary>
        /// Deletes the dossier tag mapping.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteByUserId(ICollection<int> userIds)
        {
            const string sqlDossierTagMapping = "DELETE FROM DossierTagMapping where DossierID in (select ID from Dossier where userID IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)userIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlDossierTagMapping, param));
            }
        }

        /// <summary>
        /// Deletes the dossier tag mapping by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteDossierTagMappingByUserId(ICollection<int> userIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                foreach (var userId in userIds)
                {
                    var record = ctx.DossierTagMappings.FirstOrDefault(item => item.UserID == userId);
                    if (record != null)
                    {
                        ctx.DossierTagMappings.Remove(record);
                        ctx.SaveChanges();
                    }
                }
            }
        }

        #endregion
    }
}
