using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.Data.Repository.Awareness
{
    /// <summary>
    /// Alert pre selection profile mapping repository class
    /// </summary>
    /// <seealso cref="RepositoryBase" />
    /// <seealso cref="IAlertPreSelectionProfileMappingRepository" />
    public class AlertPreSelectionProfileMappingRepository : RepositoryBase, IAlertPreSelectionProfileMappingRepository
    {
        #region Methods

        /// <summary>
        /// Gets the custom filter ids.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns custom filter ids.
        /// </returns>
        public ICollection<int> GetCustomFilterIds(int alertId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AlertPreselectionProfileMappings.Where(x => alertId.Equals(x.AlertID)).Select(x => x.PreselectionProfileID).ToList();
            }
        }

        /// <summary>
        /// Deletes the custom filter mappings.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="customFilterIds">The custom filter ids.</param>
        public void DeleteCustomFilterMappings(int alertId, ICollection<int> customFilterIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var mappings = ctx.AlertPreselectionProfileMappings.Where(x => alertId.Equals(x.AlertID) && customFilterIds.Contains(x.PreselectionProfileID)).ToList();
                if (mappings.Count > 0)
                {
                    ctx.AlertPreselectionProfileMappings.RemoveRange(mappings);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQuery = "DELETE FROM AlertPreselectionProfileMapping where AlertId in(select ID from Alert where userID in (select UserID from AppUser where CompID IN ({0})))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }

        }

        /// <summary>
        /// Deletes the by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteByUserId(ICollection<int> userIds)
        {
            const string sqlQuery = "DELETE FROM AlertPreselectionProfileMapping where AlertId in(select ID from Alert where userID IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)userIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Deletes the pre selection mapping.
        /// </summary>
        /// <param name="userIds">The company ids.</param>
        public void DeleteCustomFilterMappingByUserId(ICollection<int> userIds)
        {
            const string sqlQuery = "DELETE FROM AlertPreselectionProfileMapping where PreselectionProfileID in(select ID FROM PreSelectionProfiles where userID IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)userIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Deletes the alert custom filter mapping.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        public void DeleteAlertCustomFilterMapping(int alertId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var mappings = ctx.AlertPreselectionProfileMappings.Where(x => x.AlertID == alertId).ToList();
                if (mappings.HasItem())
                {
                    ctx.AlertPreselectionProfileMappings.RemoveRange(mappings);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Saves the alert custom filter mapping.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="customFilterIds">The custom filter ids.</param>
        public void SaveAlertCustomFilterMapping(int alertId, ICollection<int> customFilterIds)
        {
            if (customFilterIds != null && customFilterIds.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    foreach (var customFilterId in customFilterIds)
                    {
                        ctx.AlertPreselectionProfileMappings.Add(new AlertPreselectionProfileMapping
                        {
                            AlertID = alertId,
                            PreselectionProfileID = customFilterId
                        });
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Deletes the custom filter mapping.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="profileId">The profile identifier.</param>
        public void DeleteCustomFilterMapping(int alertId, int profileId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var alertPreSelectionProfile = ctx.AlertPreselectionProfileMappings.Where(a => a.AlertID == alertId && a.PreselectionProfileID == profileId).ToList();
                if (alertPreSelectionProfile.HasItem())
                {
                    ctx.AlertPreselectionProfileMappings.RemoveRange(alertPreSelectionProfile);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Deletes the alert preSelection profile mapping.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="profileId">The profile identifier.</param>
        public void DeleteAlertPreSelectionProfileMapping(int alertId, int profileId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var mappings = ctx.AlertPreselectionProfileMappings.Where(x => x.AlertID == alertId && x.PreselectionProfileID == profileId).ToList();
                if (mappings.HasItem())
                {
                    ctx.AlertPreselectionProfileMappings.RemoveRange(mappings);
                    ctx.SaveChanges();
                }
            }
        }

        #endregion
    }
}