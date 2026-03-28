using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.Dossier
{
    /// <summary>
    /// Dossier tag repository class.
    /// </summary>
    public class DossierTagRepository : RepositoryBase, IDossierTagRepository
    {
        #region Methods

        /// <summary>
        /// Gets the tags by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns tags for a specific user.
        /// </returns>
        public ICollection<DossierTagMappingDTO> GetTagsByUserId(int userId, long dossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.DossierTags.Join(ctx.DossierTagMappings, dossierTag => dossierTag.ID, dossierTagMappings => dossierTagMappings.DossierTagID, (dossierTag, dossierTagMappings) => new { DossierTags = dossierTag, DossierTagMappings = dossierTagMappings }).Where(item => item.DossierTagMappings.DossierID == dossierId || item.DossierTagMappings.UserID == userId).Select(item => new DossierTagMappingDTO { TagName = item.DossierTags.TagName, ID = item.DossierTags.ID }).Distinct().ToList();
            }
        }

        /// <summary>
        /// Gets the tags identifier by dossier identifier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns tags id by dossier id.
        /// </returns>
        public ICollection<int> GetTagsIdByDossierId(long dossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.DossierTags.Join(ctx.DossierTagMappings, dossierTag => dossierTag.ID, dossierTagMappings => dossierTagMappings.DossierTagID, (dossierTag, dossierTagMappings) => new {DossierTags = dossierTag, DossierTagMappings = dossierTagMappings}).Where(item => item.DossierTagMappings.DossierID == dossierId).Select(item => item.DossierTagMappings.DossierTagID).ToList();
            }
        }

        /// <summary>
        /// Gets the tags.
        /// </summary>
        /// <param name="dossierTags">The dossier tags.</param>
        /// <returns>
        /// Returns dossier tags.
        /// </returns>
        public ICollection<DossierTag> GetTags(ICollection<string> dossierTags)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.DossierTags.Where(item => dossierTags.Contains(item.TagName)).Select(item => item).ToList();
            }
        }

        #endregion
    }
}
