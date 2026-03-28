using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.Dossier
{
    /// <summary>
    /// DossierHeader alert mapping repository class.
    /// </summary>
    public class DossierHeaderAlertMappingRepository : RepositoryBase, IDossierHeaderAlertMappingRepository
    {
        #region Methods

        /// <summary>
        /// Removes the header mapping on delete alert.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns list of dossier alert mapping.
        /// </returns>
        public ICollection<DossierHeaderAlertMappingDTO> RemoveHeaderMappingOnDeleteAlert(int alertId)
        {
            var dossierHeaderAlertMappingList = new List<DossierHeaderAlertMappingDTO>();
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var dossierHeaderAlertMappings = ctx.DossierHeaderAlertMappings.Where(f => f.AlertID == alertId).Select(f => f).ToList();
                if (dossierHeaderAlertMappings.Count > 0)
                {
                    dossierHeaderAlertMappingList = dossierHeaderAlertMappings.Select(item => new DossierHeaderAlertMappingDTO
                    {
                        DossierID = item.DossierID,
                        DossierHeaderID = item.DossierHeaderID,
                        AlertID = item.AlertID
                    }).ToList();
                    ctx.DossierHeaderAlertMappings.RemoveRange(dossierHeaderAlertMappings);
                    ctx.SaveChanges();
                }
            }

            return dossierHeaderAlertMappingList;
        }

        /// <summary>
        /// Removes the dossier header alert mapping.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns list of dossier alert mapping.
        /// </returns>
        public ICollection<DossierHeaderAlertMappingDTO> RemoveDossierHeaderAlertMapping(long dossierId)
        {
            var dossierHeaderAlertMappingList = new List<DossierHeaderAlertMappingDTO>();
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var dossierHeaderAlertMappings = ctx.DossierHeaderAlertMappings.Where(x => x.DossierID == dossierId).Select(x => x).ToList();
                if (dossierHeaderAlertMappings.Count > 0)
                {
                    dossierHeaderAlertMappingList = dossierHeaderAlertMappings.Select(item => new DossierHeaderAlertMappingDTO
                    {
                        DossierID = item.DossierID,
                        DossierHeaderID = item.DossierHeaderID,
                        AlertID = item.AlertID
                    }).ToList();
                    ctx.DossierHeaderAlertMappings.RemoveRange(dossierHeaderAlertMappings);
                    ctx.SaveChanges();
                }
            }
            return dossierHeaderAlertMappingList;
        }

        /// <summary>
        /// Gets the mapped alerts of dossier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="dossierHeaderId">The dossier header identifier.</param>
        /// <returns>Returns mapped alerts of dossier.</returns>
        public ICollection<DossierHeaderAlertMappingDTO> GetMappedAlerts(long dossierId, long? dossierHeaderId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var alertMappingList = ctx.DossierHeaderAlertMappings.Join(ctx.Alerts, dossierHeaderAlertMapping => dossierHeaderAlertMapping.AlertID, alert => alert.ID, (dossierHeaderAlertMapping, alert) => new { DossierHeaderAlertMapping = dossierHeaderAlertMapping, Alert = alert }).Where(item => item.Alert.MarkDeleted.Equals(false) && item.DossierHeaderAlertMapping.DossierID == dossierId).OrderBy(item => item.Alert.Name).Select(item => new DossierHeaderAlertMappingDTO { DossierHeaderID = item.DossierHeaderAlertMapping.DossierHeaderID, DossierAlertMapId = item.DossierHeaderAlertMapping.ID, AlertName = item.Alert.Name, AlertID = item.DossierHeaderAlertMapping.AlertID, NewResults = item.DossierHeaderAlertMapping.NewResults }).ToList();
                if (dossierHeaderId.HasValue && dossierHeaderId.Value > 0)
                {
                    return alertMappingList.Where(s => s.DossierHeaderID == dossierHeaderId.Value).ToList();
                }
                return alertMappingList.Where(s => s.DossierHeaderID.Equals(null)).ToList();
            }
        }

        /// <summary>
        /// Removes the mapping.
        /// </summary>
        /// <param name="dossierAlertMapId">The dossier alert map identifier.</param>
        public void RemoveMapping(int dossierAlertMapId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var dossierHeaderAlertMapping = ctx.DossierHeaderAlertMappings.FirstOrDefault(item => item.ID == dossierAlertMapId);
                if (dossierHeaderAlertMapping != null)
                {
                    ctx.DossierHeaderAlertMappings.Remove(dossierHeaderAlertMapping);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Determines whether alert already exists.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// <c>true if alert already exists; otherwise, false</c>.
        /// </returns>
        public bool IsAlertAlreadyExist(long dossierId, int alertId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.DossierHeaderAlertMappings.Count(item => item.DossierID == dossierId && item.AlertID == alertId) > 0;
            }
        }

        /// <summary>
        /// Saves the specified dossier header alert mapping.
        /// </summary>
        /// <param name="dossierHeaderAlertMapping">The dossier header alert mapping.</param>
        public void Save(DossierHeaderAlertMapping dossierHeaderAlertMapping)
        {
            if (dossierHeaderAlertMapping != null)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var dossierHeaderAlertMapped = ctx.DossierHeaderAlertMappings.FirstOrDefault(item => item.ID == dossierHeaderAlertMapping.ID);
                    if (dossierHeaderAlertMapped == null)
                    {
                        ctx.DossierHeaderAlertMappings.Add(dossierHeaderAlertMapping);
                    }
                    else
                    {
                        dossierHeaderAlertMapped.DossierID = dossierHeaderAlertMapping.DossierID;
                        dossierHeaderAlertMapped.DossierHeaderID = dossierHeaderAlertMapping.DossierHeaderID;
                        dossierHeaderAlertMapped.AlertID = dossierHeaderAlertMapping.AlertID;
                        dossierHeaderAlertMapped.MappedBy = dossierHeaderAlertMapping.MappedBy;
                        dossierHeaderAlertMapped.NewResults = null;
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Determines whether is dossier mapped with alert.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="subDossierId">The sub dossier identifier.</param>
        /// <returns>
        ///   <c>true</c> if is dossier mapped with alert; otherwise, <c>false</c>.
        /// </returns>
        public bool IsDossierMappedWithAlert(long dossierId, long? subDossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return subDossierId == null ? ctx.DossierHeaderAlertMappings.Any(x => x.DossierID == dossierId && x.DossierHeaderID == null) : ctx.DossierHeaderAlertMappings.Any(x => x.DossierID == dossierId && x.DossierHeaderID == subDossierId);
            }
        }

        /// <summary>
        /// Gets the dossier alert mapping.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>Returns list of Dossier alert mapping objects</returns>
        public ICollection<DossierHeaderAlertMappingDTO> GetDossierAlertMapping(int alertId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var subDossierAlertMappings = ctx.DossierHeaderAlertMappings
                    .Join(ctx.DossierDocs, dossierHeaderAlertMapping => dossierHeaderAlertMapping.DossierHeaderID, dossierDoc => dossierDoc.DossierHeaderID, (dossierHeaderAlertMapping, dossierDoc) => new { DossierHeaderAlertMapping = dossierHeaderAlertMapping, DossierDoc = dossierDoc })
                    .Where(item => item.DossierHeaderAlertMapping.DossierID == item.DossierDoc.DossierID && item.DossierHeaderAlertMapping.DossierHeaderID != null && item.DossierHeaderAlertMapping.AlertID == alertId)
                    .Select(item => new DossierHeaderAlertMappingDTO
                    {
                        ID = item.DossierHeaderAlertMapping.ID,
                        DossierHeaderID = item.DossierHeaderAlertMapping.DossierHeaderID,
                        SortingPriority = item.DossierDoc.SortingPrio.Value,
                        DossierID = item.DossierHeaderAlertMapping.DossierID,
                        HeaderDocumentId = item.DossierDoc.ID
                    }).ToList();
                var dossierAlertMappings = ctx.DossierHeaderAlertMappings
                    .Where(item => item.DossierHeaderID == null && item.AlertID == alertId)
                    .Select(item => new DossierHeaderAlertMappingDTO
                    {
                        ID = item.ID,
                        DossierHeaderID = item.DossierHeaderID,
                        DossierID = item.DossierID
                    }).ToList();
                return dossierAlertMappings.Union(subDossierAlertMappings).ToList();
            }
        }

        /// <summary>
        /// Updates the new result count.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="count">The count.</param>
        public void UpdateNewResultCount(int id, int count)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var dossierHeaderAlertMapping = ctx.DossierHeaderAlertMappings.FirstOrDefault(f => f.ID == id);
                if (dossierHeaderAlertMapping != null)
                {
                    dossierHeaderAlertMapping.NewResults = dossierHeaderAlertMapping.NewResults.HasValue ? dossierHeaderAlertMapping.NewResults + count : count;
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Deletes the by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <returns>
        /// Returns list of dossier alert mapping.
        /// </returns>
        public ICollection<DossierHeaderAlertMappingDTO> DeleteAlertByUserId(ICollection<int> userIds)
        {
            var dossierHeaderAlertMappingList = new List<DossierHeaderAlertMappingDTO>();
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var alertIds = ctx.Alerts.Where(x => userIds.Contains(x.UserID)).Select(x => x.ID);
                var dossierHeaderAlertMappings = ctx.DossierHeaderAlertMappings.Where(x => alertIds.Contains(x.AlertID)).ToList();
                if (dossierHeaderAlertMappings.Count > 0)
                {
                    dossierHeaderAlertMappingList = dossierHeaderAlertMappings.Select(item => new DossierHeaderAlertMappingDTO
                    {
                        DossierID = item.DossierID,
                        DossierHeaderID = item.DossierHeaderID,
                        AlertID = item.AlertID
                    }).ToList();
                    ctx.DossierHeaderAlertMappings.RemoveRange(dossierHeaderAlertMappings);
                    ctx.SaveChanges();
                }
            }
            return dossierHeaderAlertMappingList;
        }

        /// <summary>
        /// Deletes the dossier alert mapping.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <returns>
        /// Returns list of dossier alert mapping.
        /// </returns>
        public ICollection<DossierHeaderAlertMappingDTO> DeleteDossierByUserId(ICollection<int> userIds)
        {
            var dossierHeaderAlertMappingList = new List<DossierHeaderAlertMappingDTO>();
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var dossierIds = ctx.Dossiers.Where(x => userIds.Contains(x.UserID)).Select(x => x.ID);
                var dossierHeaderAlertMappings = ctx.DossierHeaderAlertMappings.Where(x => dossierIds.Contains(x.DossierID)).ToList();
                if (dossierHeaderAlertMappings.Count > 0)
                {
                    dossierHeaderAlertMappingList = dossierHeaderAlertMappings.Select(item => new DossierHeaderAlertMappingDTO
                    {
                        DossierID = item.DossierID,
                        DossierHeaderID = item.DossierHeaderID,
                        AlertID = item.AlertID
                    }).ToList();
                    ctx.DossierHeaderAlertMappings.RemoveRange(dossierHeaderAlertMappings);
                    ctx.SaveChanges();
                }
            }
            return dossierHeaderAlertMappingList;
        }

        /// <summary>
        /// Deletes the mapped dossier by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <returns>
        /// Returns list of dossier alert mapping.
        /// </returns>
        public ICollection<DossierHeaderAlertMappingDTO> DeleteMappedDossierByUserId(ICollection<int> userIds)
        {
            var dossierHeaderAlertMappingList = new List<DossierHeaderAlertMappingDTO>();
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var dossierHeaderAlertMappings = ctx.DossierHeaderAlertMappings.Where(x => userIds.Contains(x.MappedBy)).ToList();
                if (dossierHeaderAlertMappings.Count > 0)
                {
                    dossierHeaderAlertMappingList = dossierHeaderAlertMappings.Select(item => new DossierHeaderAlertMappingDTO
                    {
                        DossierID = item.DossierID,
                        DossierHeaderID = item.DossierHeaderID,
                        AlertID = item.AlertID
                    }).ToList();
                    ctx.DossierHeaderAlertMappings.RemoveRange(dossierHeaderAlertMappings);
                    ctx.SaveChanges();
                }
            }
            return dossierHeaderAlertMappingList;
        }

        /// <summary>
        /// Gets the dossier header alert mapping identifier.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns Id for DossierAlertMapping.
        /// </returns>
        public int GetDossierHeaderAlertMappingId(int alertId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.DossierHeaderAlertMappings.Where(item => item.AlertID == alertId).Select(x => x.ID).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the dossier header alert mapping.
        /// </summary>
        /// <param name="newsletterId">The newsletter identifier.</param>
        /// <returns>
        ///  Returns dossier header alert mapping information
        /// </returns>
        public DossierHeaderAlertMappingDTO GetDossierHeaderAlertMapping(int newsletterId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.DossierHeaderAlertMappings.Where(item => item.ID == newsletterId).Select(item => new DossierHeaderAlertMappingDTO
                {
                    ID = item.ID,
                    DossierHeaderID = item.DossierHeaderID,
                    DossierID = item.DossierID,
                    AlertID = item.AlertID
                }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Saves the dossier header alert mapping.
        /// </summary>
        /// <param name="dossierHeaderAlertMapping">The dossier header alert mapping.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        public bool SaveDossierHeaderAlertMapping(DossierHeaderAlertMapping dossierHeaderAlertMapping)
        {
            var status = false;
            if (dossierHeaderAlertMapping != null)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var dossierHeaderAlert = ctx.DossierHeaderAlertMappings.FirstOrDefault(x => x.ID == dossierHeaderAlertMapping.ID);
                    if (dossierHeaderAlert != null)
                    {
                        if ((dossierHeaderAlert.DossierID != dossierHeaderAlertMapping.DossierID || dossierHeaderAlert.DossierHeaderID != dossierHeaderAlertMapping.DossierHeaderID || dossierHeaderAlert.AlertID != dossierHeaderAlertMapping.AlertID) && dossierHeaderAlert.MappedBy == dossierHeaderAlertMapping.MappedBy)
                        {
                            dossierHeaderAlert.DossierID = dossierHeaderAlertMapping.DossierID;
                            dossierHeaderAlert.DossierHeaderID = dossierHeaderAlertMapping.DossierHeaderID;
                            dossierHeaderAlert.AlertID = dossierHeaderAlertMapping.AlertID;
                            dossierHeaderAlert.MappedBy = dossierHeaderAlertMapping.MappedBy;
                            dossierHeaderAlert.ConnectedOn = dossierHeaderAlertMapping.ConnectedOn;
                            ctx.SaveChanges();
                            status = true;
                        }
                    }
                    else
                    {
                        ctx.DossierHeaderAlertMappings.Add(dossierHeaderAlertMapping);
                        ctx.SaveChanges();
                        status = true;
                    }
                }
            }

            return status;
        }

        /// <summary>
        /// Deletes the dossier header alert mapping by identifier.
        /// </summary>
        /// <param name="dossierAlertMappingId">The dossier alert mapping identifier.</param>
        public void DeleteDossierHeaderAlertMappingById(int dossierAlertMappingId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var dossierHeaderAlertMapping = ctx.DossierHeaderAlertMappings.FirstOrDefault(x => x.ID == dossierAlertMappingId);
                if (dossierHeaderAlertMapping != null)
                {
                    ctx.DossierHeaderAlertMappings.Remove(dossierHeaderAlertMapping);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Deletes the dossier header alert mapping by identifier.
        /// </summary>
        /// <param name="dossierAlertMappingIds">The dossier alert mapping ids.</param>
        public ICollection<DossierHeaderAlertMappingDTO> DeleteDossierHeaderAlertMappingIds(ICollection<int> dossierAlertMappingIds)
        {
            var dossierHeaderAlertMappingList = new List<DossierHeaderAlertMappingDTO>();
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                if (dossierAlertMappingIds.HasItem())
                {
                    var dossierHeaderAlertMappings = ctx.DossierHeaderAlertMappings.Where(x => dossierAlertMappingIds.Contains(x.ID)).Select(x => x).ToList();
                    if (dossierHeaderAlertMappings.Count > 0)
                    {
                        dossierHeaderAlertMappingList = dossierHeaderAlertMappings.Select(item => new DossierHeaderAlertMappingDTO
                        {
                            DossierID = item.DossierID,
                            DossierHeaderID = item.DossierHeaderID,
                            AlertID = item.AlertID
                        }).ToList();
                        ctx.DossierHeaderAlertMappings.RemoveRange(dossierHeaderAlertMappings);
                        ctx.SaveChanges();
                    }
                }
            }
            return dossierHeaderAlertMappingList;
        }

        /// <summary>
        /// Deletes the dossier alert mapping.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns list of dossier alert mapping.
        /// </returns>
        public ICollection<DossierHeaderAlertMappingDTO> DeleteDossierAlertMapping(int alertId, int? userId)
        {
            var dossierHeaderAlertMappingList = new List<DossierHeaderAlertMappingDTO>();
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var dossierAlertMappings = userId.HasValue && userId.Value > 0
                    ? ctx.DossierHeaderAlertMappings.Where(x => x.AlertID == alertId && x.MappedBy == userId.Value).ToList()
                    : ctx.DossierHeaderAlertMappings.Where(x => x.AlertID == alertId).ToList();

                if (dossierAlertMappings.Count > 0)
                {
                    dossierHeaderAlertMappingList = dossierAlertMappings.Select(item => new DossierHeaderAlertMappingDTO
                    {
                        DossierID = item.DossierID,
                        DossierHeaderID = item.DossierHeaderID,
                        AlertID = item.AlertID
                    }).ToList();
                    ctx.DossierHeaderAlertMappings.RemoveRange(dossierAlertMappings);
                    ctx.SaveChanges();
                }
            }
            return dossierHeaderAlertMappingList;
        }

        /// <summary>
        /// Updates the dossier header identifier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="dossierHeaderId">The dossier header identifier.</param>
        /// <param name="oldDossierHeaderId">The old dossier header identifier.</param>
        /// <returns>
        /// Returns list of dossier alert mapping.
        /// </returns>
        public ICollection<DossierHeaderAlertMappingDTO> UpdateDossierHeaderId(long dossierId, long? dossierHeaderId, long oldDossierHeaderId)
        {
            var dossierHeaderAlertMappingList = new List<DossierHeaderAlertMappingDTO>();
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var dossierHeaderAlertMappings = ctx.DossierHeaderAlertMappings.Where(x => x.DossierID == dossierId && x.DossierHeaderID == oldDossierHeaderId).ToList();
                if (dossierHeaderAlertMappings.Count > 0)
                {
                    dossierHeaderAlertMappingList = dossierHeaderAlertMappings.Select(item => new DossierHeaderAlertMappingDTO { AlertID = item.AlertID }).ToList();
                    foreach (var dossierHeaderAlertMapping in dossierHeaderAlertMappings)
                    {
                        dossierHeaderAlertMapping.DossierHeaderID = dossierHeaderId;
                    }
                    ctx.SaveChanges();
                }
            }
            return dossierHeaderAlertMappingList;
        }

        /// <summary>
        /// Delete by dossier header identifier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="headerName">Name of the header.</param>
        /// <param name="level">The level.</param>
        /// <returns>
        /// Returns list of dossier alert mapping.
        /// </returns>
        public ICollection<DossierHeaderAlertMappingDTO> DeleteByDossierHeaderId(long dossierId, string headerName, int level)
        {
            var dossierHeaderAlertMappingList = new List<DossierHeaderAlertMappingDTO>();
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var data = ctx.DossierHeaders.FirstOrDefault(x => x.Name.Equals(headerName) && x.Level == level);
                if (data != null)
                {
                    var dossierHeaderAlertMappings = ctx.DossierHeaderAlertMappings.Where(x => x.DossierID == dossierId && x.DossierHeaderID == data.ID).ToList();
                    if (dossierHeaderAlertMappings.Count > 0)
                    {
                        dossierHeaderAlertMappingList = dossierHeaderAlertMappings.Select(item => new DossierHeaderAlertMappingDTO
                        {
                            DossierID = item.DossierID,
                            DossierHeaderID = item.DossierHeaderID,
                            AlertID = item.AlertID
                        }).ToList();
                        ctx.DossierHeaderAlertMappings.RemoveRange(dossierHeaderAlertMappings);
                        ctx.SaveChanges();
                    }
                }
                
            }
            return dossierHeaderAlertMappingList;
        }

        /// <summary>
        /// Removes the header mapping for unshared alerts.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userIds">The user ids.</param>
        /// <returns>
        /// Returns list of dossier alert mapping.
        /// </returns>
        public ICollection<DossierHeaderAlertMappingDTO> RemoveHeaderMappingForUnsharedAlerts(int alertId, ICollection<int> userIds)
        {
            var dossierHeaderAlertMappingList = new List<DossierHeaderAlertMappingDTO>();
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var dossierHeaderAlertMappings = ctx.DossierHeaderAlertMappings.Join(ctx.Alerts, dossierHeaderAlertMapping => dossierHeaderAlertMapping.AlertID, alert => alert.ID, (dossierHeaderAlertMapping, alert) => new { DossierHeaderAlertMapping = dossierHeaderAlertMapping, Alert = alert }).Where(item => item.DossierHeaderAlertMapping.AlertID == alertId && item.DossierHeaderAlertMapping.MappedBy != item.Alert.UserID).Select(item => item.DossierHeaderAlertMapping);
                if (userIds != null && userIds.Count > 0)
                {
                    dossierHeaderAlertMappings = dossierHeaderAlertMappings.Where(item => !userIds.Contains(item.MappedBy));
                }
                var dossierHeaderAlertMappingIdsList = dossierHeaderAlertMappings.ToList();
                if (dossierHeaderAlertMappingIdsList.Count > 0)
                {
                    dossierHeaderAlertMappingList = dossierHeaderAlertMappingIdsList.Select(item => new DossierHeaderAlertMappingDTO
                    {
                        DossierID = item.DossierID,
                        DossierHeaderID = item.DossierHeaderID,
                        AlertID = item.AlertID
                    }).ToList();
                    ctx.DossierHeaderAlertMappings.RemoveRange(dossierHeaderAlertMappingIdsList);
                    ctx.SaveChanges();
                }
            }
            return dossierHeaderAlertMappingList;
        }

        /// <summary>
        /// Gets the sub dossier details.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The userId identifier.</param>
        /// <returns>
        /// Returns sub dossier details
        /// </returns>
        public ICollection<DossierHeaderDTO> GetSubDossierDetails(long dossierId, int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.DossierHeaders.Join(ctx.DossierDocs, dh => dh.ID, dd => dd.DossierHeaderID, (dh, dd) => new { DossierDoc = dd, Dossierheader = dh }).
                    Join(ctx.Dossiers, dc => dc.DossierDoc.DossierID, d => d.ID, (dc, d) => new { DossierDocument = dc, Dossier = d }).
                    Where(x => x.DossierDocument.DossierDoc.DossierID == dossierId && x.Dossier.UserID == userId).Select(x => new DossierHeaderDTO { ID = x.DossierDocument.Dossierheader.ID, Name = x.DossierDocument.Dossierheader.Name }).ToList();
            }
        }

        /// <summary>
        /// Gets the dossier alert mapping detail.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="subDossierId">The sub dossier identifier.</param>
        /// <returns>
        /// Returns dossier alert mapping details.
        /// </returns>
        public ICollection<DossierHeaderAlertMappingDTO> GetDossierAlertMappingDetail(long dossierId, long subDossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Dossiers.Join(ctx.DossierHeaderAlertMappings, dossier => dossier.ID, dh => dh.DossierID, (dossier, dh) => new { Dossier = dossier, Dossierheader = dh }).Join(ctx.Alerts, dha => dha.Dossierheader.AlertID, alert => alert.ID, (dha, alert) => new { Alert = alert, DossierHeader = dha }).Where(x => !x.Alert.MarkDeleted && x.DossierHeader.Dossierheader.DossierHeaderID == subDossierId && x.DossierHeader.Dossier.ID == dossierId).Select(item => new DossierHeaderAlertMappingDTO
                {
                    AlertID = item.DossierHeader.Dossierheader.AlertID,
                    LastNewsletterSentOn = item.DossierHeader.Dossier.LastNewsletterSentOn,
                    ConnectedOn = item.DossierHeader.Dossierheader.ConnectedOn,
                    NewResults = item.DossierHeader.Dossierheader.NewResults,
                    MappedBy = item.DossierHeader.Dossierheader.MappedBy
                }).ToList();
            }
        }

        /// <summary>
        /// Deletes the dossier header alert mapping.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns list of dossier alert mapping.
        /// </returns>
        public ICollection<DossierHeaderAlertMappingDTO> DeleteDossierHeaderAlertMapping(ICollection<int> userIds, int alertId)
        {
            var dossierHeaderAlertMappingList = new List<DossierHeaderAlertMappingDTO>();
            if (userIds != null && userIds.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var dossierHeaderAlertMappings = ctx.Dossiers.Join(ctx.DossierHeaderAlertMappings, dossier => dossier.ID, dh => dh.DossierID, (dossier, dh) => new { Dossier = dossier, Dossierheader = dh }).Join(ctx.SharedAlerts, d => d.Dossier.UserID, sharedAlerts => sharedAlerts.UserID, (d, sharedAlerts) => new { dossier = d, SharedAlerts = sharedAlerts }).Where(x => userIds.Contains(x.SharedAlerts.UserID) && x.dossier.Dossierheader.AlertID == alertId).Select(x => x.dossier.Dossierheader).ToList();
                    dossierHeaderAlertMappingList = dossierHeaderAlertMappings.Select(item => new DossierHeaderAlertMappingDTO
                    {
                        DossierID = item.DossierID,
                        DossierHeaderID = item.DossierHeaderID,
                        AlertID = item.AlertID
                    }).ToList();
                    ctx.DossierHeaderAlertMappings.RemoveRange(dossierHeaderAlertMappings);
                    ctx.SaveChanges();
                }
            }
            return dossierHeaderAlertMappingList;
        }

        /// <summary>
        /// Updates the new results count.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        public void UpdateNewResultsCount(long dossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var dossierHeaderAlertMappings = ctx.DossierHeaderAlertMappings.Where(x => x.DossierID == dossierId).ToList();
                if (dossierHeaderAlertMappings.HasItem())
                {
                    foreach (var dossierHeaderAlertMapping in dossierHeaderAlertMappings)
                    {
                        dossierHeaderAlertMapping.NewResults = 0;
                    }
                    ctx.SaveChanges();
                }
            }
        }

        #endregion
    }
}
