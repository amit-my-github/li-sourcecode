using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;

namespace LI.Data.Repository.PersonalHomepage
{
    /// <summary>
    /// Home page dossier repository class
    /// </summary>
    public class HomepageDossierRepository : RepositoryBase, IHomepageDossierRepository
    {
        #region Methods

        /// <summary>
        /// Deletes the specified user identifier.
        /// Employee is moved to another company
        /// Delete all previous company homepage dossier access
        /// Delete home page dossier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns true if successfully deleted data else false.</returns>
        public bool Delete(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var homePageDossiers = ctx.HomepageDossiers.Where(c => c.UserId == userId);
                if (homePageDossiers.Any())
                {
                    foreach (var homePageDossier in homePageDossiers)
                    {
                        ctx.HomepageDossiers.Remove(homePageDossier);
                    }
                    ctx.SaveChanges();
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Deletes the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        public void Delete(int userId, long dossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var homePageDossier = ctx.HomepageDossiers.FirstOrDefault(c => c.UserId == userId && c.DossierId == dossierId);
                if (homePageDossier != null)
                {
                    ctx.HomepageDossiers.Remove(homePageDossier);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Deletes the specified dossier identifier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        public void Delete(long dossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var homePageDossiers = ctx.HomepageDossiers.Where(c => c.DossierId == dossierId);
                if (homePageDossiers.Any())
                {
                    foreach (var homePageDossier in homePageDossiers)
                    {
                        ctx.HomepageDossiers.Remove(homePageDossier);
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Deletes the by department.
        /// Employee is moved to another department of the same company
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="department">The department.</param>
        /// <returns>Returns true if successfully deleted data else false.</returns>
        public bool DeleteByDepartment(int userId, string department)
        {
            int result;
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("DELETE FROM HomepageDossier WHERE UserId=@UserId AND DossierId IN ");
            sqlQuery.Append(" (SELECT DossierId FROM SharedDossiers WHERE UserId=@UserId AND DossierId IN ");
            sqlQuery.Append(" (SELECT DossierId FROM ShareDossierDept WHERE DepartmentName=@DepartmentName)");
            sqlQuery.Append(" AND AddedFrom=@AddedFrom)");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@UserID", userId);
                objDb.AddParameter("@DepartmentName", department, DbType.AnsiString);
                objDb.AddParameter("@AddedFrom", "D", DbType.AnsiString);
                result = objDb.ExecuteNonQuery(sqlQuery.ToString());
            }
            return result > 0;
        }

        /// <summary>
        /// Deletes by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQuery = "DELETE FROM HomepageDossier WHERE UserID IN (SELECT UserID FROM AppUser WHERE CompID IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", companyIds.ToList());
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Deletes by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteByUserId(ICollection<int> userIds)
        {
            const string sqlQuery = "DELETE FROM HomepageDossier WHERE UserID IN ({0})";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", userIds.ToList());
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Removes the unpinned homepage dossier suggestion.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        public void RemoveUnpinnedHomepageDossierSuggestion(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var homepageDossiers = ctx.HomepageDossiers.Where(item => !item.IsPinned && item.UserId == userId && (item.IsDeleted == null || item.IsDeleted == false)).Select(item => item).ToList();
                if (homepageDossiers.HasItem())
                {
                    foreach (var dossier in homepageDossiers)
                    {
                        dossier.IsDeleted = true;
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the dossiers.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Dossiers list.
        /// </returns>
        public DataSet GetDossiers(int userId)
        {
            DataSet dossiers;
            const string sharingCondition = "( SharedDossiers.AddedFrom IN ( '" + DossierSharingAddedFromType.Department + "' , '" + DossierSharingAddedFromType.Individual + "' , '" + DossierSharingAddedFromType.Company + "' ) OR (SharedDossiers.AddedFrom='" + DossierSharingAddedFromType.External + "' AND SharedDossiers.IsInvitationAccepted=1  AND SharedDossiers.ApprovalStatus='" + ExternalDossierSharingApprovalStatus.Accepted + "' ))";
            var sqlQuery = "SELECT HP.Id AS HomePageDossierId,HP.SubDossierDocId,DO.DateCreated,DO.Remarks AS DossierNote,DO.ID AS DossierId,do.Type As DossierType,HP.Id,HP.IsPinned,HP.IsDeleted,Hp.ModifiedDate As ModifiedDate, Hp.LastSearchDate As LastSearchDate,";
            sqlQuery += "CASE (ISNULL(HP.SubDossierDocId,0)) When 0 Then (SELECT LastChangedDate FROM Dossier WHERE ID = HP.DossierId)  ELSE (SELECT Top(1) DocAddedDate FROM DossierDoc WHERE DossierHeaderID = (SELECT DossierHeaderID FROM DossierDoc WHERE ID = hp.SubDossierDocId) ORDER BY DocAddedDate DESC ) End AS LastModifiedDate, ";
            sqlQuery += "(SELECT CASE WHEN (SELECT COUNT(ID) FROM SharedDossiers WHERE " + sharingCondition + " AND SharedDossiers.DossierID=Dossier.ID AND SharedDossiers.UserID IN (SELECT UserID FROM AppUser WHERE MarkDeleted<>'Y')) = 0 THEN '" + SharingInfoTypes.NotShared + "' ELSE '" + SharingInfoTypes.SharedByMe + "' END AS Delen FROM Dossier WHERE Dossier.MarkDeleted=0 AND UserID=HP.UserId AND ID = HP.DossierId UNION SELECT '" + SharingInfoTypes.SharedWithMe + "' AS Delen FROM Dossier INNER JOIN SharedDossiers ON Dossier.ID=SharedDossiers.DossierID WHERE Dossier.MarkDeleted=0 AND SharedDossiers.UserID=HP.UserId AND Dossier.ID = HP.DossierId) as SharingInfo, ";
            sqlQuery += "CASE (ISNULL(HP.SubDossierDocId,0))  When 0 Then (SELECT NAME FROM Dossier WHERE ID = HP.DossierId)  ELSE (SELECT NAME FROM DossierHeader WHERE ID = (SELECT DossierHeaderID FROM DossierDoc WHERE ID = HP.SubDossierDocId)) End AS Name ";
            sqlQuery += "FROM HomePageDossier HP INNER JOIN Dossier DO ON DO.ID = HP.DossierId WHERE HP.UserId = @UserId And DO.markdeleted = 0 And ISNULL(HP.IsDeleted,'0')<>1";
            sqlQuery += "AND DO.ID IN (SELECT Dossier.ID FROM Dossier INNER JOIN AppUser ON AppUser.UserID = Dossier.UserID WHERE Dossier.MarkDeleted=0 AND Dossier.UserID=@UserId AND AppUser.MarkDeleted = 'N' UNION SELECT  Dossier.ID FROM Dossier WHERE Dossier.isPublic = 1 AND Dossier.MarkDeleted=0 UNION ";
            sqlQuery += "SELECT SharedDossiers.DossierID FROM SharedDossiers  INNER JOIN AppUser ON AppUser.UserID = SharedDossiers.UserID WHERE " + sharingCondition + " AND SharedDossiers.UserID=@UserId AND AppUser.MarkDeleted = 'N') ";
            sqlQuery += "order by Hp.IsPinned desc,Name asc,Hp.ModifiedDate desc ";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@UserId", userId);
                dossiers = objDb.ExecuteDataSet(sqlQuery);
            }
            return dossiers;
        }

        /// <summary>
        /// Gets the newly added document count.
        /// </summary>
        /// <param name="dossierDocumentId">The dossier document identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="fromDate">The from date.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return Newly added document count.
        /// </returns>
        public int GetNewlyAddedDocumentCount(long dossierDocumentId, long dossierId, DateTime? fromDate, int userId)
        {
            var addedFrom = fromDate ?? DateTime.Now.AddDays(-1);
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                if (dossierDocumentId > 0)
                {
                    var headerPrio = ctx.DossierDocs.Where(f => f.DossierID == dossierId && f.ID == dossierDocumentId).Select(f => f.SortingPrio.Value).FirstOrDefault();
                    var maxSortPrio = (from doc in ctx.DossierDocs where doc.DossierID == dossierId && doc.DocType == DossierDocumentType.Header && doc.SortingPrio.HasValue && doc.SortingPrio.Value > headerPrio orderby doc.SortingPrio.Value select doc.SortingPrio.Value).FirstOrDefault();
                    if (maxSortPrio > 0)
                    {
                        return ctx.DossierDocs.Count(f => f.DossierID == dossierId && f.SortingPrio.HasValue && f.SortingPrio.Value > headerPrio && f.SortingPrio.Value < maxSortPrio && f.DocType != DossierDocumentType.Header && f.DocAddedDate.HasValue && f.DocAddedDate.Value > addedFrom && (f.AddedBy.Equals(null) || f.AddedBy != userId));
                    }
                    return ctx.DossierDocs.Count(f => f.DossierID == dossierId && f.SortingPrio.HasValue && f.SortingPrio.Value > headerPrio && f.DocType != DossierDocumentType.Header && f.DocAddedDate.HasValue && f.DocAddedDate.Value > addedFrom && (f.AddedBy.Equals(null) || f.AddedBy != userId));
                }
                return ctx.DossierDocs.Count(f => f.DossierID == dossierId && (f.DocType == DossierDocumentType.General || f.DocType == DossierDocumentType.Source || f.DocType == DossierDocumentType.Catalog || f.DocType == DossierDocumentType.Note) && f.DocAddedDate.HasValue && f.DocAddedDate.Value > addedFrom && (f.AddedBy.Equals(null) || f.AddedBy != userId));
            }
        }

        /// <summary>
        /// Updates the dossier last search date.
        /// </summary>
        /// <param name="homepageDossier">The homepage dossier.</param>
        public void UpdateDossierLastSearchDate(HomepageDossier homepageDossier)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var homepageDossierItem = homepageDossier.SubDossierDocId.HasValue ? ctx.HomepageDossiers.FirstOrDefault(item => item.UserId == homepageDossier.UserId && item.DossierId == homepageDossier.DossierId && item.SubDossierDocId == homepageDossier.SubDossierDocId) : ctx.HomepageDossiers.FirstOrDefault(item => item.UserId == homepageDossier.UserId && item.DossierId == homepageDossier.DossierId && item.SubDossierDocId == null);
                if (homepageDossierItem == null) return;
                homepageDossierItem.LastSearchDate = homepageDossier.LastSearchDate;
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Deletes the dossier homepage.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteDossierByUserId(ICollection<int> userIds)
        {
            const string sqlHomepageTemplateDossier = "DELETE FROM HomepageDossier where DossierID in (select ID from Dossier where userID  IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)userIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlHomepageTemplateDossier, param));
            }
        }

        /// <summary>
        /// Gets the added dossier on homepage count.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return dossier count which are added to personal home page
        /// </returns>
        public int GetAddedDossierOnHomepageCount(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HomepageDossiers.Count(item => item.UserId == userId && item.IsPinned);
            }
        }

        /// <summary>
        /// Adds the dossier on homepage.
        /// </summary>
        /// <param name="homepageDossier">The homepage dossier.</param>
        public void AddDossierOnHomepage(HomepageDossier homepageDossier)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var dossiersofPersonalHomepage = homepageDossier.SubDossierDocId.HasValue ? ctx.HomepageDossiers.FirstOrDefault(item => item.UserId == homepageDossier.UserId && item.DossierId == homepageDossier.DossierId && item.SubDossierDocId == homepageDossier.SubDossierDocId) : ctx.HomepageDossiers.FirstOrDefault(item => item.UserId == homepageDossier.UserId && item.DossierId == homepageDossier.DossierId && item.SubDossierDocId == null);
                if (dossiersofPersonalHomepage != null)
                {
                    dossiersofPersonalHomepage.IsPinned = homepageDossier.IsPinned;
                    dossiersofPersonalHomepage.ModifiedDate = homepageDossier.ModifiedDate;
                    dossiersofPersonalHomepage.IsDeleted = false;
                }
                else
                {
                    ctx.HomepageDossiers.Add(homepageDossier);
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Adds the dossiers on homepage.
        /// </summary>
        /// <param name="homepageDossiers">The homepage dossiers.</param>
        public void AddMultipleDossiersOnHomepage(ICollection<HomepageDossier> homepageDossiers)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                if (homepageDossiers != null && homepageDossiers.Count > 0)
                {
                    foreach (var homepageDossier in homepageDossiers)
                    {
                        var dossiersForPersonalHomepage = homepageDossier.SubDossierDocId.HasValue ? ctx.HomepageDossiers.FirstOrDefault(item => item.UserId == homepageDossier.UserId && item.DossierId == homepageDossier.DossierId && item.SubDossierDocId == homepageDossier.SubDossierDocId) : ctx.HomepageDossiers.FirstOrDefault(item => item.UserId == homepageDossier.UserId && item.DossierId == homepageDossier.DossierId && item.SubDossierDocId == null);
                        if (dossiersForPersonalHomepage != null)
                        {
                            dossiersForPersonalHomepage.IsPinned = homepageDossier.IsPinned;
                            dossiersForPersonalHomepage.ModifiedDate = homepageDossier.ModifiedDate;
                            dossiersForPersonalHomepage.IsDeleted = false;
                        }
                        else
                        {
                            ctx.HomepageDossiers.Add(homepageDossier);
                        }
                    }
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Determines whether is dossier exist on homepage
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="subDossierId">The sub dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns true if dossier exists on homepage else false</returns>
        public bool IsDossierExistOnHomepage(long dossierId, long? subDossierId, int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return subDossierId.HasValue ? ctx.HomepageDossiers.Any(item => item.UserId == userId && item.DossierId == dossierId && item.SubDossierDocId == subDossierId) : ctx.HomepageDossiers.Any(item => item.UserId == userId && item.DossierId == dossierId && item.SubDossierDocId == null);
            }
        }

        /// <summary>
        /// Adds the dossier on homepage from template.
        /// </summary>
        /// <param name="userIds">The user identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="subDossierId">The sub dossier identifier.</param>
        /// <param name="maxLimitForDossier">The maximum limit for dossier.</param>
        /// <returns>
        /// Return userid
        /// </returns>
        public ICollection<int> AddDossierOnHomepageFromTemplate(ICollection<int> userIds, long dossierId, long? subDossierId, int maxLimitForDossier)
        {
            var assignedUserIdList = new List<int>();
            if (userIds != null && userIds.HasItem())
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var countData = ctx.HomepageDossiers.Where(x => userIds.Contains(x.UserId) && x.IsPinned).GroupBy(x => x.UserId).Select(g => new HomepageDossierDTO { UserId = g.Key, Count = g.Count() }).ToList();
                    var existingData = subDossierId.HasValue && subDossierId.Value > 0 ? ctx.HomepageDossiers.Where(x => userIds.Contains(x.UserId) && x.DossierId == dossierId && x.SubDossierDocId == subDossierId).Select(x => x).ToList() : ctx.HomepageDossiers.Where(x => userIds.Contains(x.UserId) && x.DossierId == dossierId && x.SubDossierDocId == null).Select(x => x).ToList();

                    foreach (var userId in userIds)
                    {
                        if (countData.Count > 0 && countData.Exists(x => x.UserId == userId && x.Count >= maxLimitForDossier))
                        {
                            continue;
                        }
                        var dossier = existingData.Find(x => x.UserId == userId);
                        if (dossier != null)
                        {
                            if (dossier.IsDeleted != null && dossier.IsDeleted.Value)
                            {
                                dossier.IsPinned = true;
                                dossier.IsDeleted = null;
                            }
                        }
                        else
                        {
                            var homepageDossier = new HomepageDossier { DossierId = dossierId, UserId = userId, SubDossierDocId = subDossierId, IsPinned = true };
                            ctx.HomepageDossiers.Add(homepageDossier);
                            assignedUserIdList.Add(userId);
                        }
                    }
                    ctx.SaveChanges();
                }
            }
            return assignedUserIdList;
        }

        /// <summary>
        /// Deletes the homepage dossier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        public void DeleteHomepageDossier(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var homepageDossierDetails = ctx.HomepageDossiers.Where(x => x.UserId == userId);
                if (homepageDossierDetails.Any())
                {
                    foreach (var homepageDossierDetail in homepageDossierDetails)
                    {
                        ctx.HomepageDossiers.Remove(homepageDossierDetail);
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Changes the pinned dossier status of personal homepage.
        /// </summary>
        /// <param name="homepageDossier">The homepage dossier.</param>
        public void ChangePinnedDossierStatusOfPersonalHomepage(HomepageDossier homepageDossier)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var homepageDossierDetail = ctx.HomepageDossiers.FirstOrDefault(item => item.Id == homepageDossier.Id && item.DossierId == homepageDossier.DossierId && item.IsPinned == homepageDossier.IsPinned);
                if (homepageDossierDetail == null) return;
                homepageDossierDetail.IsPinned = !homepageDossier.IsPinned;
                homepageDossierDetail.ModifiedDate = DateTime.Now;
                homepageDossierDetail.IsDeleted = homepageDossier.IsDeleted;
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Gets the added unpinned dossier on homepage count.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns the count of unpinned dossier.</returns>
        public int GetAddedUnpinnedDossierOnHomepageCount(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HomepageDossiers.Count(item => item.UserId == userId && !item.IsPinned && (item.IsDeleted == null || item.IsDeleted == false));
            }
        }

        /// <summary>
        /// Update the unpinned item.
        /// </summary>
        public void UpdateUnpinnedItem(HomepageDossier homepageDossier)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var homepageDossierDetail = ctx.HomepageDossiers.Where(item => !item.IsPinned && (item.IsDeleted == null || item.IsDeleted == false) && item.UserId == homepageDossier.UserId).OrderBy(item => item.ModifiedDate).FirstOrDefault();
                if (homepageDossierDetail == null) return;
                homepageDossierDetail.UserId = homepageDossier.UserId;
                homepageDossierDetail.DossierId = homepageDossier.DossierId;
                homepageDossierDetail.SubDossierDocId = homepageDossier.SubDossierDocId;
                homepageDossierDetail.IsPinned = false;
                homepageDossierDetail.IsDeleted = false;
                homepageDossierDetail.ModifiedDate = DateTime.Now;
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Updates the dossier on homepage.
        /// </summary>
        /// <param name="homepageDossier">The homepage dossier.</param>
        public void UpdateDossierOnHomepage(HomepageDossier homepageDossier)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var homepageDossierItem = homepageDossier.SubDossierDocId.HasValue ? ctx.HomepageDossiers.FirstOrDefault(item => item.UserId == homepageDossier.UserId && item.DossierId == homepageDossier.DossierId && item.SubDossierDocId == homepageDossier.SubDossierDocId) : ctx.HomepageDossiers.FirstOrDefault(item => item.UserId == homepageDossier.UserId && item.DossierId == homepageDossier.DossierId && item.SubDossierDocId == null);
                if (homepageDossierItem == null) return;
                homepageDossierItem.ModifiedDate = homepageDossier.ModifiedDate;
                homepageDossierItem.IsDeleted = false;
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Determines whether [is un pinned dossier deleted] [the specified homepage dossier].
        /// </summary>
        /// <param name="homepageDossier">The homepage dossier.</param>
        /// <returns>Returns the status of deleted dossier exist or not.</returns>
        public bool IsUnpinnedDossierDeleted(HomepageDossier homepageDossier)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var activationDate = DateTime.Now.AddDays(-30);
                return homepageDossier.SubDossierDocId.HasValue ? ctx.HomepageDossiers.Count(item => item.UserId == homepageDossier.UserId && item.ModifiedDate > activationDate && item.IsDeleted == true && item.DossierId == homepageDossier.DossierId && item.SubDossierDocId == homepageDossier.SubDossierDocId) > 0 : ctx.HomepageDossiers.Count(item => item.UserId == homepageDossier.UserId && item.ModifiedDate > activationDate && item.IsDeleted == true && item.DossierId == homepageDossier.DossierId && item.SubDossierDocId == null) > 0;
            }
        }

        /// <summary>
        /// Removes the unused unpinned dossier items.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns the list of all removal homepage dossier Ids.</returns>
        public ICollection<long> RemoveUnusedUnpinnedDossierItems(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var automaticRemovalDate = DateTime.Now.AddDays(-7);
                var unusedUnpinnedDossierItems = ctx.HomepageDossiers.Where(item => item.UserId == userId && !item.IsPinned && (item.IsDeleted == null || item.IsDeleted == false) && item.ModifiedDate < automaticRemovalDate).ToList();
                if (unusedUnpinnedDossierItems.Any())
                {
                    var dossierIds = new List<long>();
                    foreach (var unpinnedDossierItem in unusedUnpinnedDossierItems)
                    {
                        unpinnedDossierItem.IsDeleted = true;
                        unpinnedDossierItem.ModifiedDate = DateTime.Now;
                        dossierIds.Add(unpinnedDossierItem.DossierId);
                    }
                    ctx.SaveChanges();
                    return dossierIds;
                }
                return Enumerable.Empty<long>().ToList();
            }
        }

        /// <summary>
        /// Gets the homepage pinned dossier identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>Returns the homepage pinned dossier Id.</returns>
        public int GetHomepagePinnedDossierId(int userId, long dossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HomepageDossiers.Where(x => x.IsPinned && (x.IsDeleted == null || x.IsDeleted == false) && x.DossierId == dossierId && x.UserId == userId).Select(x => x.Id).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the dossier on homepage count.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns></returns>
        public int GetDossierOnHomepageCount(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HomepageDossiers.Count(item => item.UserId == userId && item.IsPinned);
            }
        }

        /// <summary>
        /// Delete by sub dossier document identifier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="subDossierDocId">The sub dossier document identifier.</param>
        public void DeleteBySubDossierDocId(long dossierId, long subDossierDocId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var homePageDossier = ctx.HomepageDossiers.Where(c => c.DossierId == dossierId && c.SubDossierDocId == subDossierDocId).ToList();
                if (homePageDossier.HasItem())
                {
                    ctx.HomepageDossiers.RemoveRange(homePageDossier);
                    ctx.SaveChanges();
                }
            }
        }

        #endregion
    }
}