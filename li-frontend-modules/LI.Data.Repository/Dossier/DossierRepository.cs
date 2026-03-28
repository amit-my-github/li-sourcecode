using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Globalization;
using System.Linq;
using System.Text;

namespace LI.Data.Repository.Dossier
{
    /// <summary>
    /// Dossier repository class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    public class DossierRepository : RepositoryBase, IDossierRepository
    {
        #region Methods

        /// <summary>
        /// Gets the name of the dossier owner.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>Dossier owner name</returns>
        public string GetDossierOwnerName(long dossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return (from dossier in ctx.Dossiers
                        join appUser in ctx.AppUsers on dossier.UserID equals appUser.UserID
                        where dossier.ID == dossierId && !dossier.MarkDeleted
                        select appUser.FullName).FirstOrDefault();
            }
        }

        /// <summary>
        /// Updates the type of the dossier sharing.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="applyNewSharingType">Type of the apply new sharing.</param>
        /// <param name="privateSharingType">Type of the private sharing.</param>
        public void UpdateDossierSharingType(long dossierId, int applyNewSharingType, int privateSharingType)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var dossierItem = (from dossier in ctx.Dossiers
                                   where dossier.ID == dossierId
                                   select dossier).FirstOrDefault();
                if (dossierItem == null || dossierItem.Type != privateSharingType) return;
                dossierItem.Type = applyNewSharingType;
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Gets the accessible dossiers.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierIds">The dossier ids.</param>
        /// <param name="dossierAuthorizationMode">The dossier authorization mode.</param>
        /// <returns>
        /// Returns accessible dossiers
        /// </returns>
        public DataSet GetAccessibleDossiers(int userId, ICollection<long> dossierIds, DossierAuthorizationMode dossierAuthorizationMode)
        {
            DataSet accessibleDossiers = null;
            if (dossierIds.HasItem())
            {
                using (var objDb = new DatabaseHelper(ConnectionString))
                {
                    var sql = " SELECT Dossier.ID AS DossierId FROM Dossier WHERE Dossier.MarkDeleted <> 1 AND Dossier.UserID=@UserId AND Dossier.ID IN ({0}) ";
                    if (dossierAuthorizationMode == DossierAuthorizationMode.WriteAccess)
                    {
                        sql += " UNION SELECT SharedDossiers.DossierID AS DossierId FROM SharedDossiers  WHERE SharedDossiers.UserID=@UserId AND SharedDossiers.DossierID IN ({0})  AND SharedDossiers.AccessRights=@AccessRights AND ( SharedDossiers.AddedFrom IN ( '" + DossierSharingAddedFromType.Department + "' , '" + DossierSharingAddedFromType.Individual + "' , '" + DossierSharingAddedFromType.Company + "' ) OR (SharedDossiers.AddedFrom = '" + DossierSharingAddedFromType.External + "'   AND SharedDossiers.IsInvitationAccepted=1  AND SharedDossiers.ApprovalStatus='" + ExternalDossierSharingApprovalStatus.Accepted + "' ))";
                        objDb.AddParameter("@AccessRights", SharingAccessType.Write, DbType.AnsiString);
                    }
                    else if (dossierAuthorizationMode == DossierAuthorizationMode.Access)
                    {
                        sql += " UNION ";
                        sql += " SELECT SharedDossiers.DossierID AS DossierId FROM SharedDossiers  WHERE SharedDossiers.UserID=@UserId AND SharedDossiers.DossierID IN ({0})";
                        sql += " AND ( SharedDossiers.AddedFrom IN  ('" + DossierSharingAddedFromType.Department + "','" + DossierSharingAddedFromType.Individual + "','" + DossierSharingAddedFromType.Company + "') ";
                        sql += " OR (SharedDossiers.AddedFrom IN ('" + DossierSharingAddedFromType.External + "')  AND SharedDossiers.IsInvitationAccepted = 1 AND SharedDossiers.ApprovalStatus = '" + ExternalDossierSharingApprovalStatus.Accepted + "' ))";
                        sql += " UNION ";
                        sql += " SELECT d.ID AS DossierId FROM SharedDossiers Sd INNER JOIN Dossier d ON d.ParentNewsletterId = Sd.DossierID WHERE sd.UserID=@UserId AND sd.DossierID IN (SELECT D1.ParentNewsletterId FROM Dossier D1 WHERE D1.ID IN ({0}))  AND d.Id IN ({0})";
                        sql += " UNION ";
                        sql += " SELECT Dossier.ID AS DossierId FROM  Dossier WHERE  Dossier.UserID <> @UserId AND Dossier.MarkDeleted = 0 AND Dossier.IsPublic = 1 AND Dossier.ID NOT IN (SELECT DossierID FROM  SharedDossiers WHERE  UserID =@UserId) ";
                        sql += " AND Dossier.UserID IN (SELECT UserID FROM  AppUser WHERE  CompID =(SELECT Company.CompID FROM Company JOIN AppUser ON Company.CompID = AppUser.CompID WHERE AppUser.UserID = @UserId ) AND MarkDeleted <> 'Y') ";
                        sql += " AND Dossier.UserID NOT IN ( SELECT UserID FROM  AppUser WHERE  Cast(CONVERT(VARCHAR, Getdate(), 101) AS DATETIME) > Cast(CONVERT(VARCHAR, AppUser.EndDate, 101) AS DATETIME) ";
                        sql += " OR Cast( CONVERT(VARCHAR, AppUser.StartDate, 101) AS DATETIME) > Cast(CONVERT(VARCHAR, Getdate(), 101) AS DATETIME)) AND Dossier.ID IN ({0})";
                    }
                    objDb.AddParameter("@UserId", userId);
                    var param = objDb.AddParameters("d", dossierIds.ToList());
                    accessibleDossiers = objDb.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, sql, param));
                }
            }
            return accessibleDossiers;
        }

        /// <summary>
        /// Gets the pending note.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="noteIds">The note ids.</param>
        /// <returns>
        /// Returns pending dossier note
        /// </returns>
        public DataSet GetPendingNotes(long dossierId, int userId, ICollection<long> noteIds)
        {
            DataSet pendingDossiersDocuments;
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var paramNoteIds = string.Empty;
                var sql = " Select * FROM (  ";
                sql += " Select DossierDoc.SortingPrio as 'SortingPriority' ,DossierNote.Uuid as 'ID',DossierNote.Title as 'Title', DossierNote.[Text] as 'Subtitle',DossierNote.ID as NoteId  ,DossierDoc.ID as DossierDocumentId ,'" + DossierDocumentType.Note + "' as 'SpecialType',Url,Null As 'DossierDocID', ISNULL(DossierNote.PublicationDate,DossierNote.DateAdded) AS DateUpdated ";
                sql += " from Dossier inner join DossierDoc on Dossier.ID= DossierDoc.DossierID inner join DossierNote on DossierDoc.DossierNoteID = DossierNote.ID Where Dossier.MarkDeleted <>1 and DossierDoc.DocType='" + DossierDocumentType.Note + "' and  Dossier.ID=@DossierId and DossierNote.Status='" + DossierNoteStatus.Pending + "' AND (DossierNote.IsPublic=1 OR (DossierNote.IsPublic=0 AND DossierNote.UserID=@UserID)) ";
                if (noteIds != null && noteIds.Count > 0)
                {
                    sql += " AND DossierNote.ID IN ({0}) ";
                    paramNoteIds = objDb.AddParameters("n", noteIds);
                }
                sql += " ) As T ORDER BY SortingPriority  ";
                objDb.AddParameter("@DossierId", dossierId);
                objDb.AddParameter("@UserID", userId);
                pendingDossiersDocuments = !string.IsNullOrWhiteSpace(paramNoteIds) ? objDb.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, sql, paramNoteIds)) : objDb.ExecuteDataSet(sql);
            }

            return pendingDossiersDocuments;
        }

        /// <summary>
        /// Gets the dossier owner email.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Dossier owner information
        /// </returns>
        public AppUser GetDossierOwnerInformation(long dossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return (from dossier in ctx.Dossiers
                        join appUser in ctx.AppUsers on dossier.UserID equals appUser.UserID
                        where dossier.ID == dossierId
                        select appUser).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the name of the dossier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Get dossier name
        /// </returns>
        public string GetDossierName(long dossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Dossiers.Where(dossier => dossier.ID == dossierId).Select(dossier => dossier.Name).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the dossier use BCC to send newsletter.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns></returns>
        public bool GetDossierUseBccToSendNewsletter(long dossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Dossiers.Where(dossier => dossier.ID == dossierId).Select(dossier => dossier.UseBccToSendNewsletter).FirstOrDefault();
            }
        }

        /// <summary>
        /// Checks the type of the dossier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// return true when dossier is collection type otherwise false
        /// </returns>
        public bool IsDossierCollectionType(long dossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var dossierObject = ctx.Dossiers.FirstOrDefault(dossier => dossier.DossierType == DossierType.Collection && dossier.ID == dossierId);
                if (dossierObject != null)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Gets the shared pado list by user ids.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        public DataSet GetSharedPadoListByUserIds(ICollection<int> userIds)
        {
            var sharingType = new List<int> { SharingTypes.Group, SharingTypes.Company };
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT ID, Name, 'D' AS TypeFlag, 'Dossier' AS TypeName, UserId FROM Dossier ");
            sqlQuery.Append("WHERE UserId IN ({0}) AND MarkDeleted = @MarkDeleted AND Type IN ({1}) ");
            sqlQuery.Append("UNION SELECT ID, Name, 'A' AS TypeFlag, 'Attendering' AS TypeName, UserId FROM Alert ");
            sqlQuery.Append("WHERE UserId IN ({0}) AND MarkDeleted = @MarkDeleted AND Type IN ({1}) AND SearchType <> @SearchType ");
            sqlQuery.Append("UNION SELECT ID, Name, 'P' AS TypeFlag, 'Voorselectie' AS TypeName, UserId FROM PreselectionProfiles ");
            sqlQuery.Append("WHERE UserId IN ({0}) AND MarkDeleted = @MarkDeleted AND SharingType IN ({2}) ");
            sqlQuery.Append("ORDER By TypeName, Name");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@MarkDeleted", 0);
                objDb.AddParameter("@SearchType", Core.Common.Constants.SearchType.Library, DbType.AnsiString);
                var paramUser = objDb.AddParameters("u", userIds.ToList());
                var paramType = objDb.AddParameters("t", sharingType);
                var paramSharingType = objDb.AddParameters("s", sharingType);
                return objDb.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, sqlQuery.ToString(), paramUser, paramType, paramSharingType));
            }
        }

        /// <summary>
        /// Gets the dossier notes.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        public DataSet GetDossierNotes(int dossierId, int userId)
        {
            var commonQuery = new StringBuilder();
            commonQuery.Append("SELECT DossierDoc.DossierID , DossierNote.DocumentID , DossierNote.UserID , DossierNote.Uuid , DossierNote.Title , DossierNote.Text , DossierNote.Status , DossierNote.IsPublic ");
            commonQuery.Append("FROM DossierDoc ");

            var sqlQuery = new StringBuilder();
            sqlQuery.Append(commonQuery);
            sqlQuery.Append("INNER JOIN DossierNote ON DossierDoc.ID = DossierNote.DossierDocID ");
            sqlQuery.Append("WHERE DossierID = @DossierID AND DossierNote.UserID = @UserId AND IsPublic = @IsPublic ");
            sqlQuery.Append("UNION ");
            sqlQuery.Append(commonQuery);
            sqlQuery.Append("INNER JOIN DossierNote ON DossierDoc.DossierNoteID = DossierNote.ID ");
            sqlQuery.Append("WHERE DossierID = @DossierID AND DossierNote.UserID = @UserId AND IsPublic = @IsPublic ");

            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@DossierID", dossierId);
                objDb.AddParameter("@UserId", userId);
                objDb.AddParameter("@IsPublic", 0);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the dossier overview report data.
        /// </summary>
        /// <param name="dossierOverviewReport">The dossier overview report.</param>
        /// <returns>
        /// Returns dossier overview data along with total count
        /// </returns>
        public DataSet GetDossierOverviewReportData(DossierOverviewReportCriteria dossierOverviewReport)
        {
            if (dossierOverviewReport != null)
            {
                var dossierListQuery = new StringBuilder();
                var totalQuery = new StringBuilder();
                var commonQuery = new StringBuilder();
                commonQuery.Append("FROM Dossier, AppUser, Company ");
                commonQuery.Append("WHERE Dossier.UserId = AppUser.UserId AND Company.CompId = Appuser.CompId AND Dossier.MarkDeleted = 0 ");
                commonQuery.Append("AND AppUser.markdeleted <> 'Y' AND Company.MarkDeleted <> 'Y' ");
                commonQuery.Append("AND Dossier.UserId IN ( SELECT UserId FROM AppUser U, Company C WHERE C.CompId = U.CompId AND U.MarkDeleted <> 'Y' AND C.MarkDeleted <> 'Y' ) ");
                commonQuery.Append("AND AppUser.CompId = @CompanyId ");
                if (!string.IsNullOrWhiteSpace(dossierOverviewReport.SearchText))
                {
                    commonQuery.Append(string.Equals(dossierOverviewReport.SearchBy, DossierReportSearchByOptions.DossierName, StringComparison.OrdinalIgnoreCase) ? "AND Dossier.Name like @SearchText " : "AND AppUser.FullName like @SearchText ");
                }

                if (dossierOverviewReport.Department != null)
                {
                    commonQuery.Append(string.IsNullOrWhiteSpace(dossierOverviewReport.Department) ? "AND (AppUser.Department is null OR LTRIM(RTRIM(AppUser.Department)) = '') " : "AND AppUser.Department = @Department ");
                }

                dossierListQuery.Append("SELECT * FROM ( ");
                dossierListQuery.Append("SELECT ROW_NUMBER() OVER(ORDER BY " + ParseSortOrder(dossierOverviewReport.SortOrder) + ") AS RowNum,TMP.Department,TMP.FullName,TMP.Name,TMP.ID,TMP.TotalSharedDoc,TMP.Type,TMP.LastChangedDate,TMP.TotalDocs,TMP.ParentNewsletterId ");
                dossierListQuery.Append("FROM (SELECT AppUser.Department, AppUser.FullName, Dossier.Name, Dossier.Id, Dossier.ParentNewsletterId, ");
                dossierListQuery.Append("( ");
                dossierListQuery.Append("SELECT COUNT(*) FROM SharedDossiers WHERE SharedDossiers.DossierId = Dossier.Id ");
                dossierListQuery.Append("AND SharedDossiers.UserId IN ");
                dossierListQuery.Append("(SELECT UserID FROM AppUser U, Company C WHERE C.CompId = U.CompId AND U.MarkDeleted <> 'Y' AND C.MarkDeleted <> 'Y') ");
                dossierListQuery.Append(") AS TotalSharedDoc, ");
                dossierListQuery.Append("Dossier.Type, LastChangeddate, ");
                dossierListQuery.Append("(SELECT COUNT(*) FROM dossierdoc WHERE DossierId = Dossier.Id AND DossierDoc.DossierHeaderId IS NULL) AS TotalDocs ");
                dossierListQuery.Append(commonQuery);
                dossierListQuery.Append(")AS TMP ");
                dossierListQuery.Append(") AS DossierReport ");
                if (dossierOverviewReport.PageSize.HasValue)
                {
                    dossierListQuery.Append("WHERE DossierReport.RowNum BETWEEN @startOffset AND @pageSize");
                }

                totalQuery.Append("SELECT COUNT(*) AS Count ");
                totalQuery.Append(commonQuery);

                DataSet dossierData;
                DataSet dossierCount;

                using (var objDbForDossierData = new DatabaseHelper(ConnectionString))
                {
                    objDbForDossierData.AddParameter("@CompanyId", dossierOverviewReport.CompanyId);
                    if (!string.IsNullOrWhiteSpace(dossierOverviewReport.SearchText))
                    {
                        objDbForDossierData.AddParameter("@SearchText", string.Format(CultureInfo.InvariantCulture, "%{0}%", dossierOverviewReport.SearchText.Trim()));
                    }

                    if (dossierOverviewReport.Department != null)
                    {
                        objDbForDossierData.AddParameter("@Department", dossierOverviewReport.Department.Trim(), DbType.AnsiString);
                    }

                    if (dossierOverviewReport.PageSize.HasValue)
                    {
                        objDbForDossierData.AddParameter("@startOffset", dossierOverviewReport.StartOffset);
                        objDbForDossierData.AddParameter("@pageSize", dossierOverviewReport.PageSize.Value);
                    }

                    dossierData = objDbForDossierData.ExecuteDataSet(dossierListQuery.ToString());
                }

                using (var objDbForTotalCount = new DatabaseHelper(ConnectionString))
                {
                    objDbForTotalCount.AddParameter("@CompanyId", dossierOverviewReport.CompanyId);
                    if (!string.IsNullOrWhiteSpace(dossierOverviewReport.SearchText))
                    {
                        objDbForTotalCount.AddParameter("@SearchText", string.Format(CultureInfo.InvariantCulture, "%{0}%", dossierOverviewReport.SearchText.Trim()));
                    }

                    if (dossierOverviewReport.Department != null)
                    {
                        objDbForTotalCount.AddParameter("@Department", dossierOverviewReport.Department.Trim(), DbType.AnsiString);
                    }

                    if (dossierOverviewReport.PageSize.HasValue)
                    {
                        objDbForTotalCount.AddParameter("@startOffset", dossierOverviewReport.StartOffset);
                        objDbForTotalCount.AddParameter("@pageSize", dossierOverviewReport.PageSize.Value);
                    }

                    dossierCount = objDbForTotalCount.ExecuteDataSet(totalQuery.ToString());
                }

                var dsFinal = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                if (dossierData != null && dossierData.Tables.Count > 0)
                {
                    dossierData.Tables[0].TableName = "DossiersData";
                    dsFinal.Tables.Add(dossierData.Tables[0].Copy());
                }

                if (dossierCount != null && dossierCount.Tables.Count > 0)
                {
                    dossierCount.Tables[0].TableName = "DossiersTotal";
                    dsFinal.Tables.Add(dossierCount.Tables[0].Copy());
                }

                return dsFinal;
            }

            return null;
        }

        /// <summary>
        /// Deletes the dossiers.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierIds">The dossier ids.</param>
        public void DeleteDossiers(int userId, ICollection<long> dossierIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var dossierDetails = ctx.Dossiers.Where(x => x.UserID == userId);
                dossierDetails = (dossierIds != null && dossierIds.Any()) ? dossierDetails.Where(x => !dossierIds.Contains(x.ID)) : dossierDetails;
                foreach (var dossierDetail in dossierDetails)
                {
                    dossierDetail.MarkDeleted = true;
                    dossierDetail.DeletedOn = DateTime.Now;
                }

                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Parses the sort order.
        /// </summary>
        /// <param name="dossierReportSortOrder">The dossier report sort order.</param>
        /// <returns>
        /// Returns String
        /// </returns>
        private static string ParseSortOrder(string dossierReportSortOrder)
        {
            switch (dossierReportSortOrder)
            {
                case DossierReportSortOptions.DocumentCount:
                    return "TMP.TotalDocs DESC";
                case DossierReportSortOptions.Owner:
                    return "TMP.FullName";
                case DossierReportSortOptions.SharedWith:
                    return "TMP.TotalSharedDoc";
                case DossierReportSortOptions.LastUpdated:
                    return "TMP.LastChangedDate";
                case DossierReportSortOptions.SharingType:
                    return "TMP.Type";
                default:
                    return "TMP.Name";
            }
        }

        /// <summary>
        /// Changes the dossier owner on delete.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="newOwnerId">The new owner identifier.</param>
        /// <param name="dossierIds">The dossier ids.</param>
        public void ChangeDossierOwnerOnDelete(int userId, int newOwnerId, ICollection<long> dossierIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var dossierDetails = ctx.Dossiers.Where(x => x.UserID == userId && dossierIds.Contains(x.ID));
                foreach (var dossierDetail in dossierDetails)
                {
                    dossierDetail.UserID = newOwnerId;
                }

                ctx.SaveChanges();
            }

        }

        /// <summary>
        /// Gets the external dossier data.
        /// </summary>
        /// <param name="externalDossierCriteria">The external dossier criteria.</param>
        /// <returns>
        /// Returns external dossier data along with total count
        /// </returns>
        public DataSet GetExternalDossierData(ExternalDossierReportCriteria externalDossierCriteria)
        {
            if (externalDossierCriteria != null)
            {
                var externalDossierQuery = new StringBuilder();
                var commonQuery = new StringBuilder();
                commonQuery.Append("FROM DOSSIER INNER JOIN SHAREDDOSSIERS ON DOSSIER.ID = SHAREDDOSSIERS.DOSSIERID ");
                commonQuery.Append("INNER JOIN APPUSER ON APPUSER.USERID = DOSSIER.USERID INNER JOIN COMPANY ON COMPANY.COMPID= APPUSER.COMPID ");
                commonQuery.Append("WHERE DOSSIER.MARKDELETED = 0 AND APPUSER.MARKDELETED <> 'Y' AND COMPANY.MARKDELETED <> 'Y' ");
                commonQuery.Append("AND SHAREDDOSSIERS.ADDEDFROM='" + DossierSharingAddedFromType.External + "'  ");
                commonQuery.Append("AND COMPANY.COMPID=@CompanyId ");
                if (!string.IsNullOrWhiteSpace(externalDossierCriteria.ApprovalStatus))
                {
                    commonQuery.Append("AND SHAREDDOSSIERS.APPROVALSTATUS=@ApprovalStatus ");
                }

                externalDossierQuery.Append("SELECT * FROM (  ");
                externalDossierQuery.Append("SELECT  ROW_NUMBER() OVER(ORDER BY ID) AS RowNum ,* FROM ( ");
                externalDossierQuery.Append("SELECT DISTINCT SHAREDDOSSIERS.ID,  ");
                externalDossierQuery.Append("(SELECT FULLNAME FROM APPUSER WHERE APPUSER.USERID=DOSSIER.USERID) AS OWNERNAME, ");
                externalDossierQuery.Append("DOSSIER.NAME AS DOSSIERNAME, ");
                externalDossierQuery.Append("(SELECT EMAIL FROM APPUSER WHERE APPUSER.USERID=SHAREDDOSSIERS.USERID ) AS SHAREDUSEREMAIL, ");
                externalDossierQuery.Append("SHAREDDOSSIERS.APPROVALSTATUS ");
                if (!externalDossierCriteria.IsCompanyAdmin)
                {
                    externalDossierQuery.Append(" ,(SELECT NAME FROM COMPANY INNER JOIN APPUSER ON COMPANY.COMPID = APPUSER.COMPID AND APPUSER.USERID =SHAREDDOSSIERS.USERID ) AS COMPANYNAME ");
                }

                externalDossierQuery.Append(commonQuery);
                externalDossierQuery.Append(" ) AS  temp ");
                externalDossierQuery.Append(" ) AS  DOSSIERREPORT ");
                if (externalDossierCriteria.PageSize.HasValue)
                {
                    externalDossierQuery.Append("WHERE DOSSIERREPORT.ROWNUM BETWEEN @StartOffset AND @PageSize");
                }

                externalDossierQuery.Append(" ORDER BY " + ParseSortingOptions(externalDossierCriteria.SortOrder) + "   ");
                DataSet dossierData;
                using (var objDbForDossierData = new DatabaseHelper(ConnectionString))
                {
                    objDbForDossierData.AddParameter("@CompanyId", externalDossierCriteria.CompanyId);
                    if (externalDossierCriteria.PageSize.HasValue)
                    {
                        objDbForDossierData.AddParameter("@StartOffset", externalDossierCriteria.StartOffset);
                        objDbForDossierData.AddParameter("@PageSize", externalDossierCriteria.PageSize.Value);
                    }

                    if (!string.IsNullOrWhiteSpace(externalDossierCriteria.ApprovalStatus))
                    {
                        objDbForDossierData.AddParameter("@ApprovalStatus", externalDossierCriteria.ApprovalStatus, DbType.AnsiString);
                    }

                    dossierData = objDbForDossierData.ExecuteDataSet(externalDossierQuery.ToString());
                }

                var dsFinal = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                using (var dossierTotal = new DataTable())
                {
                    dossierTotal.TableName = "DossiersTotal";
                    dossierTotal.Locale = CultureInfo.InvariantCulture;
                    dossierTotal.Columns.Add("Count", typeof(int));
                    if (dossierData != null && dossierData.Tables.Count > 0)
                    {
                        dossierData.Tables[0].TableName = "DossiersData";
                        dsFinal.Tables.Add(dossierData.Tables[0].Copy());
                        dossierTotal.Rows.Add(dossierData.Tables[0].Rows.Count);
                        dsFinal.Tables.Add(dossierTotal.Copy());
                    }
                }

                return dsFinal;
            }

            return null;
        }

        /// <summary>
        /// Gets the related dossiers.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>
        /// Returns related dossiers
        /// </returns>
        public DataSet GetRelatedDossiers(int userId, string documentId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT DISTINCT DossierId,DossierName,DocumentAddedDate FROM (SELECT D.ID as DossierId, D.Name AS DossierName,DD.DocAddedDate AS DocumentAddedDate FROM Dossier D INNER JOIN DossierDoc DD ON D.ID=DD.DossierId ");
            sqlQuery.Append("WHERE DD.DocumentID=@DocumentId AND D.UserId=@UserId AND D.MarkDeleted=0 ");
            sqlQuery.Append("UNION ALL ");
            sqlQuery.Append("SELECT D.ID as DossierId, D.Name AS DossierName,DD.DocAddedDate AS DocumentAddedDate FROM Dossier D INNER JOIN DossierDoc DD ON D.ID = DD.DossierId INNER JOIN SharedDossiers SD ON D.ID=SD.DossierId WHERE DD.DocumentID=@DocumentId AND SD.UserId=@UserId AND D.MarkDeleted=0 ");
            sqlQuery.Append("AND (SD.AddedFrom IN ('" + DossierSharingAddedFromType.Department + "','" + DossierSharingAddedFromType.Individual + "','" + DossierSharingAddedFromType.Company + "') OR (SD.AddedFrom IN ('" + DossierSharingAddedFromType.External + "')  AND SD.IsInvitationAccepted=1  AND SD.ApprovalStatus='" + ExternalDossierSharingApprovalStatus.Accepted + "')) ");
            sqlQuery.Append("UNION ALL ");
            sqlQuery.Append("SELECT D.ID as DossierId, D.Name AS DossierName,DD.DocAddedDate AS DocumentAddedDate FROM Dossier D INNER JOIN DossierDoc DD ON D.ID=DD.DossierId INNER JOIN AppUser U ON D.UserId=U.UserId INNER JOIN AppUser C ON C.CompId=U.CompId ");
            sqlQuery.Append("WHERE DD.DocumentID=@DocumentId AND D.IsPublic=1 AND D.MarkDeleted=0 AND D.UserId<>@UserId AND C.UserId=@UserId AND D.ID NOT IN (SELECT DossierId FROM SharedDossiers WHERE UserId=@UserId)) AS A Order by A.DossierName");

            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@DocumentId", documentId, DbType.AnsiString);
                objDb.AddParameter("@UserId", userId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the documents added in dossier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="documentIds">The document ids.</param>
        /// <returns>Return document added dossier</returns>
        public DataSet GetDocumentsAddedInDossier(int userId, ICollection<string> documentIds)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT DocumentID FROM DossierDoc WITH(NOLOCK) WHERE DocumentID IN ({0}) AND DossierID IN ");
            sqlQuery.Append("(SELECT D.ID FROM Dossier D WITH(NOLOCK) WHERE D.UserId=@UserId AND D.MarkDeleted=0 ");
            sqlQuery.Append("UNION ALL ");
            sqlQuery.Append("SELECT D.ID FROM Dossier D WITH(NOLOCK) INNER JOIN SharedDossiers SD ON D.ID=SD.DossierId WHERE SD.UserId=@UserId AND D.MarkDeleted=0 AND (SD.AddedFrom IN ('" + DossierSharingAddedFromType.Department + "','" + DossierSharingAddedFromType.Individual + "','" + DossierSharingAddedFromType.Company + "') OR (SD.AddedFrom IN ('" + DossierSharingAddedFromType.External + "') ");
            sqlQuery.Append("AND SD.IsInvitationAccepted=1 AND SD.ApprovalStatus='" + ExternalDossierSharingApprovalStatus.Accepted + "')) ");
            sqlQuery.Append("UNION ALL  ");
            sqlQuery.Append("SELECT D.ID  FROM Dossier D WITH(NOLOCK) INNER JOIN AppUser U ON D.UserId=U.UserId INNER JOIN AppUser C ON C.CompId=U.CompId WHERE D.IsPublic=1 AND D.MarkDeleted=0 AND D.UserId<>@UserId AND  ");
            sqlQuery.Append("C.UserId=@UserId AND D.ID NOT IN (SELECT DossierId FROM SharedDossiers WITH(NOLOCK) WHERE UserId=@UserId)) ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var documentIdParameter = objDb.AddParameters("a", documentIds.Distinct().ToList(), DbType.AnsiString);
                objDb.AddParameter("@UserId", userId);
                return objDb.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, sqlQuery.ToString(), documentIdParameter));
            }
        }

        /// <summary>
        /// Gets the dossier information.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns dossier information
        /// </returns>
        public DossierDTO GetDossierInformation(long dossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Dossiers.Join(ctx.AppUsers, dossier => dossier.UserID, appuser => appuser.UserID, (dossier, appuser) => new { Dossier = dossier, AppUser = appuser }).Where(item => item.Dossier.ID == dossierId && item.Dossier.MarkDeleted.Equals(false)).Select(item => new DossierDTO { ID = item.Dossier.ID, UserID = item.Dossier.UserID, LastChangedDate = item.Dossier.LastChangedDate, Remarks = item.Dossier.Remarks, Type = item.Dossier.Type, IsPublic = item.Dossier.IsPublic, MarkDeleted = item.Dossier.MarkDeleted, SendNotification = item.Dossier.SendNotification, CompanyAccessRights = item.Dossier.CompanyAccessRights, UserFullName = item.AppUser.FullName, Name = item.Dossier.Name, NewsletterDistributionListType = item.Dossier.NewsletterDistributionListType, LastNewsletterSentOn = item.Dossier.LastNewsletterSentOn, DossierType = item.Dossier.DossierType, SubscribeFrom = item.Dossier.SubscribeFrom, SubscriptionFrequency = item.Dossier.SubscriptionFrequency, ParentNewsletterId = item.Dossier.ParentNewsletterId, UseBccToSendNewsletter = item.Dossier.UseBccToSendNewsletter, IsAllowDeletionAfterNewsletterSent = item.Dossier.IsAllowDeletionAfterNewsletterSent, EnableSharingWithExternalCompany = item.Dossier.EnableSharingWithExternalCompany }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the dossier information.
        /// </summary>
        /// <param name="userId">The dossier identifier.</param>
        /// <returns>
        /// Returns dossier information
        /// </returns>
        public ICollection<DossierDTO> GetDossierInformationByUserId(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Dossiers.Where(x => x.UserID == userId && !x.MarkDeleted).Select(item => new DossierDTO { ID = item.ID, Name = item.Name, DossierType = item.DossierType }).ToList();
            }
        }

        /// <summary>
        /// Gets the owner company identifier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns owner companyid
        /// </returns>
        public int GetOwnerCompanyId(long dossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Dossiers.Join(ctx.AppUsers, dossier => dossier.UserID, appuser => appuser.UserID, (dossier, appuser) => new { Dossier = dossier, AppUser = appuser }).Where(item => item.Dossier.ID == dossierId && item.Dossier.MarkDeleted.Equals(false)).Select(item => item.AppUser.CompID).FirstOrDefault();
            }
        }

        /// <summary>
        /// Validates the dossier.
        /// </summary>
        /// <param name="dossier">The dossier.</param>
        /// <returns>Return the valid dossier id</returns>
        public long GetDossierByNameOrId(Entity.Dossier dossier)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var q = (from t in ctx.Dossiers
                         where t.UserID == dossier.UserID && !t.MarkDeleted
                         select new { t.ID, t.Name, t.IsDefaultNotesDossier }).Union(from d in ctx.Dossiers
                                                                                     join s in ctx.SharedDossiers on d.ID equals s.DossierID
                                                                                     where s.UserID == dossier.UserID && !d.MarkDeleted && s.AccessRights == SharingAccessType.Write && (new List<string> { DossierSharingAddedFromType.Department, DossierSharingAddedFromType.Individual, DossierSharingAddedFromType.Company }.Contains(s.AddedFrom) || (new List<string> { DossierSharingAddedFromType.External }.Contains(s.AddedFrom) && s.IsInvitationAccepted == true && s.ApprovalStatus == ExternalDossierSharingApprovalStatus.Accepted))
                                                                                     orderby s.UserID, s.DossierID
                                                                                     select new { d.ID, d.Name, d.IsDefaultNotesDossier });
#pragma warning disable IDE0045 // Convert to conditional expression
                if (dossier.ID > 0)
                {
                    q = q.Where(x => x.ID == dossier.ID);
                }
                else
                {
                    q = !string.IsNullOrWhiteSpace(dossier.Name)
                        ? q.Where(x => x.Name == dossier.Name)
                        : q.Where(x => x.IsDefaultNotesDossier == true || x.Name == DefaultDossierName.NoteDossier);
                }
#pragma warning restore IDE0045 // Convert to conditional expression

                return q.Select(x => x.ID).FirstOrDefault();
            }
        }

        /// <summary>
        /// Updates the dossier.
        /// </summary>
        /// <param name="dossier">The dossier.</param>
        /// <returns>Returns true if dossier updated else false.</returns>
        public bool UpdateDossier(Entity.Dossier dossier)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var dossierData = ctx.Dossiers.FirstOrDefault(x => x.UserID == dossier.UserID && x.ID == dossier.ID);
                if (dossierData != null)
                {
                    dossierData.Name = dossier.Name;
                    dossierData.LastChangedDate = DateTime.Now;
                    dossierData.Remarks = dossier.Remarks;
                    ctx.SaveChanges();
                    return true;
                }

                return false;
            }
        }

        /// <summary>
        /// Gets the user collections.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns collection
        /// </returns>
        public DataSet GetUserCollections(int userId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT Id FROM Dossier WHERE UserID=@UserId AND DossierType=@DossierType AND MarkDeleted=0 ");
            sqlQuery.Append("UNION ");
            sqlQuery.Append("SELECT DossierId as Id FROM Dossier d INNER JOIN SharedDossiers sd ON d.ID=sd.DossierID WHERE sd.UserID=@UserId AND DossierType=@DossierType AND MarkDeleted=0 AND (sd.AddedFrom IN('D','I','C') OR (sd.AddedFrom='E' AND sd.IsInvitationAccepted=1 AND sd.ApprovalStatus = @ApprovalStatus)) ");
            sqlQuery.Append("UNION ");
            sqlQuery.Append("SELECT Id FROM Dossier WHERE IsPublic=1 AND UserID<>@UserId AND MarkDeleted=0 AND DossierType=@DossierType AND ID NOT IN (SELECT DossierID FROM SharedDossiers WHERE UserID=@UserId) AND UserID in (SELECT UserID FROM AppUser WHERE compid=(SELECT compid FROM appuser WHERE userid=@UserId) AND MarkDeleted<>'Y') AND UserID NOT IN (SELECT UserID FROM AppUser WHERE CAST(CONVERT(varchar,GETDATE(),101) as datetime) > CAST(CONVERT(varchar,EndDate,101) as datetime) OR CAST(CONVERT(varchar,StartDate,101) as datetime) > cast(convert(varchar,getdate(),101) as datetime)) ");

            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@UserId", userId);
                objDb.AddParameter("@DossierType", DossierType.Collection, DbType.AnsiString);
                objDb.AddParameter("@ApprovalStatus", ExternalDossierSharingApprovalStatus.Accepted, DbType.AnsiString);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the collection detail.
        /// </summary>
        /// <param name="collectionId">The collection identifier.</param>
        /// <returns>
        /// Returns collection detail
        /// </returns>
        public ICollection<DossierDocDTO> GetCollectionDetail(ICollection<long> collectionId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Dossiers.Join(ctx.DossierDocs, dossier => dossier.ID, dossierdoc => dossierdoc.DossierID, (dossier, dossierdoc) => new { Dossier = dossier, DossierDoc = dossierdoc }).Where(item => collectionId.Contains(item.Dossier.ID) && (item.DossierDoc.DocType.Equals(DossierDocumentType.Source) || item.DossierDoc.DocType.Equals(DossierDocumentType.Catalog)) && item.DossierDoc.DocumentID != null).Select(item => new DossierDocDTO { DossierID = item.Dossier.ID, DossierName = item.Dossier.Name, DocumentID = item.DossierDoc.DocumentID }).ToList();
            }
        }

        /// <summary>
        /// Gets the sub dossier details.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns sub dossier details
        /// </returns>
        public ICollection<DossierDocDTO> GetSubDossierDetails(long dossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.DossierDocs.Join(ctx.DossierHeaders, dossierdoc => dossierdoc.DossierHeaderID, dossierheader => dossierheader.ID, (dossierdoc, dossierheader) => new { Dossierheader = dossierheader, DossierDoc = dossierdoc }).Where(item => item.DossierDoc.DossierID == dossierId).Select(item => new DossierDocDTO { ID = item.DossierDoc.ID, Level = item.Dossierheader.Level, SortingPrio = item.DossierDoc.SortingPrio }).OrderBy(item => item.SortingPrio).ToList();
            }
        }

        /// <summary>
        /// Gets the sub dossier details.
        /// </summary>
        /// <param name="subDossierIds">The sub dossier ids.</param>
        /// <returns>Returns sub dossier details</returns>
        public DataSet GetSubDossierDetails(ICollection<long> subDossierIds)
        {
            DataSet subDossierDetails;
            var sqlQuery = new StringBuilder("SELECT DossierDoc.ID as SubDossierDocumentId, DossierDoc.DossierID,DossierDoc.DossierHeaderID,DossierHeader.Level,Dossier.DossierType FROM DossierDoc ");
            sqlQuery.Append("INNER JOIN DossierHeader on DossierHeader.ID = DossierDoc.DossierHeaderID  ");
            sqlQuery.Append("INNER JOIN Dossier ON Dossier.ID = DossierDoc.DossierID ");
            sqlQuery.Append("WHERE DossierDoc.ID IN({0})");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("s", subDossierIds.ToList());
                subDossierDetails = objDb.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, sqlQuery.ToString(), param));
            }

            return subDossierDetails;
        }

        /// <summary>
        /// Parses the external dossier sort order.
        /// </summary>
        /// <param name="externaldossierReportSortOrder">The external dossier report sort order.</param>
        /// <returns>
        /// Returns String
        /// </returns>
        private static string ParseSortingOptions(string externaldossierReportSortOrder)
        {
            switch (externaldossierReportSortOrder)
            {
                case ExternalDossierReportSortOptions.Company:
                    return "COMPANYNAME";
                case ExternalDossierReportSortOptions.SharedUser:
                    return "SHAREDUSEREMAIL";
                default:
                    return "DOSSIERNAME";
            }
        }

        /// <summary>
        /// Gets the dossier sharing informations.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns dossier
        /// </returns>
        public DossierDTO GetSharingInformation(long dossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Dossiers.Where(d => d.ID == dossierId && !d.MarkDeleted).Select(d => new DossierDTO
                { Type = d.Type, UserID = d.UserID }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Totals the dossiers by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns total number of dossiers w.r.t user id
        /// </returns>
        public int TotalDossiersByUserId(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Dossiers.Count(d => d.UserID == userId && !d.MarkDeleted);
            }
        }

        /// <summary>
        /// Creates the new dossier.
        /// </summary>
        /// <param name="dossier">The dossier.</param>
        /// <returns>Return the new create dossier id</returns>
        public long CreateNewDossier(Entity.Dossier dossier)
        {
            if (dossier != null)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    ctx.Dossiers.Add(dossier);
                    ctx.SaveChanges();
                }
            }
            return dossier?.ID ?? 0;
        }

        /// <summary>
        /// Gets the add to homepage dossiers.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns add to homepage dossiers.
        /// </returns>
        public DataSet GetAddToHomepageDossiers(int userId, int companyId)
        {
            var dossierListData = new DataSet
            {
                Locale = CultureInfo.InvariantCulture
            };
            var dossierData = GetDossiersForHomePage(userId, companyId);
            var subDossierData = GetSubDossiersForHomePage(userId, companyId);
            if (dossierData != null && dossierData.Tables[0].Rows.Count > 0)
            {
                dossierData.Tables[0].TableName = "Dossiers";
                dossierListData.Tables.Add(dossierData.Tables[0].Copy());
                if (subDossierData != null && subDossierData.Tables[0].Rows.Count > 0)
                {
                    subDossierData.Tables[0].TableName = "SubDossiers";
                    dossierListData.Tables.Add(subDossierData.Tables[0].Copy());
                }
            }

            return dossierListData;
        }

        /// <summary>
        /// Gets the type of the dossier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns dossier type.
        /// </returns>
        public string GetDossierType(long dossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Dossiers.Where(dossier => dossier.ID == dossierId).Select(x => x.DossierType).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the email address of the user.
        /// </summary>
        /// <param name="userId">The userid identifier.</param>
        /// <returns>
        /// Returns user email address.
        /// </returns>
        public string GetUserEmailAddressByUserId(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Where(user => user.UserID == userId).Select(x => x.Email).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the type of the dossier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The dossier identifier.</param>
        /// <param name="type">The dossier identifier.</param>
        /// <returns>
        /// Returns dossier type.
        /// </returns>
        public int GetNewOwnerUserId(long dossierId, int userId, string type)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.SharedDossiers.Join(ctx.AppUsers, shareDossier => shareDossier.UserID, user => user.UserID, (shareDossier, user) => new { shareDossier, user }).Where(x => x.user.MarkDeleted != "Y" && x.shareDossier.DossierID == dossierId && x.shareDossier.AccessRights == type && x.shareDossier.UserID != userId).Select(x => x.user.UserID).FirstOrDefault();
            }
        }

        /// <summary>
        ///  Change Dossier OwnerInformation the specified dossier identifier.
        /// </summary>
        /// <param name="newOwnerUserId">The dossier identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        public void ChangeOwnerInformation(int newOwnerUserId, long dossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var dossierDetail = ctx.Dossiers.FirstOrDefault(x => x.ID == dossierId);
                if (dossierDetail != null)
                {
                    dossierDetail.UserID = newOwnerUserId;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Check the dossier is shared or not.
        /// </summary>
        /// <param name="dossierId">The dossier id.</param>
        public bool CheckDossierIsShared(long dossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.SharedDossiers.Count(x => x.DossierID == dossierId) > 0;
            }
        }

        /// <summary>
        /// Gets the dossier preview information.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns dataset containing the information of dossier</returns>
        public DataSet GetDossierPreviewInformation(long dossierId, int userId, int companyId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT Name,Remarks,LastChangedDate,LastNewsletterSentOn,UserID, ISNULL(IsPublic,0) AS IsPublic,(SELECT (CASE ISNULL((SELECT Dossier.ParentNewsletterId FROM Dossier where ID = @DossierID),'') WHEN '' THEN (Type) ELSE (select Type from dossier as d1 where d1.id = dossier.ParentNewsletterId) END)) as TypeID,CompanyAccessRights,DossierType, ");
            sqlQuery.Append("(SELECT COUNT(*) FROM DossierDoc WHERE DossierDoc.DossierID = Dossier.ID AND DossierDoc.DossierHeaderID IS NULL) AS TotalDoc,");
            sqlQuery.Append("(SELECT FullName FROM AppUser WHERE AppUser.UserID=Dossier.UserID) AS Owner,");
            sqlQuery.Append("(SELECT (CASE ISNULL((SELECT Dossier.ParentNewsletterId FROM Dossier where ID = @DossierID),'') WHEN '' THEN (SELECT COUNT(*) FROM SharedDossiers WHERE SharedDossiers.DossierID = Dossier.ID AND SharedDossiers.UserID IN (SELECT UserID FROM AppUser WHERE MarkDeleted <> 'Y'))  ELSE (SELECT COUNT(*)  FROM SharedDossiers WHERE SharedDossiers.DossierID = Dossier.ParentNewsletterId AND SharedDossiers.UserID IN (SELECT UserID FROM AppUser WHERE MarkDeleted <> 'Y')) END )) AS TotalUserShared, ");
            sqlQuery.Append("(SELECT (CASE ISNULL((SELECT Dossier.ParentNewsletterId FROM Dossier where ID = @DossierID),'') WHEN '' THEN (SELECT COUNT(*) FROM ShareDossierDept WHERE ShareDossierDept.DossierID = Dossier.ID AND ShareDossierDept.DepartmentName IN (SELECT DISTINCT Department FROM AppUser WHERE MarkDeleted <> 'Y'))  ELSE (SELECT COUNT(*) FROM ShareDossierDept WHERE ShareDossierDept.DossierID = Dossier.ParentNewsletterId AND ShareDossierDept.DepartmentName IN (SELECT DISTINCT Department FROM AppUser WHERE MarkDeleted <> 'Y')) END )) AS TotalDeptShared, ");
            sqlQuery.Append("(SELECT (CASE ISNULL((SELECT Dossier.ParentNewsletterId FROM Dossier where ID = @DossierID),'') WHEN '' THEN (SELECT TOP 1 AccessRights FROM SharedDossiers WHERE SharedDossiers.DossierID = Dossier.ID AND UserID=@LoginUserID )  ELSE (SELECT TOP 1 AccessRights FROM SharedDossiers WHERE SharedDossiers.DossierID = Dossier.ParentNewsletterId AND UserID=@LoginUserID ) END )) AS ToMeSharedAsUser, ");
            sqlQuery.Append("(SELECT (CASE ISNULL((SELECT Dossier.ParentNewsletterId FROM Dossier where ID = @DossierID),'') WHEN '' THEN (SELECT TOP 1 AccessRights FROM ShareDossierDept WHERE ShareDossierDept.DossierID = Dossier.ID AND DepartmentName IN (SELECT Department FROM AppUser WHERE UserID=@LoginUserID AND MarkDeleted <> 'Y'))  ELSE (SELECT TOP 1 AccessRights FROM ShareDossierDept WHERE ShareDossierDept.DossierID = Dossier.ParentNewsletterId AND DepartmentName IN (SELECT Department FROM AppUser WHERE UserID=@LoginUserID AND MarkDeleted <> 'Y')) END )) AS ToMeSharedAsDept, ");
            sqlQuery.Append("(SELECT CASE WHEN (SELECT UserID FROM Dossier where ID =@DossierID  ) <> @LoginUserID THEN (SELECT Name From Company Where CompID IN ( Select Top 1 CompID From AppUser Where UserID IN( Select UserId From Dossier where ID =@DossierID))) ELSE '' end) As ExternCompName,");
            sqlQuery.Append("(SELECT '1' FROM Dossier WHERE Dossier.ID=@DossierID AND  Dossier.EnableSharingWithExternalCompany=1 AND  userid NOT IN (SELECT userid FROM   appuser WHERE compid IN (SELECT compid FROM   appuser WHERE  UserID=@LoginUserID))) AS IsExternal,EnableSharingWithExternalCompany, ParentNewsletterId, (SELECT FullName FROM AppUser WHERE UserID =(SELECT ArchiveCreatedBy FROM Dossier WHERE Id=@DossierID)) As ArchiveOwner  ");
            sqlQuery.Append(" FROM Dossier");
            sqlQuery.Append(" WHERE Dossier.ID=@DossierID ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@LoginUserID", userId);
                objDb.AddParameter("@DossierID", dossierId);
                objDb.AddParameter("@CompanyID", companyId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the dossier access rights.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>Returns the dossier access right</returns>
        public string GetDossierAccessRights(int userId, long dossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return (from dossier in ctx.Dossiers
                        join sharedDossier in ctx.SharedDossiers on dossier.ID equals sharedDossier.DossierID
                        join user in ctx.AppUsers on dossier.UserID equals user.UserID
                        where sharedDossier.UserID == userId && sharedDossier.DossierID == dossierId && !dossier.MarkDeleted && user.MarkDeleted != "Y"
                        select sharedDossier.AccessRights).FirstOrDefault();
            }
        }

        /// <summary>
        /// Checks the shared dossier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns the number of shared dossier (approved) with respect to given dossier identifier and user identifier
        /// </returns>
        public int CheckSharedDossier(int userId, long dossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var dossierAddedFrom = new List<string> { DossierSharingAddedFromType.Department, DossierSharingAddedFromType.Individual, DossierSharingAddedFromType.Company };
                return ctx.Dossiers.Join(ctx.SharedDossiers, dossier => dossier.ID, sharedDossier => sharedDossier.DossierID, (dossier, sharedDossier) => new { dossier, sharedDossier }).Join(ctx.AppUsers, d => d.dossier.UserID, user => user.UserID, (doss, user) => new { doss, user })
                    .Count(x => x.doss.sharedDossier.DossierID == dossierId && !x.doss.dossier.MarkDeleted && x.user.MarkDeleted != "Y"
                                && ((dossierAddedFrom.Contains(x.doss.sharedDossier.AddedFrom) && x.doss.sharedDossier.UserID == userId) || (x.doss.sharedDossier.AddedFrom == "E" && x.doss.sharedDossier.IsInvitationAccepted == true && x.doss.sharedDossier.ApprovalStatus == ExternalDossierSharingApprovalStatus.Accepted)));
            }
        }

        /// <summary>
        /// Gets the parent news letter identifier by dossier identifier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns the parent news letter id by given dossier id
        /// </returns>
        public long? GetParentNewsletterIdByDossierId(long dossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Dossiers.Where(dossier => dossier.ID == dossierId).Select(x => x.ParentNewsletterId).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the sub dossier items.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>Return dataset containing sub dossier with respect to dossier id</returns>
        public DataSet GetSubDossiers(long dossierId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT D.ID,D.SortingPrio,H.ID as HeaderId,H.Level,H.Name FROM DossierDoc D Inner join DossierHeader H ON D.DossierHeaderID=H.ID AND D.DossierID=@DossierId ORDER BY D.SortingPrio");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@DossierId", dossierId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the existing dossiers.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="excludedDossierId">The excluded dossier identifier.</param>
        /// <param name="isCollection">if collection then true else false</param>
        /// <param name="isOnlyNoteMove">if set to <c>true</c> [is only note move].</param>
        /// <returns>Returns dataset of existing dossiers and sub dossier with respect to given user identifier</returns>
        public DataSet GetExistingDossiers(int userId, long? excludedDossierId, bool isCollection, bool isOnlyNoteMove)
        {
            const string sharingCondition = "(SharedDossiers.AddedFrom IN ( '" + DossierSharingAddedFromType.Department + "' , '" + DossierSharingAddedFromType.Individual + "' , '" + DossierSharingAddedFromType.Company + "' ) OR (SharedDossiers.AddedFrom='" + DossierSharingAddedFromType.External + "' AND SharedDossiers.IsInvitationAccepted=1  AND SharedDossiers.ApprovalStatus='" + ExternalDossierSharingApprovalStatus.Accepted + "' ))";
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT Dossier.ID,Dossier.Name,Dossier.Name AS DisplayName,Dossier.LastChangedDate,Dossier.Remarks FROM Dossier WHERE Dossier.MarkDeleted=0 AND UserID=@UserID AND Dossier.ParentNewsletterId IS NULL ");
            sqlQuery.Append(GetDossierTypeCondition(excludedDossierId, isOnlyNoteMove, isCollection));
            sqlQuery.Append(" UNION ");
            sqlQuery.Append("SELECT Dossier.ID, Dossier.Name,'(D) ' + Dossier.Name AS DisplayName,Dossier.LastChangedDate,Dossier.Remarks ");
            sqlQuery.Append("FROM Dossier INNER JOIN SharedDossiers ON Dossier.ID = SharedDossiers.DossierID ");
            sqlQuery.Append(" WHERE SharedDossiers.UserID=@UserID AND SharedDossiers.AccessRights = 'W' AND " + sharingCondition + " AND Dossier.MarkDeleted=0 AND Dossier.ParentNewsletterId IS NULL ");
            sqlQuery.Append(GetDossierTypeCondition(excludedDossierId, isOnlyNoteMove, isCollection));
            sqlQuery.Append(" ORDER BY LastChangedDate DESC,Name ASC;");
            sqlQuery.Append("SELECT Dossier.ID AS DossierId,Dossier.Name AS DossierName,DH.ID AS DossierHeaderID,DH.Name AS DossierHeaderName,DD.SortingPrio,DD.ID AS DossierDocID,DH.Level ");
            sqlQuery.Append("FROM DossierDoc DD INNER JOIN DossierHeader DH ON DH.ID = DD.DossierHeaderID INNER JOIN Dossier Dossier ON Dossier.ID = DD.DossierID ");
            sqlQuery.Append("WHERE DD.DossierHeaderID=DH.ID AND DD.DossierID IN (SELECT Dossier.ID FROM Dossier WHERE UserID=@UserId and Dossier.MarkDeleted=0 AND Dossier.ParentNewsletterId IS NULL ");
            sqlQuery.Append(GetDossierTypeCondition(excludedDossierId, isOnlyNoteMove, isCollection));
            sqlQuery.Append(" UNION ALL SELECT Dossier.ID FROM Dossier INNER JOIN SharedDossiers ON Dossier.ID = SharedDossiers.DossierID WHERE SharedDossiers.UserID=@UserId AND SharedDossiers.AccessRights = 'W' AND " + sharingCondition + " AND Dossier.UserID IN (SELECT UserID FROM AppUser WHERE  MarkDeleted <> 'Y') ");
            sqlQuery.Append("  AND Dossier.MarkDeleted=0)  ");
            sqlQuery.Append(" AND DD.DossierHeaderID IS NOT NULL AND Dossier.ParentNewsletterId IS NULL ");
            sqlQuery.Append(GetDossierTypeCondition(excludedDossierId, isOnlyNoteMove, isCollection));
            sqlQuery.Append("  ORDER BY Dossier.Name,DD.sortingprio");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@UserId", userId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the user dossiers.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="selectedDossierIds">The selected dossier ids.</param>
        /// <returns>
        /// Returns user's dossiers in data set.
        /// </returns>
        public DataSet GetUserDossiers(int userId, ICollection<long> selectedDossierIds)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT Dossier.id AS DossierID,Dossier.DossierType,name,lastchangeddate,dossier.Remarks,(SELECT COUNT(*) FROM dossierdoc WHERE dossierdoc.dossierid = dossier.id AND DossierDoc.DossierHeaderID IS NULL) AS TotalDoc,");
            sqlQuery.Append("(SELECT COUNT(*) FROM shareddossiers WHERE shareddossiers.dossierid = dossier.id AND shareddossiers.userid IN (SELECT UserID FROM AppUser WHERE MarkDeleted <> 'Y')) as TotalSharedDoc,dossier.userid,'Full' as DossierRights,");
            sqlQuery.Append("(SELECT FullName FROM AppUser WHERE AppUser.UserID=Dossier.UserID) as Owner,Dossier.Type as TypeID,Isnull(Dossier.IsPublic,0) as IsPublic,NULL as AddedFrom ");
            sqlQuery.Append("FROM dossier WHERE userid=@UserID AND dossier.markdeleted=0 ");
            FilterSelectedDossier(sqlQuery, selectedDossierIds);
            sqlQuery.Append("UNION ");
            sqlQuery.Append("SELECT dossier.id AS DossierID,Dossier.DossierType, name,lastchangeddate,dossier.Remarks ,(SELECT COUNT(*) FROM dossierdoc WHERE dossierdoc.dossierid = dossier.id AND DossierDoc.DossierHeaderID IS NULL) AS TotalDoc, '-1' as TotalSharedDoc,dossier.userid,AccessRights as DossierRights,");
            sqlQuery.Append("(SELECT FullName FROM AppUser WHERE AppUser.UserID=Dossier.UserID) as Owner,Dossier.Type as TypeID,Isnull(Dossier.IsPublic,0) as IsPublic,SharedDossiers.AddedFrom ");
            sqlQuery.Append("FROM Dossier inner Join SharedDossiers on Dossier.ID = SharedDossiers.Dossierid WHERE SharedDossiers.UserID = @UserID AND dossier.userid IN (SELECT userid FROM appuser WHERE markdeleted<>'Y') AND dossier.markdeleted=0 ");
            sqlQuery.Append("AND (SharedDossiers.AddedFrom IN ('" + DossierSharingAddedFromType.Individual + "','" + DossierSharingAddedFromType.Department + "','" + DossierSharingAddedFromType.Company + "') OR (Dossier.EnableSharingWithExternalCompany=1 AND SharedDossiers.AddedFrom='" + DossierSharingAddedFromType.External + "' AND SharedDossiers.IsInvitationAccepted=1  AND SharedDossiers.ApprovalStatus='" + ExternalDossierSharingApprovalStatus.Accepted + "')) ");
            FilterSelectedDossier(sqlQuery, selectedDossierIds);
            sqlQuery.Append("ORDER BY Name ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@UserId", userId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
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
                var dossierDetail = ctx.Dossiers.FirstOrDefault(x => x.ID == dossierId);
                if (dossierDetail != null)
                {
                    dossierDetail.MarkDeleted = true;
                    dossierDetail.DeletedOn = DateTime.Now;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Deletes the specified dossier identifier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        public void DeletePermanent(long dossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var dossierdoc = ctx.DossierDocs.FirstOrDefault(x => x.DossierID == dossierId);
                if (dossierdoc != null)
                {
                    ctx.DossierDocs.Remove(dossierdoc);
                    ctx.SaveChanges();
                }

                var dossierNote = ctx.DossierNotes.FirstOrDefault(x => x.DossierDocID == dossierId);
                if (dossierNote != null)
                {
                    ctx.DossierNotes.Remove(dossierNote);
                    ctx.SaveChanges();
                }

                var dossierDetail = ctx.Dossiers.FirstOrDefault(x => x.ID == dossierId);
                if (dossierDetail != null)
                {
                    ctx.Dossiers.Remove(dossierDetail);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Deletes the archive dossiers.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        public void DeleteArchiveDossiers(long dossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var dossierDetails = ctx.Dossiers.Where(x => x.ParentNewsletterId == dossierId);
                foreach (var dossierDetail in dossierDetails)
                {
                    dossierDetail.MarkDeleted = true;
                    dossierDetail.DeletedOn = DateTime.Now;
                }

                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Gets the dossier details.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns dossier details with respect to given dossier id and user id</returns>
        public DataSet GetDossierDetails(long dossierId, int userId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT Name, Remarks, '" + SharingAccessType.Full + "' AS Access, IsPublic, LastChangedDate, DateCreated, '' as TypeName, ");
            sqlQuery.Append("(CASE (SELECT COUNT(*) FROM SharedDossiers SD WHERE SD.DossierId=D.Id AND SD.UserId IN (SELECT userid FROM appuser WHERE markdeleted<>'Y')) WHEN 0 THEN '" + SharingInfoTypes.NotShared + "' ELSE '" + SharingInfoTypes.SharedByMe + "' END) as SharingInfo, ");
            sqlQuery.Append("D.TYPE AS ItemID, '" + AccessFromTypes.Owner + "' AS AccessFrom , ParentNewsletterId, DossierType FROM Dossier D WHERE ID=@DossierId AND UserID=@UserId AND MarkDeleted=0 ");
            sqlQuery.Append(" UNION ");
            sqlQuery.Append("SELECT Name, D.Remarks, AccessRights AS Access, IsPublic, LastChangedDate, DateCreated, (case(select compid from appuser where userid=D.userid) when (select compid from appuser where userid=SD.userid) then '' else '" + TypeName.ExternallyShared + "' end) as TypeName, ");
            sqlQuery.Append("(CASE (SELECT COUNT(*) FROM shareddossiers SD WHERE SD.dossierid=D.id AND SD.userid IN (SELECT userid FROM appuser WHERE markdeleted<>'Y')) WHEN 0 THEN '" + SharingInfoTypes.NotShared + "' ELSE '" + SharingInfoTypes.SharedWithMe + "' END) as SharingInfo, ");
            sqlQuery.Append("D.TYPE AS ItemID, '" + AccessFromTypes.Sharing + "' AS AccessFrom , ParentNewsletterId, DossierType FROM Dossier D INNER JOIN SharedDossiers SD ON D.ID=SD.DossierID AND SD.DossierID=@DossierId AND SD.UserID=@UserId AND D.MarkDeleted=0 ");
            sqlQuery.Append("AND ( SD.AddedFrom IN ( '" + DossierSharingAddedFromType.Department + "' , '" + DossierSharingAddedFromType.Individual + "' , '" + DossierSharingAddedFromType.Company + "' ) OR (SD.AddedFrom IN ( '" + DossierSharingAddedFromType.External + "' )  AND SD.IsInvitationAccepted=1 AND SD.ApprovalStatus='" + ExternalDossierSharingApprovalStatus.Accepted + "' )) ");
            sqlQuery.Append(" UNION ");
            sqlQuery.Append("SELECT Name, Remarks, '" + SharingAccessType.Read + "' as Access, IsPublic, LastChangedDate, DateCreated, '" + TypeName.Public + "' as TypeName,'" + SharingInfoTypes.Public + "' AS SharingInfo,'-1' as ItemID, ");
            sqlQuery.Append(" '" + AccessFromTypes.Public + "' AS AccessFrom , ParentNewsletterId, DossierType from Dossier WHERE ID=@DossierId AND IsPublic=1 AND UserID<>@UserId and MarkDeleted=0 ");
            sqlQuery.Append(" AND UserID IN (Select UserId from AppUser where CompID IN (Select CompID From AppUser Where UserId=@UserId)) ");
            sqlQuery.Append(" UNION ");
            sqlQuery.Append("SELECT Name, D.Remarks, AccessRights AS Access, IsPublic, LastChangedDate, DateCreated, (case(select compid from appuser where userid=D.userid) when (select compid from appuser where userid=SD.userid) then '' else '" + TypeName.ExternallyShared + "' end) as TypeName, ");
            sqlQuery.Append("(CASE (SELECT COUNT(*) FROM shareddossiers SD WHERE SD.dossierid=D.id AND SD.userid IN (SELECT userid FROM appuser WHERE markdeleted<>'Y')) WHEN 0 THEN '" + SharingInfoTypes.NotShared + "' ELSE '" + SharingInfoTypes.SharedWithMe + "' END) as SharingInfo, ");
            sqlQuery.Append("D.TYPE AS ItemID, '" + AccessFromTypes.Sharing + "' AS AccessFrom , ParentNewsletterId, DossierType FROM Dossier D INNER JOIN SharedDossiers SD ON D.ParentNewsletterId=SD.DossierID WHERE SD.DossierID IN (SELECT D1.ParentNewsletterId FROM Dossier D1 WHERE D1.ID = @DossierId) ");
            sqlQuery.Append("AND SD.UserID=@UserId AND D.MarkDeleted=0 AND ( SD.AddedFrom IN ( '" + DossierSharingAddedFromType.Department + "' , '" + DossierSharingAddedFromType.Individual + "' , '" + DossierSharingAddedFromType.Company + "' ) OR (SD.AddedFrom IN ( '" + DossierSharingAddedFromType.External + "' ) ");
            sqlQuery.Append("AND SD.IsInvitationAccepted=1  AND SD.ApprovalStatus='" + ExternalDossierSharingApprovalStatus.Accepted + "' )) AND SD.UserID=@UserId AND D.MarkDeleted=0 AND ( SD.AddedFrom IN ( '" + DossierSharingAddedFromType.Department + "' , '" + DossierSharingAddedFromType.Individual + "' , '" + DossierSharingAddedFromType.Company + "' ) ");
            sqlQuery.Append("OR (SD.AddedFrom IN ( '" + DossierSharingAddedFromType.External + "' )  AND SD.IsInvitationAccepted=1  AND SD.ApprovalStatus='" + ExternalDossierSharingApprovalStatus.Accepted + "' )) AND SD.UserID=@UserId AND D.MarkDeleted=0 AND ( SD.AddedFrom IN ( '" + DossierSharingAddedFromType.Department + "' , '" + DossierSharingAddedFromType.Individual + "' , '" + DossierSharingAddedFromType.Company + "' ) ");
            sqlQuery.Append("OR (SD.AddedFrom IN ( '" + DossierSharingAddedFromType.External + "' )  AND SD.IsInvitationAccepted=1  AND SD.ApprovalStatus='" + ExternalDossierSharingApprovalStatus.Accepted + "' )) ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@UserId", userId);
                objDb.AddParameter("@DossierId", dossierId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the sub dossier detail.
        /// </summary>
        /// <param name="subDossierDocumentId">The sub dossier document identifier.</param>
        /// <returns>Return dossier header detail.</returns>
        public DataSet GetSubDossierDetail(long subDossierDocumentId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT dh.Id,dh.Name FROM DossierDoc AS dd inner join DossierHeader dh ON dd.DossierHeaderID=dh.ID WHERE dd.ID=@SubDossierDocId");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@SubDossierDocId", subDossierDocumentId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the dossiers for home page.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns dossiers for homepage.
        /// </returns>
        private DataSet GetDossiersForHomePage(int userId, int companyId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT DO.ID AS DossierId, DO.Name AS DossierName,0 AS IsPublic FROM  Dossier DO INNER JOIN SiteInformation SI ON DO.SiteID=SI.ID ");
            sqlQuery.Append("WHERE DO.UserID=@UserId AND DO.ID NOT IN (SELECT DossierId FROM HomePageDossier ");
            sqlQuery.Append("WHERE HomePageDossier.SubDossierDocId IS NULL AND HomePageDossier.UserID=@UserId AND isnull(IsDeleted,'0') <> 1 AND IsPinned=1) AND DO.MarkDeleted=0 AND DO.ParentNewsletterId IS NULL ");
            sqlQuery.Append("UNION ALL SELECT DO.ID AS DossierId, DO.Name AS DossierName,1 AS IsPublic FROM  Dossier DO INNER JOIN SiteInformation ON DO.SiteID=SiteInformation.ID WHERE Userid <> @UserId AND DO.markdeleted=0 AND IsPublic=1 ");
            sqlQuery.Append("AND DO.ID NOT IN (SELECT DossierID FROM SharedDossiers WHERE UserID= @UserId) AND DO.UserID in (SELECT UserID FROM AppUser WHERE CompID= @CompanyId AND MarkDeleted <> 'Y') ");
            sqlQuery.Append("AND Userid NOT IN(select Userid from appuser where  cast(convert(varchar,getdate(),101) as datetime) > cast(convert(varchar,appuser.EndDate,101) as datetime) OR cast(convert(varchar,appuser.StartDate,101) as datetime) > cast(convert(varchar,getdate(),101) as datetime)) ");
            sqlQuery.Append("AND DO.ID NOT IN (SELECT  Dossier.ID FROM Dossier INNER JOIN HomePageDossier on HomePageDossier.dossierid=Dossier.ID WHERE Dossier.IsPublic = 1 AND Dossier.MarkDeleted = 0 ");
            sqlQuery.Append("AND DO.UserID IN (SELECT UserID FROM AppUser WHERE CompId = @CompanyId) AND Dossier.ParentNewsletterId IS NULL AND HomePageDossier.IsPinned = 1 AND HomePageDossier.SubDossierDocId IS NULL AND HomePageDossier.UserId = @UserId )");
            sqlQuery.Append("UNION ALL SELECT DO.ID AS DossierId, DO.Name AS DossierName,0 AS IsPublic FROM Dossier DO INNER JOIN SharedDossiers SD ON DO.ID = SD.DossierID INNER JOIN SiteInformation SI ON DO.SiteID=SI.ID WHERE SD.UserID=@UserId ");
            sqlQuery.Append("AND DO.ParentNewsletterId IS NULL AND DO.UserID IN (SELECT UserID FROM AppUser WHERE  MarkDeleted <> 'Y')  ");
            sqlQuery.Append("AND DO.ID NOT IN (SELECT DossierId FROM HomePageDossier WHERE HomePageDossier.SubDossierDocId IS NULL AND HomePageDossier.UserId=@UserId AND isnull(IsDeleted,'0') <> 1 AND IsPinned=1) AND DO.MarkDeleted=0 ");
            sqlQuery.Append("AND ( SD.AddedFrom IN ('");
            sqlQuery.Append(DossierSharingAddedFromType.Department);
            sqlQuery.Append("' , '");
            sqlQuery.Append(DossierSharingAddedFromType.Individual);
            sqlQuery.Append("' ,'");
            sqlQuery.Append(DossierSharingAddedFromType.Company);
            sqlQuery.Append("') OR (SD.AddedFrom = '");
            sqlQuery.Append(DossierSharingAddedFromType.External);
            sqlQuery.Append("' AND SD.IsInvitationAccepted=1 AND SD.ApprovalStatus='");
            sqlQuery.Append(ExternalDossierSharingApprovalStatus.Accepted);
            sqlQuery.Append("')) ORDER BY DO.Name ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@UserId", userId);
                objDb.AddParameter("@CompanyId", companyId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the sub dossiers for home page.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns sub dossiers for homepage.
        /// </returns>
        private DataSet GetSubDossiersForHomePage(int userId, int companyId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT DO.ID AS DossierId, DO.Name AS DossierName, DH.ID AS DossierHeaderId, DH.Name AS DossierHeaderName, DD.SortingPrio, DD.ID AS DossierDocId, DH.Level, ");
            sqlQuery.Append("CASE ISNULL ((SELECT SubDossierDocId FROM HomepageDossier WHERE DossierID=DO.ID and SubDossierDocId=DD.ID AND ISNULL(IsDeleted,0) <> 1 and UserID=@UserId AND IsPinned=1),-1) ");
            sqlQuery.Append("WHEN -1 THEN NULL ELSE (SELECT ID FROM HomepageDossier WHERE DossierID=DO.ID AND SubDossierDocId = DD.ID AND ISNULL(IsDeleted,0) <> 1 AND UserID=@UserId AND IsPinned=1) END AS HomePageDossierId ");
            sqlQuery.Append("FROM DossierDoc DD INNER JOIN DossierHeader DH ON DH.ID = DD.DossierHeaderID INNER JOIN Dossier DO ON DO.ID = DD.DossierID ");
            sqlQuery.Append("WHERE DD.DossierHeaderID=DH.ID AND DO.ParentNewsletterId IS NULL AND DD.DossierID IN (SELECT Dossier.ID FROM Dossier INNER JOIN SiteInformation ON Dossier.SiteID=SiteInformation.ID WHERE ");
            sqlQuery.Append("UserID=@UserId and Dossier.MarkDeleted=0 AND Dossier.ID NOT IN (SELECT DossierId FROM HomePageDossier where HomePageDossier.SubDossierDocId IS NULL AND isnull(IsDeleted,0) <> 1 AND HomePageDossier.UserID=@UserId AND IsPinned=1) ");
            sqlQuery.Append("UNION ALL SELECT DO.ID FROM Dossier DO INNER JOIN SiteInformation ON DO.SiteID = SiteInformation.ID WHERE DO.ID NOT IN");
            sqlQuery.Append("(SELECT Dossier.ID FROM Dossier INNER JOIN HomePageDossier on HomePageDossier.dossierid=Dossier.ID WHERE Dossier.IsPublic = 1 AND Dossier.MarkDeleted = 0 AND HomePageDossier.SubDossierDocId IS NULL AND Dossier.UserID IN (SELECT UserID FROM AppUser WHERE CompId = @CompanyId And MarkDeleted <> 'Y' ) ");
            sqlQuery.Append(" AND Dossier.ParentNewsletterId IS NULL AND HomePageDossier.IsPinned = 1 and HomePageDossier.UserId = @UserId )");
            sqlQuery.Append("AND DO.UserID IN (SELECT UserID FROM AppUser WHERE CompId = @CompanyId And MarkDeleted <> 'Y') AND DO.IsPublic = 1 ");
            sqlQuery.Append("UNION ALL SELECT Dossier.ID FROM Dossier INNER JOIN SharedDossiers ON Dossier.ID = SharedDossiers.DossierID  INNER JOIN SiteInformation ON Dossier.SiteID=SiteInformation.ID WHERE  SharedDossiers.UserID=@UserId ");
            sqlQuery.Append("AND ( SharedDossiers.AddedFrom IN ( '");
            sqlQuery.Append(DossierSharingAddedFromType.Department);
            sqlQuery.Append("' , '");
            sqlQuery.Append(DossierSharingAddedFromType.Individual);
            sqlQuery.Append("' , '");
            sqlQuery.Append(DossierSharingAddedFromType.Company);
            sqlQuery.Append("' ) OR ( SharedDossiers.AddedFrom =  '");
            sqlQuery.Append(DossierSharingAddedFromType.External);
            sqlQuery.Append("' AND SharedDossiers.IsInvitationAccepted=1 AND SharedDossiers.ApprovalStatus='");
            sqlQuery.Append(ExternalDossierSharingApprovalStatus.Accepted);
            sqlQuery.Append("')) ");
            sqlQuery.Append("AND Dossier.UserID IN (SELECT UserID FROM AppUser WHERE MarkDeleted <> 'Y') ");
            sqlQuery.Append("AND Dossier.ID NOT IN (SELECT DossierId FROM HomePageDossier WHERE HomePageDossier.SubDossierDocId IS NULL AND isnull(IsDeleted,0) <> 1 AND HomePageDossier.UserID=@UserId AND IsPinned=1) AND Dossier.MarkDeleted=0) ");
            sqlQuery.Append("AND DD.DossierHeaderID IS NOT NULL ORDER BY DO.Name,DD.sortingprio ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@UserId", userId);
                objDb.AddParameter("@CompanyId", companyId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the dossier type condition.
        /// </summary>
        /// <param name="excludedDossierId">The excluded dossier identifier.</param>
        /// <param name="isOnlyNoteMove">if set to <c>true</c> [is only note move].</param>
        /// <param name="isCollection">if collection then true else false</param>
        /// <returns>Returns the sqlQuery string after appending conditions</returns>
        private static string GetDossierTypeCondition(long? excludedDossierId, bool isOnlyNoteMove, bool isCollection)
        {
            var filterQuery = string.Empty;
            if (excludedDossierId.HasValue && excludedDossierId.Value > 0)
            {
                filterQuery += "AND Dossier.ID <> " + excludedDossierId;
            }

            if (!isOnlyNoteMove)
            {
                filterQuery += isCollection ? " AND Dossier.DossierType = '" + DossierType.Collection + "'" : " AND ISNULL(Dossier.DossierType,'') <> '" + DossierType.Collection + "'";
            }

            return filterQuery;
        }

        /// <summary>
        /// Gets the dossier option information.
        /// </summary>
        /// <param name="dossierIds">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns> Data set </returns>
        public DataSet GetDossierOptionInformation(ICollection<long> dossierIds, int userId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT Dos.ID, Dos.Name, Dos.UserID, Dos.DossierType, Dos.ParentNewsletterId,ISNULL(Dos.IsPublic,0) AS IsPublic,");
            sqlQuery.Append("(SELECT (CASE ISNULL((SELECT Dossier.ParentNewsletterId FROM Dossier WHERE ID = Dos.ID),'') WHEN '' THEN (SELECT TOP 1 AccessRights FROM SharedDossiers WHERE SharedDossiers.DossierID = Dos.ID AND UserID=@LoginUserID ) ELSE (SELECT TOP 1 AccessRights FROM SharedDossiers WHERE SharedDossiers.DossierID = Dos.ParentNewsletterId AND UserID= @LoginUserID ) END )) AS ToMeSharedAsUser,");
            sqlQuery.Append("(SELECT (CASE ISNULL((SELECT Dossier.ParentNewsletterId FROM Dossier WHERE ID = Dos.ID),'') WHEN '' THEN (SELECT TOP 1 AccessRights FROM ShareDossierDept WHERE ShareDossierDept.DossierID = Dos.ID AND DepartmentName IN (SELECT Department FROM AppUser WHERE UserID=@LoginUserID AND MarkDeleted <> 'Y'))  ELSE (SELECT TOP 1 AccessRights FROM ShareDossierDept WHERE ShareDossierDept.DossierID = Dos.ParentNewsletterId AND DepartmentName IN (SELECT Department FROM AppUser WHERE UserID=@LoginUserID AND MarkDeleted <> 'Y')) END )) AS ToMeSharedAsDept");
            sqlQuery.Append(",(SELECT COUNT(ID) FROM SharedDossiers WHERE SharedDossiers.DossierID = Dos.ID) AS TotalUserShared");
            sqlQuery.Append(",ISNULL(CASE Dos.DossierType WHEN '" + DossierType.Dossier + "' THEN (SELECT TOP 1 1 FROM NewsletterRecipient WHERE DossierId=Dos.ID UNION SELECT TOP 1 1 FROM NewsletterExternalRecipient WHERE DossierId=Dos.ID) END,0) AS IsNewsletterSubscribed");
            sqlQuery.Append(" FROM Dossier AS Dos ");
            sqlQuery.Append(" WHERE Dos.ID in ({0}) ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@LoginUserID", userId);
                var dossierIdParams = objDb.AddParameters("a", dossierIds.Distinct().ToList());
                return objDb.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, sqlQuery.ToString(), dossierIdParams));
            }
        }

        /// <summary>
        /// Gets the dossier headers.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>Returns dossier header with respect to dossier id.</returns>
        public DataSet GetDossierHeaders(long dossierId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT dh.* ,dd.SortingPrio,dd.ID AS DID,dh.ID AS dossierHeaderId, ");
            sqlQuery.Append("(SELECT COUNT (ID) from Alert where MarkDeleted = 0 AND ID IN");
            sqlQuery.Append("(SELECT DISTINCT AlertID from DossierHeaderAlertMapping WHERE DossierHeaderID = dd.DossierHeaderID AND DossierId = @DossierID)) as LinkedAlertCount,0 AS NewResults");
            sqlQuery.Append(" FROM DossierHeader dh INNER JOIN DossierDoc dd ON dd.DossierHeaderID = dh.ID ");
            sqlQuery.Append(" WHERE dd.DossierID = @DossierID ");
            sqlQuery.Append(" AND dd.DossierHeaderID IS NOT NULL ORDER BY dd.SortingPrio ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@DossierID", dossierId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the count of dossiers by user identifier.
        /// </summary>
        /// <param name="userId"></param>
        /// <returns>
        /// Returns total number of dossiers by user id
        /// </returns>
        public int GetCountOfDossiersByUserId(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Dossiers.Count(d => d.UserID == userId);
            }
        }

        /// <summary>
        /// Gets the dossier document count.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>Returns total number of sub dossier and document in given dossier id</returns>
        public int GetSubDossierDocumentCount(long dossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.DossierDocs.Count(x => x.DossierID == dossierId && x.DocType != DossierDocumentType.Header);
            }
        }

        /// <summary>
        /// Updates the newsletter detail.
        /// </summary>
        /// <param name="dossier">The dossier.</param>
        public void UpdateNewsletterDetail(Entity.Dossier dossier)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var dossierItem = ctx.Dossiers.FirstOrDefault(x => x.ID == dossier.ID);
                if (dossierItem != null)
                {
                    dossierItem.SubscribeFrom = dossier.SubscribeFrom;
                    dossierItem.SubscriptionFrequency = dossier.SubscriptionFrequency;
                    dossierItem.UseBccToSendNewsletter = dossier.UseBccToSendNewsletter;
                    dossierItem.IsAllowDeletionAfterNewsletterSent = dossier.IsAllowDeletionAfterNewsletterSent;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the dossier for newsletter.
        /// </summary>
        /// <param name="dossierIds">The dossier ids.</param>
        /// <returns>
        /// Returns data set with required values
        /// </returns>
        public DataSet GetDossierForNewsletter(ICollection<long> dossierIds)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append(" SELECT D.Id,D.UserId,D.SubscribeFrom,D.SubscriptionFrequency,");
            sqlQuery.Append(" (SELECT TOP(1) Code FROM CompanySiteAccess INNER JOIN SiteInformation ON SiteID = SiteInformation.ID WHERE CompID=C.CompID) AS SubSiteCode,");
            sqlQuery.Append(" (CASE WHEN (SELECT TOP 1 1 FROM NewsletterRecipient INNER JOIN AppUser ON NewsletterRecipient.UserId = AppUser.UserId");
            sqlQuery.Append(" WHERE NewsletterRecipient.DossierID = D.Id and AppUser.MarkDeleted <> 'Y' UNION SELECT Top 1 1 AS TotalRecipient FROM NewsletterExternalRecipient WHERE NewsletterExternalRecipient.DossierID = D.Id) > 0 THEN 1 ELSE 0 END) AS IsHasRecipient,");
            sqlQuery.Append(" A.Email,D.Name FROM Dossier D ");
            sqlQuery.Append(" INNER JOIN AppUser A ON A.UserId=D.UserId AND (A.StartDate IS NULL OR A.StartDate <= dbo.ufn_getDateOnly(GETDATE()) AND ");
            sqlQuery.Append(" A.EndDate IS NULL OR A.EndDate >= dbo.ufn_getDateOnly(GETDATE())) AND A.[Status] NOT IN ('" + UserStatusCode.Blocked + "','" + UserStatusCode.Deactivated + "') AND A.MarkDeleted <> 'Y' ");
            sqlQuery.Append(" INNER JOIN Company C ON C.CompId = A.CompId AND Contract_Start <= dbo.ufn_getDateOnly(GETDATE()) AND (Contract_End IS NULL OR Contract_End >= dbo.ufn_getDateOnly(GETDATE())) AND C.MarkDeleted <> 'Y'");
            sqlQuery.Append(" WHERE D.MarkDeleted <> 1 AND D.SubscribeFrom IS NOT NULL AND D.SubscriptionFrequency IS NOT NULL AND D.DossierType='" + DossierType.Dossier + "' AND D.ParentNewsletterId IS NULL ");
            if (dossierIds != null && dossierIds.Count > 0)
            {
                sqlQuery.Append(" AND D.ID IN (" + dossierIds.ToSeparateString(",") + ") ");
            }

            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the last dossier identifier by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return dossier id
        /// </returns>
        public long GetLastDossierIdByUserId(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Dossiers.Where(x => x.UserID == userId && !x.MarkDeleted).OrderByDescending(x => x.ID).Select(x => x.ID).FirstOrDefault();
            }
        }

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteDossierByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQuery = "DELETE FROM Dossier WHERE UserID IN (select UserID from AppUser where CompID IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Deletes the delete archiveDossier By CompanyId.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteArchiveDossierByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQuery = "DELETE FROM  Dossier where ParentNewsletterID in(select ID from Dossier where Id in(select ID FROM Dossier WHERE UserID IN (select UserID from AppUser where CompID IN ({0}))))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Deletes the archive dossier by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteArchiveDossierByUserId(ICollection<int> userIds)
        {
            const string sqlQuery = "DELETE from dossier where ParentNewsletterID in(select Id from Dossier where UserID IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)userIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Deletes the dossier by archive created by.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteDossierByArchiveCreatedBy(ICollection<int> userIds)
        {
            const string sqlQuery = "DELETE FROM Dossier WHERE ArchiveCreatedBy IN ({0})";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)userIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteExternalDossierEmailByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQuery = "DELETE FROM ExternalDossierEmailDomainWhitelist WHERE CompanyId IN ({0})";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Deletes the dossier by userid.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteByUserId(ICollection<int> userIds)
        {
            const string sqlQuery = "DELETE FROM Dossier WHERE UserID IN ({0})";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)userIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Updates the dossier last change date.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        public void UpdateDossierLastChangeDate(long dossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var dossierData = ctx.Dossiers.FirstOrDefault(c => c.ID == dossierId);
                if (dossierData != null)
                {
                    dossierData.LastChangedDate = DateTime.Now;
                }

                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Gets the dossier information.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        public DossierDTO GetDossierInfo(long dossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Dossiers.Where(x => x.ID == dossierId).Select(item => new DossierDTO
                {
                    Name = item.Name,
                    Remarks = item.Remarks,
                    UserID = item.UserID,
                    DossierType = item.DossierType
                }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the structured dossier data.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns the structured dossier data.
        /// </returns>
        public DataSet GetStructuredDossierData(long dossierId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT ISNULL(SortingPriority, 0) AS SortingPriority,DossierId,HeaderName,Level,DossierItemId,DocumentType,DossierDocumentId FROM ( ");
            sqlQuery.Append("SELECT Dossierdoc.Sortingprio AS SortingPriority,DossierDoc.DossierId,dossierheader.name AS HeaderName,DossierHeader.Level AS Level,CONVERT(VARCHAR, dossierdoc.DossierHeaderID) AS DossierItemId,dossierdoc.doctype AS DocumentType,dossierdoc.id AS DossierDocumentId ");
            sqlQuery.Append("FROM DossierDoc,DossierHeader,Dossier WHERE DossierDoc.DossierId = Dossier.ID AND Dossier.ID = @DossierId AND DossierDoc.DossierHeaderID = DossierHeader.ID AND DossierDoc.DossierHeaderID IS NOT NULL ");
            sqlQuery.Append("UNION ");
            sqlQuery.Append("SELECT dossierdoc.SortingPrio AS SortingPriority,dossierdoc.DossierId,'' AS HeaderName,'0' AS Level,dossierdoc.documentid AS DossierItemId,dossierdoc.doctype AS DocumentType,dossierdoc.id AS DossierDocumentId ");
            sqlQuery.Append("FROM dossierDoc,dossier WHERE dossier.Id = dossierdoc.dossierID AND DossierDoc.DossierID = @DossierId AND DossierHeaderID IS NULL AND DossierDoc.DossierNoteID IS NULL ");
            sqlQuery.Append("UNION ");
            sqlQuery.Append("SELECT Dossierdoc.Sortingprio AS SortingPriority,DossierDoc.DossierId,'' AS HeaderName,'0' AS Level,CONVERT(VARCHAR, dossierdoc.DossierNoteID) AS DossierItemId,dossierdoc.doctype AS DocumentType,dossierdoc.id AS DossierDocumentId ");
            sqlQuery.Append("FROM DossierDoc,DossierNote,Dossier WHERE DossierDoc.DossierId = Dossier.ID AND Dossier.ID = @DossierId AND DossierDoc.DossierNoteID = DossierNote.ID) A ");
            sqlQuery.Append("ORDER BY SortingPriority,DossierDocumentId DESC;");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@DossierId", dossierId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Updates the use BCC to send newsletter.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="useBccToSendNewsletter">if set to true use BCC to send newsletter else false</param>
        public void UpdateUseBccToSendNewsletter(long dossierId, bool useBccToSendNewsletter)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var documentData = ctx.Dossiers.FirstOrDefault(c => c.ID == dossierId);
                if (documentData != null)
                {
                    documentData.UseBccToSendNewsletter = useBccToSendNewsletter;
                }

                ctx.SaveChanges();

            }
        }

        /// <summary>
        /// Gets the dossier count by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns dossier count for user</returns>
        public int GetDossierCountByUserId(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Dossiers.Count(d => d.UserID == userId && !d.MarkDeleted);
            }
        }

        /// <summary>
        /// Gets the dossiers for user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="pageIndex">Index of the page.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="typeClause">The type clause.</param>
        /// <param name="sharingTypeClause">The sharing type clause.</param>
        /// <param name="sortByClause">The sort by clause.</param>
        /// <param name="dossierNameClause">The dossier name clause.</param>
        /// <param name="tagNameClause">The tag name clause.</param>
        /// <param name="ownerNameClause">The owner name clause.</param>
        /// <param name="dossierTypeClause">The dossier type clause.</param>
        /// <param name="parentNewsletterId">The parent newsletter identifier.</param>
        /// <returns>
        /// Returns the dossiers for user.
        /// </returns>
        public DataSet GetDossiersForUser(int userId, int companyId, int pageIndex, int pageSize, string typeClause, string sharingTypeClause, string sortByClause, string dossierNameClause, string tagNameClause, string ownerNameClause, string dossierTypeClause, long? parentNewsletterId)
        {
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@UserId", userId);
                objDb.AddParameter("@CompanyId", companyId);
                objDb.AddParameter("@PageIndex", pageIndex);
                objDb.AddParameter("@PageSize", pageSize);
                objDb.AddParameter("@SortBy", sortByClause);
                objDb.AddParameter("@TypeWhereClause", typeClause);
                objDb.AddParameter("@ShareWhereClause", sharingTypeClause);
                objDb.AddParameter("@DossierNameClause", dossierNameClause);
                objDb.AddParameter("@TagNameClause", tagNameClause);
                objDb.AddParameter("@OwnerNameClause", ownerNameClause);
                objDb.AddParameter("@DossierTypeClause", dossierTypeClause);
                if (parentNewsletterId.HasValue)
                {
                    objDb.AddParameter("@ParentNewsletterId", parentNewsletterId.Value);
                }
                else
                {
                    objDb.AddParameter("@ParentNewsletterId", DBNull.Value);
                }

                return objDb.ExecuteDataSet(StoredProcedureName.GetDossiersForUser, CommandType.StoredProcedure);
            }
        }

        /// <summary>
        /// Gets the dossier names.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns list of dossier names for specific user
        /// </returns>
        public ICollection<string> GetDossierNames(string searchText, int userId, int companyId)
        {
            var sqlQuery = new StringBuilder();
            DataSet dossierInfo;
            sqlQuery.Append("SELECT Name AS DossierName ");
            sqlQuery.Append("FROM (SELECT Dossier.Name ");
            sqlQuery.Append("FROM Dossier INNER JOIN SiteInformation ON Dossier.SiteID = SiteInformation.ID ");
            sqlQuery.Append("WHERE Dossier.MarkDeleted = 0 AND Dossier.ParentNewsletterId IS NULL AND Dossier.UserID = @UserId ");
            sqlQuery.Append("AND (Dossier.Name LIKE @SearchText OR Dossier.Remarks LIKE @SearchText) ");
            sqlQuery.Append("UNION ALL SELECT Dossier.Name ");
            sqlQuery.Append("FROM Dossier INNER JOIN SharedDossiers ON Dossier.ID = SharedDossiers.DossierID INNER JOIN SiteInformation ON Dossier.SiteID = SiteInformation.ID ");
            sqlQuery.Append("WHERE SharedDossiers.UserID = @UserId ");
            sqlQuery.Append("AND (Dossier.Name LIKE @SearchText OR Dossier.Remarks LIKE @SearchText) ");
            sqlQuery.Append("AND (SharedDossiers.AddedFrom IN ('D', 'I', 'C') OR (SharedDossiers.AddedFrom = 'E' AND SharedDossiers.IsInvitationAccepted = 1 AND SharedDossiers.ApprovalStatus = 'ACCEPTED')) AND Dossier.ParentNewsletterId IS NULL AND ");
            sqlQuery.Append("Dossier.UserID IN (SELECT UserID FROM AppUser WHERE MarkDeleted <> 'Y') AND Dossier.MarkDeleted = 0 ) AS DossierNameCollection ");
            sqlQuery.Append("ORDER BY NAME");
            using (var dbInfo = new DatabaseHelper(ConnectionString))
            {
                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    dbInfo.AddParameter("@SearchText", string.Format(CultureInfo.InvariantCulture, "%{0}%", searchText.Trim().EscapeSqlLikeWildcardCharacter().ToSafeSqlString()));
                }
                dbInfo.AddParameter("@UserId", userId);
                dbInfo.AddParameter("@CompanyId", companyId);
                dossierInfo = dbInfo.ExecuteDataSet(sqlQuery.ToString());
            }
            return dossierInfo.HasData()
                ? dossierInfo.Tables[0].AsEnumerable().Select(itm => itm["DossierName"].ToString()).ToList()
                : new List<string>();
        }

        /// <summary>
        /// Determines whether it allows deletion after newsletter sent for the specified dossier identifier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// <c>true</c> if it allows deletion after newsletter sent for the specified dossier identifier; otherwise, <c>false</c>.
        /// </returns>
        public bool IsAllowDeletionAfterNewsletterSent(long dossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Dossiers.Where(x => x.ID == dossierId).Select(x => x.IsAllowDeletionAfterNewsletterSent).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the sub dossier data.
        /// </summary>
        /// <param name="subDossierId">The sub dossier identifier.</param>
        /// <returns>
        /// Returns sub dossier data
        /// </returns>
        public DossierDocDTO GetSubDossierData(long subDossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.DossierDocs.Join(ctx.DossierHeaders, dossierDoc => dossierDoc.DossierHeaderID, dossierHeader => dossierHeader.ID, (dossierDoc, dossierHeader) => new { DossierDoc = dossierDoc, DossierHeader = dossierHeader }).Join(ctx.Dossiers, dossierDoc => dossierDoc.DossierDoc.DossierID, dossier => dossier.ID, (dossierDoc, dossier) => new { DossierDoc = dossierDoc, Dossier = dossier }).Where(x => x.DossierDoc.DossierDoc.ID == subDossierId).Select(item => new DossierDocDTO
                {
                    DossierID = item.DossierDoc.DossierDoc.DossierID,
                    DossierHeaderID = item.DossierDoc.DossierDoc.DossierHeaderID,
                    Level = item.DossierDoc.DossierHeader.Level,
                    DocType = item.Dossier.DossierType,
                    SortingPrio = item.DossierDoc.DossierDoc.SortingPrio
                }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the dossiers.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Get dossier list of particular user
        /// </returns>
        public Dictionary<long, string> GetDossiers(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var dossiers = ctx.Dossiers.Where(x => x.UserID == userId && x.DossierType == DossierType.Dossier && !x.ParentNewsletterId.HasValue && !x.MarkDeleted).Select(x => new DossierDTO { ID = x.ID, Name = x.Name }).ToList();
                var sharedDossiers = ctx.Dossiers.Join(ctx.SharedDossiers, d => d.ID, sd => sd.DossierID, (d, sd) => new { dossier = d, sharedDossier = sd }).Where(x => x.sharedDossier.UserID == userId && x.dossier.DossierType == DossierType.Dossier && !x.dossier.ParentNewsletterId.HasValue && !x.dossier.MarkDeleted && x.sharedDossier.AccessRights == SharingAccessType.Write).Select(x => new DossierDTO { ID = x.dossier.ID, Name = x.dossier.Name }).ToList();
                return dossiers.Union(sharedDossiers).OrderBy(x => x.Name).ToDictionary(x => x.ID, x => x.Name);
            }
        }

        /// <summary>
        /// Gets the dossiers.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierIds">The dossier ids.</param>
        /// <returns>
        /// Returns dataSet containing dossiers information
        /// </returns>
        public DataSet GetDossiers(int userId, ICollection<long> dossierIds)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT Dossier.ID, Name, 'A' AS SortOrder, 'W' AS AccessRights, Dossier.UserID, Dossier.[Type], Dossier.DossierType ");
            sqlQuery.Append("FROM Dossier WHERE Dossier.MarkDeleted = 0 AND UserID = @UserID AND Dossier.ID IN ({0}) ");
            sqlQuery.Append("UNION ");
            sqlQuery.Append("SELECT Dossier.ID, Name, 'B' AS SortOrder, SharedDossiers.AccessRights, Dossier.UserID, Dossier.[Type], Dossier.DossierType ");
            sqlQuery.Append("FROM Dossier INNER JOIN SharedDossiers ON Dossier.ID = SharedDossiers.DossierID ");
            sqlQuery.Append("WHERE SharedDossiers.UserID = @UserID  AND Dossier.MarkDeleted = 0 AND SharedDossiers.DossierID IN ({0}) ");
            sqlQuery.Append("ORDER BY SortOrder");
            using (var db = new DatabaseHelper(ConnectionString))
            {
                db.AddParameter("@UserID", userId);
                var param = db.AddParameters("d", dossierIds);
                return db.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, sqlQuery.ToString(), param));
            }
        }

        /// <summary>
        /// Gets the dossiers for admin.
        /// </summary>
        /// <param name="dossierIds">The dossier ids.</param>
        /// <returns>
        /// Returns dataSet containing dossiers information
        /// </returns>
        public DataSet GetDossiersForAdmin(ICollection<long> dossierIds)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT Dossier.ID, Name, 'A' AS SortOrder, 'W' AS AccessRights, Dossier.UserID, Dossier.[Type], Dossier.DossierType ");
            sqlQuery.Append("FROM Dossier WHERE Dossier.MarkDeleted = 0 AND Dossier.ID IN ({0}) ");
            using (var db = new DatabaseHelper(ConnectionString))
            {
                var param = db.AddParameters("d", dossierIds);
                return db.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, sqlQuery.ToString(), param));
            }
        }

        /// <summary>
        /// Gets the alerts.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns details of mapped alerts
        /// </returns>
        public ICollection<AlertDTO> GetAlerts(int userId, long dossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Dossiers
                    .Join(ctx.DossierHeaderAlertMappings, doSyr => doSyr.ID, doSyrAlertMap => doSyrAlertMap.DossierID, (doSyr, doSyrAlertMap) => new { doSyr, doSyrAlertMap })
                    .Join(ctx.Alerts, doSyrCollection => doSyrCollection.doSyrAlertMap.AlertID, alert => alert.ID, (doSyrCollection, alert) => new { doSyrCollection, alert })
                    .Where(x => !x.alert.MarkDeleted && x.doSyrCollection.doSyr.UserID == userId && x.doSyrCollection.doSyr.ID == dossierId)
                    .Select(x => new AlertDTO()
                    {
                        ID = x.alert.ID,
                        Name = x.alert.Name,
                        UserID = x.alert.UserID
                    }).ToList();
            }
        }

        /// <summary>
        /// Gets the dossier names with identifier.
        /// </summary>
        /// <param name="dossierIds">The dossier ids.</param>
        /// <returns>
        /// Returns dossier names with Id
        /// </returns>
        public IDictionary<long, string> GetDossierNamesWithId(ICollection<long> dossierIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Dossiers.Where(x => dossierIds.Contains(x.ID)).ToDictionary(x => x.ID, x => x.Name);
            }
        }

        /// <summary>
        /// Updates the dossier owner information.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="newOwnerId">The new owner identifier.</param>
        /// <param name="mappedAlertIds">The mapped alert ids.</param>
        /// <param name="isPreventShareAccessToOldOwner">set to <c>true</c> if it prevents share access to old owner.</param>
        public void UpdateDossierOwnerInformation(long dossierId, int userId, int newOwnerId, ICollection<int> mappedAlertIds, bool isPreventShareAccessToOldOwner)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("UPDATE Dossier SET UserID = @NewOwnerID WHERE ID = @DossierID OR ParentNewsletterId = @DossierID ; ");
            if (mappedAlertIds.HasItem())
            {
                sqlQuery.Append("UPDATE Alert SET UserID = @NewOwnerID WHERE ID IN (" + mappedAlertIds.ToSeparateString(",") + ") ; ");
            }

            sqlQuery.Append("DELETE FROM SharedDossiers WHERE DossierId = @DossierID AND UserID = @NewOwnerID ; ");
            if (!isPreventShareAccessToOldOwner)
            {
                sqlQuery.Append("INSERT INTO SharedDossiers (DossierID, UserID, AccessRights) VALUES (@DossierID, @OldOwnerID, @AccessRights) ; ");
            }
            using (var db = new DatabaseHelper(ConnectionString))
            {
                db.AddParameter("@DossierID", dossierId);
                db.AddParameter("@NewOwnerID", newOwnerId);
                db.AddParameter("@OldOwnerID", userId);
                db.AddParameter("@AccessRights", SharingAccessType.Write, DbType.AnsiString);
                db.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery.ToString()));
            }
        }

        /// <summary>
        /// Gets the existing dossiers count.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="excludedDossierId">The excluded dossier identifier.</param>
        /// <param name="isOnlyNoteMove">if set to <c>true</c> it is only note move.</param>
        /// <returns>
        /// Returns existing dossiers count
        /// </returns>
        public int GetExistingDossiersCount(int userId, long? excludedDossierId, bool isOnlyNoteMove)
        {
            const string sharingCondition = "(SharedDossiers.AddedFrom IN ( '" + DossierSharingAddedFromType.Department + "' , '" + DossierSharingAddedFromType.Individual + "' , '" + DossierSharingAddedFromType.Company + "' ) OR (SharedDossiers.AddedFrom='" + DossierSharingAddedFromType.External + "' AND SharedDossiers.IsInvitationAccepted=1  AND SharedDossiers.ApprovalStatus='" + ExternalDossierSharingApprovalStatus.Accepted + "' ))";
            var sqlQuery = "SELECT Dossier.ID as dossierId  FROM Dossier WHERE Dossier.MarkDeleted=0 AND UserID=@UserID AND Dossier.ParentNewsletterId IS NULL ";
            sqlQuery += GetDossierTypeCondition(excludedDossierId, isOnlyNoteMove, false);
            sqlQuery += " UNION ";
            sqlQuery += "SELECT Dossier.ID as dossierId ";
            sqlQuery += "FROM Dossier INNER JOIN SharedDossiers ON Dossier.ID = SharedDossiers.DossierID ";
            sqlQuery += "WHERE SharedDossiers.UserID=@UserID AND SharedDossiers.AccessRights = 'W' AND " + sharingCondition + " AND Dossier.MarkDeleted=0 AND Dossier.ParentNewsletterId IS NULL ";
            sqlQuery += GetDossierTypeCondition(excludedDossierId, isOnlyNoteMove, false);

            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@UserId", userId);
                return Convert.ToInt32(objDb.ExecuteScalar(sqlQuery), CultureInfo.InvariantCulture);
            }
        }

        /// <summary>
        /// Gets the existing bookshelf count.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="excludedDossierId">The excluded dossier identifier.</param>
        /// <param name="isOnlyNoteMove">if set to <c>true</c> [is only note move].</param>
        /// <returns>
        /// Returns existing bookshelf count
        /// </returns>
        public int GetExistingBookshelfCount(int userId, long? excludedDossierId, bool isOnlyNoteMove)
        {
            const string sharingCondition = "(SharedDossiers.AddedFrom IN ( '" + DossierSharingAddedFromType.Department + "' , '" + DossierSharingAddedFromType.Individual + "' , '" + DossierSharingAddedFromType.Company + "' ) OR (SharedDossiers.AddedFrom='" + DossierSharingAddedFromType.External + "' AND SharedDossiers.IsInvitationAccepted=1  AND SharedDossiers.ApprovalStatus='" + ExternalDossierSharingApprovalStatus.Accepted + "' ))";
            var sqlQuery = "SELECT Dossier.ID as dossierId  FROM Dossier WHERE Dossier.MarkDeleted=0 AND UserID=@UserID AND Dossier.ParentNewsletterId IS NULL ";
            sqlQuery += GetDossierTypeCondition(excludedDossierId, isOnlyNoteMove, true);
            sqlQuery += " UNION ";
            sqlQuery += "SELECT Dossier.ID as dossierId ";
            sqlQuery += "FROM Dossier INNER JOIN SharedDossiers ON Dossier.ID = SharedDossiers.DossierID ";
            sqlQuery += "WHERE SharedDossiers.UserID=@UserID AND SharedDossiers.AccessRights = 'W' AND " + sharingCondition + " AND Dossier.MarkDeleted=0 AND Dossier.ParentNewsletterId IS NULL ";
            sqlQuery += GetDossierTypeCondition(excludedDossierId, isOnlyNoteMove, true);

            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@UserId", userId);
                return Convert.ToInt32(objDb.ExecuteScalar(sqlQuery), CultureInfo.InvariantCulture);
            }
        }

        /// <summary>
        /// Gets the home page dossiers.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Return the home page dossiers</returns>
        public ICollection<HomepageDossierDTO> GetHomepageDossiers(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HomepageDossiers.Join(ctx.Dossiers, h => h.DossierId, d => d.ID, (h, d) => new { homepageDossier = h, dossier = d }).Where(x => x.homepageDossier.UserId == userId && x.homepageDossier.IsDeleted != true && !x.dossier.MarkDeleted && x.homepageDossier.SubDossierDocId == null && x.homepageDossier.IsPinned).Select(x => new HomepageDossierDTO() { DossierId = x.homepageDossier.DossierId, Name = x.dossier.Name, IsPinned = x.homepageDossier.IsPinned }).OrderBy(x => x.Name).ToList();
            }
        }

        /// <summary>
        /// Gets the dossiers.
        /// </summary>
        /// <param name="dossierIds">The dossier identifiers</param>
        /// <returns>Return the dossiers</returns>
        public ICollection<DossierDTO> GetDossiersById(ICollection<long> dossierIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var dossierList = new List<DossierDTO>();
                if (dossierIds != null && dossierIds.Count > 0)
                {
                    var dossiers = ctx.Dossiers.Where(x => dossierIds.Contains(x.ID) && !x.MarkDeleted).OrderBy(x => x.Name).Select(x => new DossierDTO { ID = x.ID, Name = x.Name }).ToList();
                    dossierList.AddRange(dossiers);
                }
                return dossierList;
            }
        }

        /// <summary>
        /// Gets the departments.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns list of departments.
        /// </returns>
        public DataSet GetDepartments(int companyId, long dossierId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT DISTINCT DossierId,DepartmentName,AccessRights FROM ShareDossierDept,AppUser ");
            sqlQuery.Append("WHERE dossierId = @DossierID AND (Case When IsNULL(Appuser.department, '') = '' Then '" + DepartmentType.NoDepartmentv2 + "' Else Appuser.Department End) = ShareDossierDept.DepartmentName ");
            sqlQuery.Append("AND Appuser.MarkDeleted <> 'Y' AND compid=@CompanyId ");
            sqlQuery.Append("AND appuser.userid NOT IN( SELECT userid FROM appuser WHERE ");
            sqlQuery.Append("(CAST(CONVERT(VARCHAR,GETDATE(),101) AS DATETIME) >  CAST(CONVERT(VARCHAR,appuser.EndDate,101) AS DATETIME)");
            sqlQuery.Append(" OR ");
            sqlQuery.Append("CAST(CONVERT(VARCHAR,APPUSER.STARTDATE,101) AS DATETIME) > CAST(CONVERT(VARCHAR,GETDATE(),101) AS DATETIME)))");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@DossierID", dossierId);
                objDb.AddParameter("@CompanyId", companyId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the current tags.
        /// </summary>
        /// <param name="documentIds">The document ids.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns dataSet
        /// </returns>
        public DataSet GetCurrentTags(ICollection<string> documentIds, long dossierId)
        {
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var sqlQuery = new StringBuilder();
                sqlQuery.Append("SELECT TagID, TagName, COUNT(*) AS Count FROM ( SELECT DossierDocTag.ID, DossierDocTag.DossierDocID, DossierDocTag.TagID, Tag.TagName ");
                sqlQuery.Append("FROM DossierDocTag, Tag, DossierDoc WHERE DossierDocTag.TagID = Tag.ID AND DossierDocTag.DossierDocID = DossierDoc.ID ");
                sqlQuery.Append("AND DossierDocTag.DossierDocID IN ( SELECT DossierDoc1.ID FROM DossierDoc AS DossierDoc1 LEFT OUTER JOIN DossierNote ON DossierDoc1.DossierNoteID = DossierNote.ID WHERE DossierDoc1.DossierId = @DossierId ");
                if (documentIds.HasItem())
                {
                    var dossierDocIdsParam = objDb.AddParameters("d", documentIds.ToList(), DbType.AnsiString);
                    sqlQuery.Append(string.Format(CultureInfo.InvariantCulture, " AND ( DossierDoc1.DocumentId IN ({0}) OR DossierNote.DocumentID IN ({0}) OR DossierNote.UUID IN ({0}) ", dossierDocIdsParam));
                }
                sqlQuery.Append(" ))) AS tagCollection ");
                sqlQuery.Append("GROUP BY TagID, TagName ORDER BY TagName");
                objDb.AddParameter("@DossierId", dossierId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the other tags.
        /// </summary>
        /// <param name="documentIds">The document ids.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="excludeTagIds">The exclude tag ids.</param>
        /// <returns>
        /// Returns dataSet
        /// </returns>
        public DataSet GetOtherTags(ICollection<string> documentIds, long dossierId, ICollection<long> excludeTagIds)
        {
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var sqlQuery = new StringBuilder();
                sqlQuery.Append("SELECT TagID, TagName, COUNT(*) AS Count FROM (SELECT DossierDocTag.ID, DossierDocTag.DossierDocID, DossierDocTag.TagID, Tag.TagName ");
                sqlQuery.Append("FROM DossierDocTag, Tag, DossierDoc WHERE DossierDocTag.TagID = Tag.ID AND DossierDocTag.DossierDocID = DossierDoc.ID ");
                sqlQuery.Append("AND DossierDocTag.DossierDocID IN (SELECT DossierDoc1.ID FROM DossierDoc AS DossierDoc1 LEFT OUTER JOIN DossierNote ON DossierDoc1.DossierNoteID = DossierNote.ID WHERE DossierDoc1.DossierId = @DossierID");
                if (documentIds.HasItem())
                {
                    var dossierDocIdsParam = objDb.AddParameters("d", documentIds.ToList(), DbType.AnsiString);
                    sqlQuery.Append(string.Format(CultureInfo.InvariantCulture, " AND (DossierDoc1.DocumentId NOT IN ({0}) OR DossierNote.DocumentID NOT IN ({0}) OR DossierNote.UUID NOT IN ({0}) ", dossierDocIdsParam));
                }
                sqlQuery.Append("))) AS tagCollection ");
                if (excludeTagIds.HasItem())
                {
                    sqlQuery.Append("WHERE TagID NOT IN ({0}) ");
                }
                sqlQuery.Append("GROUP BY TagID, TagName ORDER BY TagName");
                objDb.AddParameter("@DossierID", dossierId);
                var param = objDb.AddParameters("e", excludeTagIds.ToList());
                return objDb.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, sqlQuery.ToString(), param));
            }
        }

        /// <summary>
        /// Gets the dossier documents.
        /// </summary>
        /// <param name="documentIds">The document ids.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns the dossier doc Ids
        /// </returns>
        public DataSet GetDossierDocuments(ICollection<string> documentIds, long dossierId)
        {
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var sqlQuery = new StringBuilder();
                sqlQuery.Append("SELECT DossierId, DossierDoc.ID AS DossierDocID, DossierDoc.DocumentId, DocType, ISNULL( ISNULL(DossierDoc.DocumentID, DossierNote.DocumentID), DossierNote.UUID) AS FinalDocumentID FROM DossierDoc LEFT OUTER JOIN DossierNote ON DossierDoc.DossierNoteID = DossierNote.ID WHERE DossierId = @DossierID ");
                if (documentIds.HasItem())
                {
                    var dossierDocIdsParam = objDb.AddParameters("d", documentIds.ToList(), DbType.AnsiString);
                    sqlQuery.Append(string.Format(CultureInfo.InvariantCulture, " AND ( DossierDoc.DocumentId IN ({0}) OR DossierNote.DocumentID IN ({0}) OR DossierNote.UUID IN ({0})) ", dossierDocIdsParam));
                }
                objDb.AddParameter("@DossierID", dossierId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Checks the name of the tag.
        /// </summary>
        /// <param name="tagName">Name of the tag.</param>
        /// <returns>
        /// Returns Tag id
        /// </returns>
        public long CheckTagName(string tagName)
        {
            long tagId = 0;
            if (!string.IsNullOrWhiteSpace(tagName))
            {
                const string sqlQuery = "SELECT ID FROM Tag WHERE TagName COLLATE SQL_Latin1_General_CP1_CS_AS = @TagName";
                using (var objDb = new DatabaseHelper(ConnectionString))
                {
                    objDb.AddParameter("@TagName", string.Format(CultureInfo.InvariantCulture, "{0}", tagName.Trim()));
                    tagId = (long?)objDb.ExecuteScalar(sqlQuery) ?? 0;
                }
            }
            return tagId;
        }

        /// <summary>
        /// Inserts the new tag.
        /// </summary>
        /// <param name="tagId">The tag identifier.</param>
        /// <param name="dossDocId">The doss document identifier.</param>
        /// <param name="tagName">Name of the tag.</param>
        /// <returns>
        /// Returns tag identifier.
        /// </returns>
        public long InsertNewTag(long tagId, long dossDocId, string tagName)
        {
            var newTagId = tagId;
            if (tagId > 0)
            {
                if (dossDocId != 0)
                {
                    using (var ctx = new LegalIntelligenceEntitiesExtended())
                    {
                        var dossierDoc = ctx.DossierDocTags.FirstOrDefault(x => x.DossierDocID == dossDocId && x.TagID == tagId);
                        if (dossierDoc == null)
                        {
                            ctx.DossierDocTags.Add(new DossierDocTag { DossierDocID = dossDocId, TagID = tagId });
                            ctx.SaveChanges();
                        }
                    }
                }
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(tagName))
                {
                    using (var ctx = new LegalIntelligenceEntitiesExtended())
                    {
                        var newTag = ctx.Tags.Add(new Tag { TagName = tagName });
                        ctx.SaveChanges();
                        if (newTag != null && newTag.ID > 0 && dossDocId > 0)
                        {
                            newTagId = newTag.ID;
                            ctx.DossierDocTags.Add(new DossierDocTag { TagID = newTag.ID, DossierDocID = dossDocId });
                            ctx.SaveChanges();
                        }
                    }
                }
            }
            return newTagId;
        }

        /// <summary>
        /// Performs the existing checked tags operation.
        /// </summary>
        /// <param name="tagId">The tag identifier.</param>
        /// <param name="dossDocId">The doss document identifier.</param>
        public void PerformExistingCheckedTagsOperation(long tagId, long dossDocId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var dossierDoc = ctx.DossierDocTags.FirstOrDefault(x => x.DossierDocID == dossDocId && x.TagID == tagId);
                if (dossierDoc == null)
                {
                    ctx.DossierDocTags.Add(new DossierDocTag { DossierDocID = dossDocId, TagID = tagId });
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Performs the existing not checked tags operation.
        /// </summary>
        /// <param name="tagIdValue">The tag identifier value.</param>
        /// <param name="dossDocId">The doss document identifier.</param>
        public void PerformExistingNotCheckedTagsOperation(long tagIdValue, long dossDocId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var dossierDoc = ctx.DossierDocTags.FirstOrDefault(x => x.DossierDocID == dossDocId && x.TagID == tagIdValue);
                if (dossierDoc != null)
                {
                    ctx.DossierDocTags.Remove(dossierDoc);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Determines whether is enable sharing with external company the specified dossier identifier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        ///   Return true,if is enable sharing with external company otherwise return false.
        /// </returns>
        public bool IsEnableSharingWithExternalCompany(long dossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Dossiers.Count(x => x.ID == dossierId && !x.MarkDeleted && x.EnableSharingWithExternalCompany == true && x.EnableSharingWithExternalCompany != null) > 0;
            }
        }

        /// <summary>
        /// Gets the dossier owner detail by dossier identifier.
        /// </summary>
        /// <param name="dossierIds">The dossier ids.</param>
        /// <returns>Return owner detail</returns>
        public DossierDTO GetDossierOwnerDetailByDossierId(ICollection<long> dossierIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Join(ctx.Dossiers, a => a.UserID, d => d.UserID, (a, d) => new { UserTable = a, DossierTable = d }).Where(x => dossierIds.Contains(x.DossierTable.ID)).Select(x => new DossierDTO
                {
                    UserFullName = x.UserTable.FullName,
                    ID = x.DossierTable.ID,
                    UserEmail = x.UserTable.Email,
                    UserID = x.UserTable.UserID
                }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the user identifier by dossier identifier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>Return userId</returns>
        public int GetUserIdByDossierId(long dossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Dossiers.Where(x => x.ID == dossierId).Select(x => x.UserID).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the dossier details by dossier identifier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns dossier details.
        /// </returns>
        public DossierDTO GetDossierDetailsByDossierId(long dossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Dossiers.Where(x => x.ID == dossierId).Select(x => new DossierDTO
                {
                    Name = x.Name,
                    UserID = x.UserID
                }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Updates the last newsletter sent on.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        public void UpdateLastNewsletterSentOn(long dossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var dossier = ctx.Dossiers.FirstOrDefault(x => x.ID == dossierId);
                if (dossier != null)
                {
                    dossier.LastNewsletterSentOn = DateTime.Now;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Checks the user with private note from department.
        /// </summary>
        /// <param name="departments">The departments.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Return private note users from removed department
        /// </returns>
        public DataSet CheckUserWithPrivateNoteFromDepartment(ICollection<string> departments, long dossierId, int userId, int companyId)
        {
            var dossierNoteData = new DataSet
            {
                Locale = CultureInfo.InvariantCulture
            };
            if (departments.HasItem())
            {
                var departmentsToRemove = string.Join(", ", departments.Distinct());
                departmentsToRemove = departmentsToRemove.Replace(DepartmentType.NoDepartmentv2, "");
                var sqlQuery = new StringBuilder();
                sqlQuery.Append("SELECT DISTINCT N.UserID FROM DossierDoc D INNER JOIN DossierNote N ON D.ID = N.DossierDocID OR D.DossierNoteID = N.ID WHERE DossierID = @DossierId AND N.IsPublic = 0 AND N.UserID <> @UserId AND N.UserID IN (SELECT UserID FROM AppUser WHERE CompID = @CompanyId AND Department IN ('" + departmentsToRemove.Trim().Replace("'", "''").Replace(",", "','") + "'))");
                using (var objDb = new DatabaseHelper(ConnectionString))
                {
                    objDb.AddParameter("@DossierId", dossierId);
                    objDb.AddParameter("@UserId", userId);
                    objDb.AddParameter("@CompanyId", companyId);
                    dossierNoteData = objDb.ExecuteDataSet(sqlQuery.ToString());
                }
            }
            return dossierNoteData;
        }

        /// <summary>
        /// Dossiers authorization.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierIds">The dossier ids.</param>
        /// <param name="dossierAuthorizationMode">The dossier authorization mode.</param>
        /// <returns>
        /// true if dossier authorized else false
        /// </returns>
        public bool DossierAuthorization(int userId, ICollection<long> dossierIds, DossierAuthorizationMode dossierAuthorizationMode)
        {
            var sqlQuery = new StringBuilder();
            DataSet dossierData;
            var writeAccessValue = SharingAccessType.Write;
            sqlQuery.Append(" SELECT Dossier.ID AS DossierId FROM Dossier WHERE Dossier.MarkDeleted <> 1 AND Dossier.UserID = @UserId AND Dossier.ID IN ({0}) ");
            if (dossierAuthorizationMode.Equals(DossierAuthorizationMode.WriteAccess))
            {
                sqlQuery.Append(" UNION ");
                sqlQuery.Append(" SELECT SharedDossiers.DossierID AS DossierId FROM SharedDossiers WHERE SharedDossiers.UserID = @UserId AND SharedDossiers.DossierID IN ({0})  AND SharedDossiers.AccessRights = " + "'" + writeAccessValue + "'");
            }
            else if (dossierAuthorizationMode.Equals(DossierAuthorizationMode.Access))
            {
                sqlQuery.Append(" UNION ");
                sqlQuery.Append(" SELECT SharedDossiers.DossierID AS DossierId FROM SharedDossiers  WHERE SharedDossiers.UserID = @UserId AND SharedDossiers.DossierID IN ({0}) AND ( SharedDossiers.AddedFrom IN ( '" + DossierSharingAddedFromType.Department + "' , '" + DossierSharingAddedFromType.Individual + "' , '" + DossierSharingAddedFromType.Company + "' ) OR (SharedDossiers.AddedFrom IN ( '" + DossierSharingAddedFromType.External + "' )  AND SharedDossiers.IsInvitationAccepted = 1  AND SharedDossiers.ApprovalStatus = '" + ExternalDossierSharingApprovalStatus.Accepted + "' )) ");
                sqlQuery.Append(" UNION ");
                sqlQuery.Append(" SELECT Dossier.ID AS DossierId FROM  Dossier WHERE  Dossier.UserID <> @UserId AND Dossier.MarkDeleted = 0 AND Dossier.IsPublic = 1 AND Dossier.ID NOT IN (SELECT DossierID FROM  SharedDossiers WHERE  UserID = @UserId) ");
                sqlQuery.Append(" AND Dossier.UserID IN (SELECT UserID FROM  AppUser WHERE  CompID = (SELECT Company.CompID FROM Company JOIN AppUser ON Company.CompID = AppUser.CompID WHERE AppUser.UserID = @UserId) AND MarkDeleted <> '" + DeleteStatus.Yes + "') ");
                sqlQuery.Append(" AND Dossier.UserID NOT IN ( SELECT UserID FROM  AppUser WHERE  Cast(CONVERT(VARCHAR, GETDATE(), 101) AS DATETIME) > Cast(CONVERT(VARCHAR, AppUser.EndDate, 101) AS DATETIME) ");
                sqlQuery.Append(" OR Cast( CONVERT(VARCHAR, AppUser.StartDate, 101) AS DATETIME) > Cast(CONVERT(VARCHAR, GETDATE(), 101) AS DATETIME)) AND Dossier.ID IN ({0}) ");
            }

            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@UserId", userId);
                var parameter = objDb.AddParameters("d", dossierIds.Distinct().ToList());
                dossierData = objDb.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, sqlQuery.ToString(), parameter));
            }

            if (dossierData.HasData())
            {
                var requestedDossierCount = dossierData.Tables[0].AsEnumerable().Select(x => x.Field<long>("DossierId")).Distinct().Count();
                if (dossierIds.Distinct().Count() >= requestedDossierCount)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Gets the removed user identifier with private note.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userIdForRemove">The user identifier for remove.</param>
        /// <returns>
        /// Return private note users as data set
        /// </returns>
        public DataSet GetRemovedUserIdWithPrivateNote(int userId, long dossierId, ICollection<int> userIdForRemove)
        {
            var sqlQuery = new StringBuilder();
            var userIds = string.Join(", ", userIdForRemove.Select(x => x.ToString(CultureInfo.InvariantCulture)).ToList());
            sqlQuery.Append("SELECT DISTINCT N.UserID FROM DossierDoc D INNER JOIN DossierNote N ON D.ID = N.DossierDocID OR D.DossierNoteID = N.ID  WHERE N.IsPublic = 0 AND N.UserID <> @UserId AND D.DossierID = @DossierId AND N.UserID IN (" + userIds + ")");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@UserId", userId);
                objDb.AddParameter("@DossierId", dossierId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the remove shared user email department.
        /// </summary>
        /// <param name="departments">The departments.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Get shared user email data set from selected department
        /// </returns>
        public DataSet GetRemoveSharedUserEmailDepartment(ICollection<string> departments, int userId, int companyId)
        {
            var sqlQuery = new StringBuilder();
            var isNoDepartmentSelected = false;
            var department = string.Join("','", departments.Select(x => x.ToString().Replace("'", "''")).ToList());
            if (departments.Any(x => x.Equals(DepartmentType.NoDepartmentv2.Trim(), StringComparison.Ordinal)))
            {
                isNoDepartmentSelected = true;
            }

            sqlQuery.Append("SELECT UserID,Email FROM (SELECT UserID,(SELECT VerifiedEmail FROM VW_UserListWithUniStuff WHERE UserId = AppUser.UserID) AS Email FROM AppUser WHERE ");
            if (isNoDepartmentSelected)
            {
                sqlQuery.Append(" (AppUser.Department IN('" + department + "') OR (AppUser.Department IS NULL OR AppUser.Department = ''))");
            }
            else
            {
                sqlQuery.Append(" AppUser.Department IN('" + department + "')");
            }

            sqlQuery.Append(" AND AppUser.MarkDeleted <> '" + DeleteStatus.Yes + "' and CompId = @CompanyId");
            sqlQuery.Append(" AND UserID NOT IN((SELECT UserID FROM AppUser WHERE ");
            sqlQuery.Append(" CAST(CONVERT(VARCHAR, GETDATE(), 101) as DATETIME) > ");
            sqlQuery.Append(" CAST(CONVERT(VARCHAR, AppUser.EndDate, 101) as DATETIME) OR ");
            sqlQuery.Append(" CAST(CONVERT(VARCHAR, AppUser.StartDate, 101) as DATETIME) > CAST(CONVERT(VARCHAR, GETDATE(), 101) as DATETIME))) and UserID <> @UserId ");
            sqlQuery.Append(" AND Status <> '" + UserStatusCode.Deactivated + "'AND Status <> '" + UserStatusCode.Unconfirmed + "'");
            sqlQuery.Append(") AS T WHERE Email <> ''");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@UserId", userId);
                objDb.AddParameter("@CompanyId", companyId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the shared user email department.
        /// </summary>
        /// <param name="departments">The departments.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Return data set of users from selected department
        /// </returns>
        public DataSet GetSharedUserEmailDepartment(ICollection<string> departments, long dossierId, int userId, int companyId)
        {
            var sqlQuery = new StringBuilder();
            var isNoDepartmentSelected = false;
            sqlQuery.Append("SELECT UserID, Email, AccessRights FROM ");
            sqlQuery.Append("(SELECT UserID, (SELECT VerifiedEmail FROM VW_UserListWithUniStuff WHERE UserId = AppUser.UserID) AS Email, (SELECT TOP 1 AccessRights FROM ShareDossierDept WHERE DepartmentName = (CASE WHEN ISNULL(AppUser.Department,'')='' THEN '" + DepartmentType.NoDepartment + "' ELSE AppUser.Department END) AND ");
            sqlQuery.Append(" DossierId = @DossierId ) AS AccessRights, Status FROM AppUser WHERE ");
            var department = string.Join("','", departments.Select(x => x.ToString().Replace("'", "''")).ToList());
            if (departments.Any(x => x.Equals(DepartmentType.NoDepartmentv2.Trim(), StringComparison.Ordinal)))
            {
                isNoDepartmentSelected = true;
            }
            if (isNoDepartmentSelected)
            {
                sqlQuery.Append(" (AppUser.Department IN('" + department + "') OR (AppUser.Department IS NULL OR AppUser.Department = ''))");
            }
            else
            {
                sqlQuery.Append(" AppUser.Department IN('" + department + "')");
            }

            sqlQuery.Append(" AND UserId <>  @UserId AND MarkDeleted <> '" + DeleteStatus.Yes + "' AND CompId = @CompanyId ");
            sqlQuery.Append(" AND UserId NOT IN((SELECT UserId FROM AppUser WHERE ");
            sqlQuery.Append(" CAST(CONVERT(VARCHAR, GETDATE(), 101) AS DATETIME) > ");
            sqlQuery.Append(" CAST(CONVERT(VARCHAR, AppUser.EndDate, 101) AS DATETIME) OR ");
            sqlQuery.Append(" CAST(CONVERT(VARCHAR, AppUser.StartDate, 101) AS DATETIME) > CAST(CONVERT(VARCHAR, GETDATE(), 101) AS DATETIME)))) AS T WHERE Email <> '' ");
            sqlQuery.Append(" and status <> '" + UserStatusCode.Deactivated + "' and status <> '" + UserStatusCode.Unconfirmed + "' ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@DossierId", dossierId);
                objDb.AddParameter("@UserId", userId);
                objDb.AddParameter("@CompanyId", companyId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the user email address.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <returns>
        /// Return user email address as data set
        /// </returns>
        public DataSet GetUserEmailAddress(ICollection<int> userIds)
        {
            var sqlQuery = new StringBuilder();
            var userIdList = string.Join(", ", userIds.Select(x => x.ToString(CultureInfo.InvariantCulture)).Distinct());
            sqlQuery.Append("SELECT UserId,Email FROM (SELECT UserId,(SELECT VerifiedEmail FROM VW_UserListWithUniStuff WHERE UserId = AppUser.UserId) AS Email FROM AppUser WHERE AppUser.UserId IN(" + userIdList + ")) AS T WHERE Email <> ''");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the user email list.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <returns>
        /// Return user email address as list
        /// </returns>
        public ICollection<string> GetUserEmailList(ICollection<int> userIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Where(x => userIds.Contains(x.UserID)).Select(x => x.Email).ToList();
            }
        }

        /// <summary>
        /// Gets the users with private note on remove share.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="removedUserIds">The removed user identifiers.</param>
        /// <returns>
        /// Return private note userId list
        /// </returns>
        public ICollection<int> GetUsersWithPrivateNoteOnRemoveShare(long dossierId, ICollection<int> removedUserIds)
        {
            DataSet userData = null;
            if (removedUserIds.Count > 0)
            {
                var userIds = string.Join(",", removedUserIds.Select(x => x.ToString(CultureInfo.InvariantCulture)).ToList());
                var sqlQuery = new StringBuilder();
                sqlQuery.Append("SELECT DISTINCT UserID FROM AppUser WHERE UserID IN (SELECT N.UserID FROM DossierDoc AS D INNER JOIN DossierNote AS N ON D.DossierNoteID = N.ID OR D.ID = N.DossierDocID WHERE D.DossierID = @DossierID AND N.IsPublic  =0 AND N.UserID IN (" + userIds + "))");
                using (var objDb = new DatabaseHelper(ConnectionString))
                {
                    objDb.AddParameter("@DossierID", dossierId);
                    userData = objDb.ExecuteDataSet(sqlQuery.ToString());
                }
            }
            var userIdList = new List<int>();
            if (userData != null && userData.HasData())
            {
                userIdList.AddRange(userData.Tables[0].AsEnumerable().Select(x => x.Field<int>("UserID")).ToList());
            }

            return userIdList;
        }

        /// <summary>
        /// Updates the external company sharing status.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="isExternalCompanySharing">true if external company sharing else false.</param>
        public void UpdateExternalCompanySharingStatus(long dossierId, bool isExternalCompanySharing)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var dossier = ctx.Dossiers.FirstOrDefault(x => x.ID == dossierId);
                if (dossier != null)
                {
                    dossier.EnableSharingWithExternalCompany = isExternalCompanySharing;
                    ctx.SaveChanges();
                }

            }
        }

        /// <summary>
        /// Updates the type of the newsletter distribution access.
        /// </summary>
        /// <param name="newsletterId">The newsletter identifier.</param>
        /// <param name="distributionListType">Type of the distribution list.</param>
        public void UpdateNewsletterDistributionAccessType(long newsletterId, int distributionListType)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var dossierData = ctx.Dossiers.FirstOrDefault(x => x.ID == newsletterId);
                if (dossierData != null)
                {
                    dossierData.NewsletterDistributionListType = distributionListType;
                    dossierData.IsPublic = false;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the archive dossiers from past years.
        /// </summary>
        /// <returns>Return the dossiers</returns>
        public ICollection<DossierDTO> GetArchiveDossiersFromPastYears()
        {
            var baselineDate = DateTime.Now.AddYears(-1);
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Dossiers.Where(x => !x.MarkDeleted && x.ParentNewsletterId != null && (!x.DateCreated.HasValue || x.DateCreated.Value < DbFunctions.TruncateTime(baselineDate)) && (!x.LastChangedDate.HasValue || x.LastChangedDate.Value < baselineDate)).Select(item => new DossierDTO { ID = item.ID, Name = item.Name, UserID = item.UserID }).ToList();
            }
        }

        /// <summary>
        /// Gets the collections.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns collections
        /// </returns>
        public DataSet GetCollections(int userId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT Id, Name FROM (");
            sqlQuery.Append("SELECT Id,Name FROM Dossier WHERE UserID=@UserId AND DossierType=@DossierType AND MarkDeleted=0 ");
            sqlQuery.Append("UNION ");
            sqlQuery.Append("SELECT DossierId as Id,Name FROM Dossier d INNER JOIN SharedDossiers sd ON d.ID=sd.DossierID WHERE sd.UserID=@UserId AND DossierType=@DossierType AND MarkDeleted=0 AND (sd.AddedFrom IN('D','I','C') OR (sd.AddedFrom='E' AND sd.IsInvitationAccepted=1 AND sd.ApprovalStatus = @ApprovalStatus)) ");
            sqlQuery.Append("UNION ");
            sqlQuery.Append("SELECT Id,Name FROM Dossier WHERE IsPublic=1 AND UserID<>@UserId AND MarkDeleted=0 AND DossierType=@DossierType AND ID NOT IN (SELECT DossierID FROM SharedDossiers WHERE UserID=@UserId) AND UserID in (SELECT UserID FROM AppUser WHERE compid=(SELECT compid FROM appuser WHERE userid=@UserId) AND MarkDeleted<>'Y') AND UserID NOT IN (SELECT UserID FROM AppUser WHERE CAST(CONVERT(varchar,GETDATE(),101) as datetime) > CAST(CONVERT(varchar,EndDate,101) as datetime) OR CAST(CONVERT(varchar,StartDate,101) as datetime) > cast(convert(varchar,getdate(),101) as datetime)) ");
            sqlQuery.Append(") AS Collection ORDER BY Name ASC");

            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@UserId", userId);
                objDb.AddParameter("@DossierType", DossierType.Collection, DbType.AnsiString);
                objDb.AddParameter("@ApprovalStatus", ExternalDossierSharingApprovalStatus.Accepted, DbType.AnsiString);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the collections.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="collectionIds">The collection ids.</param>
        /// <returns>
        /// Returns collections
        /// </returns>
        public DataSet GetCollections(int userId, ICollection<long> collectionIds)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT Id,Name FROM Dossier WHERE UserID=@UserId AND DossierType=@DossierType AND MarkDeleted=0 AND Id IN ({0}) ");
            sqlQuery.Append("UNION ");
            sqlQuery.Append("SELECT DossierId as Id,Name FROM Dossier d INNER JOIN SharedDossiers sd ON d.ID=sd.DossierID WHERE sd.UserID=@UserId AND DossierType=@DossierType AND MarkDeleted=0 AND (sd.AddedFrom IN('D','I','C') OR (sd.AddedFrom='E' AND sd.IsInvitationAccepted=1 AND sd.ApprovalStatus = @ApprovalStatus)) AND d.ID IN ({0}) ");
            sqlQuery.Append("UNION ");
            sqlQuery.Append("SELECT Id,Name FROM Dossier WHERE IsPublic=1 AND UserID<>@UserId AND MarkDeleted=0 AND DossierType=@DossierType AND ID NOT IN (SELECT DossierID FROM SharedDossiers WHERE UserID=@UserId) AND UserID in (SELECT UserID FROM AppUser WHERE compid=(SELECT compid FROM appuser WHERE userid=@UserId) AND MarkDeleted<>'Y') AND UserID NOT IN (SELECT UserID FROM AppUser WHERE CAST(CONVERT(varchar,GETDATE(),101) as datetime) > CAST(CONVERT(varchar,EndDate,101) as datetime) OR CAST(CONVERT(varchar,StartDate,101) as datetime) > cast(convert(varchar,getdate(),101) as datetime)) AND Id IN ({0}) ");

            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@UserId", userId);
                objDb.AddParameter("@DossierType", DossierType.Collection, DbType.AnsiString);
                objDb.AddParameter("@ApprovalStatus", ExternalDossierSharingApprovalStatus.Accepted, DbType.AnsiString);
                var param = objDb.AddParameters("d", collectionIds);
                return objDb.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, sqlQuery.ToString(), param));
            }
        }

        /// <summary>
        /// Sets the dossier as private.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        public void SetDossierAsPrivate(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var dossiers = ctx.Dossiers.Where(d => d.UserID == userId && !d.MarkDeleted).Select(d => d).ToList();
                if(dossiers.Count> 0)
                {
                    foreach (var dossier in dossiers)
                    {
                        dossier.Type = SharingTypes.Private;
                        dossier.IsPublic = false;
                        dossier.CompanyAccessRights = null;
                        dossier.NewsletterDistributionListType = SharingTypes.Private;
                        dossier.EnableSharingWithExternalCompany = false;
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Filters the selected dossier.
        /// </summary>
        /// <param name="sqlQuery">The SQL query.</param>
        /// <param name="selectedDossierIds">The selected dossier ids.</param>
        private static void FilterSelectedDossier(StringBuilder sqlQuery, ICollection<long> selectedDossierIds)
        {
            if (selectedDossierIds != null && selectedDossierIds.Count > 0)
            {
                sqlQuery.Append("AND Dossier.ID IN (" + selectedDossierIds.ToSeparateString(",") + ") ");
            }
        }

        #endregion
    }
}