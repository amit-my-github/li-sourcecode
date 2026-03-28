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

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Company access repository class
    /// </summary>
    public class CompanyAccessRepository : RepositoryBase, ICompanyAccessRepository
    {
        #region Methods

        /// <summary>
        /// Gets the excluded access codes.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns excluded access codes
        /// </returns>
        public DataSet GetExcludedAccessCodes(int companyId, int? subSiteId)
        {
            var sqlQuery = new StringBuilder();
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                sqlQuery.Append("SELECT AccessCodes.AccessCode FROM CompanyAccess INNER JOIN AccessCodes ON CompanyAccess.AccessCodeID=AccessCodes.AccessCodeID WHERE CompanyAccess.CompID=@CompanyId AND CompanyAccess.IsExcluded=1 ");
                if (subSiteId.HasValue)
                {
                    sqlQuery.Append("AND CompanyAccess.SiteID=@SiteId");
                    objDb.AddParameter("@SiteId", subSiteId.Value);
                }
                else
                {
                    sqlQuery.Append("AND CompanyAccess.SiteID IN (SELECT SiteID FROM CompanySiteAccess WHERE CompID=@CompanyId)");
                }
                objDb.AddParameter("@CompanyId", companyId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQuery = "DELETE FROM CompanyAccess WHERE CompID IN ({0})";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Add access code the specified company accesses..
        /// </summary>
        /// <param name="companyAccesses">The company accesses.</param>
        public void AddAccessCode(ICollection<CompanyAccess> companyAccesses)
        {
            if (companyAccesses != null && companyAccesses.Count > 0)
            {
                var sqlQuery = new StringBuilder();
                using (var objDb = new DatabaseHelper(ConnectionString))
                {
                    sqlQuery.Append("INSERT INTO CompanyAccess(CompID,AccessCodeID,IsAccessToAllUsers,IsExcluded,SiteID) VALUES (@CompID,@AccessCodeID,@IsAccessToAllUsers,@IsExcluded,@SiteID)");
                    foreach (var item in companyAccesses)
                    {
                        objDb.AddParameter("@CompID", item.CompID);
                        objDb.AddParameter("@AccessCodeID", item.AccessCodeID);
                        objDb.AddParameter("@IsAccessToAllUsers", item.IsAccessToAllUsers);
                        objDb.AddParameter("@IsExcluded", item.IsExcluded);
                        objDb.AddParameter("@SiteID", item.SiteID);
                        objDb.ExecuteNonQuery(sqlQuery.ToString());
                    }
                }
            }
        }

        /// <summary>
        /// Deletes the access code.
        /// </summary>
        /// <param name="companyAccess">The company access.</param>
        public void DeleteAccessCode(CompanyAccess companyAccess)
        {
            if (companyAccess != null)
            {
                var sqlQuery = new StringBuilder();
                using (var objDb = new DatabaseHelper(ConnectionString))
                {
                    sqlQuery.Append("Delete From CompanyAccess Where CompID=@CompID AND SiteID=@SiteID AND AccessCodeID=@AccessCodeID");
                    objDb.AddParameter("@CompID", companyAccess.CompID);
                    objDb.AddParameter("@AccessCodeID", companyAccess.AccessCodeID);
                    objDb.AddParameter("@SiteID", companyAccess.SiteID);
                    objDb.ExecuteNonQuery(sqlQuery.ToString());
                }
            }
        }

        /// <summary>
        /// Deletes the specified company accesses.
        /// </summary>
        /// <param name="companyAccess">The company accesses.</param>
        public void DeleteAccessCode(ICollection<CompanyAccess> companyAccess)
        {
            if (companyAccess != null && companyAccess.Count > 0)
            {
                var sqlQuery = new StringBuilder();
                using (var objDb = new DatabaseHelper(ConnectionString))
                {
                    sqlQuery.Append("Delete From CompanyAccess Where CompID=@CompID AND SiteID=@SiteID AND AccessCodeID=@AccessCodeID");
                    foreach (var item in companyAccess)
                    {
                        objDb.AddParameter("@CompID", item.CompID);
                        objDb.AddParameter("@AccessCodeID", item.AccessCodeID);
                        objDb.AddParameter("@SiteID", item.SiteID);
                        objDb.ExecuteNonQuery(sqlQuery.ToString());
                    }
                }
            }
        }

        /// <summary>
        /// Removes the access codes.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="accessCodeId">The access code identifier.</param>
        public void RemoveAccessCodes(int companyId, int accessCodeId)
        {
            var sqlQuery = new StringBuilder();
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                sqlQuery.Append("Delete From CompanyAccess Where CompID=@CompID AND AccessCodeID=@AccessCodeID");
                objDb.AddParameter("@CompID", companyId);
                objDb.AddParameter("@AccessCodeID", accessCodeId);
                objDb.ExecuteNonQuery(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// removes the access codes.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="accessCodeIds">The access code ids.</param>
        public void RemoveAccessCodes(int companyId, int subSiteId, ICollection<int> accessCodeIds)
        {
            var sqlQuery = new StringBuilder();
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                sqlQuery.Append("DELETE FROM CompanyAccess WHERE CompID=@CompID AND SiteID=@SiteID AND AccessCodeID IN (" + string.Join(",", accessCodeIds) + ")");
                objDb.AddParameter("@CompID", companyId);
                objDb.AddParameter("@SiteID", subSiteId);
                objDb.ExecuteNonQuery(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Excludes the access codes.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="accessCodeId">The access code identifier.</param>
        public void ExcludeAccessCodes(int companyId, int accessCodeId)
        {
            var sqlQuery = new StringBuilder();
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                sqlQuery.Append("Update CompanyAccess Set IsExcluded=1 ,LastModified=GETDATE() From CompanyAccess Where CompID=@CompID AND AccessCodeID=@AccessCodeID");
                objDb.AddParameter("@CompID", companyId);
                objDb.AddParameter("@AccessCodeID", accessCodeId);
                objDb.ExecuteNonQuery(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Updates the access code access.
        /// </summary>
        /// <param name="companyAccess">The company access.</param>
        public void UpdateAccessCode(CompanyAccess companyAccess)
        {
            if (companyAccess != null)
            {
                var sqlQuery = new StringBuilder();
                using (var objDb = new DatabaseHelper(ConnectionString))
                {
                    sqlQuery.Append("Update CompanyAccess Set IsAccessToAllUsers=@IsAccessToAllUsers,IsExcluded=@IsExcluded, LastModified=GETDATE() Where CompID=@CompID AND SiteID=@SiteID AND AccessCodeID=@AccessCodeID");
                    objDb.AddParameter("@CompID", companyAccess.CompID);
                    objDb.AddParameter("@AccessCodeID", companyAccess.AccessCodeID);
                    objDb.AddParameter("@IsAccessToAllUsers", companyAccess.IsAccessToAllUsers);
                    objDb.AddParameter("@IsExcluded", companyAccess.IsExcluded);
                    objDb.AddParameter("@SiteID", companyAccess.SiteID);
                    objDb.ExecuteNonQuery(sqlQuery.ToString());
                }
            }
        }

        /// <summary>
        /// Updates the access code access.
        /// </summary>
        /// <param name="companyAccess">The company access.</param>
        public void UpdateAccessCode(ICollection<CompanyAccess> companyAccess)
        {
            if (companyAccess != null && companyAccess.Count > 0)
            {
                var sqlQuery = new StringBuilder();
                using (var objDb = new DatabaseHelper(ConnectionString))
                {
                    sqlQuery.Append("Update CompanyAccess Set IsAccessToAllUsers=@IsAccessToAllUsers,IsExcluded=@IsExcluded, LastModified=GETDATE() Where CompID=@CompID AND SiteID=@SiteID AND AccessCodeID=@AccessCodeID");
                    foreach (var item in companyAccess)
                    {
                        objDb.AddParameter("@CompID", item.CompID);
                        objDb.AddParameter("@AccessCodeID", item.AccessCodeID);
                        objDb.AddParameter("@IsAccessToAllUsers", item.IsAccessToAllUsers);
                        objDb.AddParameter("@IsExcluded", item.IsExcluded);
                        objDb.AddParameter("@SiteID", item.SiteID);
                        objDb.ExecuteNonQuery(sqlQuery.ToString());
                    }
                }
            }
        }

        /// <summary>
        /// Gets the non excluded access codes.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="accessCodesIds">The access codes ids.</param>
        /// <returns>
        /// Returns result set for non excluded access code
        /// </returns>
        public DataSet GetAccessCodes(int companyId, int subSiteId, ICollection<int> accessCodesIds)
        {
            var query = new StringBuilder();
            query.Append("SELECT CompanyAccess.AccessCodeID,CompanyAccess.IsAccessToAllUsers FROM CompanyAccess INNER JOIN AccessCodes ON AccessCodes.AccessCodeID=CompanyAccess.AccessCodeID  ");
            query.Append(" WHERE CompanyAccess.CompID=@CompID AND AccessCodes.IsFree=0 AND CompanyAccess.IsExcluded=0 AND CompanyAccess.SiteID=@SiteID AND  AccessCodes.AccessCodeID NOT IN (SELECT AccessCodeID FROM AccessCodes WHERE AccessCode LIKE '" + DigibiebAccessCode.DigibiebAccessCodePrefix.EscapeSqlLikeWildcardCharacter() + "%' OR AccessCode LIKE '" + DigibiebAccessCode.CollectionAccessCodePrefix.EscapeSqlLikeWildcardCharacter() + "%') ");
            if (accessCodesIds != null && accessCodesIds.Count > 0)
            {
                query.Append(" AND CompanyAccess.AccessCodeID IN (" + string.Join(",", accessCodesIds) + ") ");
            }
            using (var objDd = new DatabaseHelper(ConnectionString))
            {
                objDd.AddParameter("@CompID", companyId);
                objDd.AddParameter("@SiteID", subSiteId);
                return objDd.ExecuteDataSet(query.ToString());
            }
        }

        /// <summary>
        /// Gets the company access rights data by company.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns those access code which assigned to particular company 
        /// </returns>
        public DataSet GetCompanyAccessRightsDataByCompany(int id)
        {
            var sqlQuery = new StringBuilder();
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                sqlQuery.Append("SELECT DISTINCT AccessCodeID,SiteID FROM VW_CompanyUserAccessCodes WHERE CompID=@CompId AND AccessCode NOT LIKE '" + DigibiebAccessCode.DigibiebAccessCodePrefix.EscapeSqlLikeWildcardCharacter() + "%' AND AccessCode NOT LIKE '" + DigibiebAccessCode.CollectionAccessCodePrefix.EscapeSqlLikeWildcardCharacter() + "%' ");
                objDb.AddParameter("@CompId", id);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the mapped access codes count.
        /// </summary>
        /// <param name="id">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns result set that contain access code count which is mapped with publishers
        /// </returns>
        public DataSet GetMappedAccessCodesCountByUser(int id, int companyId)
        {
            var query = new StringBuilder();
            query.Append("SELECT publisherid,NAME,Count(accesscodeid) AS AccessCount FROM ( ");
            query.Append("SELECT DISTINCT Isnull(publishers.id, 0) AS PublisherID,Isnull(publishers.NAME, '--') AS NAME,AccessCodes.AccessCodeID ");
            query.Append("FROM AccessCodes INNER JOIN VW_CompanyUserAccessCodes ON VW_CompanyUserAccessCodes.AccessCodeID = AccessCodes.AccessCodeID ");
            query.Append("LEFT OUTER JOIN PublicationTitles ON PublicationTitles.AccessCodeID = AccessCodes.AccessCodeID  ");
            query.Append("LEFT OUTER JOIN publishers ON publishers.id = PublicationTitles.PublisherID ");
            query.Append("WHERE VW_CompanyUserAccessCodes.userid =@UserID AND accesscodes.isfree =0 AND VW_CompanyUserAccessCodes.CompID=@CompID ) AS tab ");
            query.Append("GROUP BY PublisherID,Name ORDER BY Name ");
            using (var objDd = new DatabaseHelper(ConnectionString))
            {
                objDd.AddParameter("@UserID", id);
                objDd.AddParameter("@CompID", companyId);
                return objDd.ExecuteDataSet(query.ToString());
            }
        }

        /// <summary>
        /// Gets the mapped access codes count by company.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns result set that contain access code count which is mapped with publishers
        /// </returns>
        public DataSet GetMappedAccessCodesCountByCompany(int id)
        {
            var query = new StringBuilder();
            query.Append("SELECT PublisherID,Name,Count(AccessCodeID) AS AccessCount FROM  ");
            query.Append("(SELECT Distinct ISnull(Publishers.ID,0) AS PublisherID ,ISNULL( Publishers.Name,'--') AS Name,AccessCodes.AccessCodeID ");
            query.Append("FROM AccessCodes INNER JOIN CompanyAccess ON AccessCodes.AccessCodeID = CompanyAccess.AccessCodeID ");
            query.Append("LEFT OUTER JOIN PublicationTitles ON PublicationTitles.AccessCodeID = AccessCodes.AccessCodeID  ");
            query.Append("LEFT OUTER JOIN Publishers  ON Publishers.ID = PublicationTitles.PublisherID ");
            query.Append("WHERE CompanyAccess.CompID=@CompID AND CompanyAccess.isExcluded =0 AND AccessCodes.IsFree=0   ) AS tab ");
            query.Append("GROUP BY PublisherID,Name ORDER BY Name ; ");
            using (var objDd = new DatabaseHelper(ConnectionString))
            {
                objDd.AddParameter("@CompID", id);
                return objDd.ExecuteDataSet(query.ToString());
            }
        }

        /// <summary>
        /// Gets the access codes by company.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns result set contain access code details
        /// </returns>
        public DataSet GetAccessCodesByCompany(int id)
        {
            var query = new StringBuilder();
            query.Append(" SELECT A.AccessCodeID,IsAccessToAllUsers, CA.IsExcluded AS IsExcluded, CA.SiteID ");
            query.Append("FROM AccessCodes A INNER JOIN CompanyAccess CA ON A.AccessCodeID=CA.AccessCodeID AND CA.CompID=@CompID ");
            query.Append("WHERE A.IsFree=0 AND A.AccessCodeID NOT IN (SELECT AccessCodeID FROM AccessCodes WHERE AccessCode LIKE '" + DigibiebAccessCode.DigibiebAccessCodePrefix.EscapeSqlLikeWildcardCharacter() + "%' OR AccessCode LIKE '" + DigibiebAccessCode.CollectionAccessCodePrefix.EscapeSqlLikeWildcardCharacter() + "%') AND CA.SiteID IN (SELECT CompanySiteAccess.SiteID FROM CompanySiteAccess WHERE CompanySiteAccess.CompID=@CompID) ORDER BY A.AccessCodeID ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CompID", id);
                return objDb.ExecuteDataSet(query.ToString());
            }
        }

        /// <summary>
        /// Gets the access codes by user.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns result set contain access code details
        /// </returns>
        public DataSet GetAccessCodesByUser(int id, int companyId)
        {
            var query = new StringBuilder();
            query.Append("SELECT DISTINCT A.AccessCodeID, CASE WHEN ISNULL(UA.AccessCodeID,-1) =-1 THEN CAST(0 AS BIT) ELSE  CAST(1 AS BIT) END AS HasAccess,UA.SiteID  ");
            query.Append("FROM VW_CompanyUserAccessCodes UA RIGHT OUTER JOIN AccessCodes A ON UA.AccessCodeID=A.AccessCodeID AND UA.UserID=@UserID AND UA.CompID=@CompanyId ");
            query.Append("WHERE A.IsFree=0 ORDER BY A.AccessCodeID ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@UserID", id);
                objDb.AddParameter("@CompanyId", companyId);
                return objDb.ExecuteDataSet(query.ToString());
            }
        }

        /// <summary>
        /// Gets the access codes deviation by site.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns result set contain user deviation values
        /// </returns>
        public DataSet GetAccessCodesDeviationBySubSite(int id, int companyId)
        {
            var query = new StringBuilder();
            query.Append("SELECT PublicationTitles.Name AS PublicationTitle,Publishers.Name AS PublisherName,CompanyAccess.AccessCodeID,CompanyAccess.IsAccessToAllUsers,CompanyAccess.IsExcluded,CompanyAccess.CompID, ");
            query.Append("( SELECT COUNT(UserID) FROM UserAccess WHERE AccessCodeID = CompanyAccess.AccessCodeID AND SiteID = CompanyAccess.SiteID AND UserID IN ( SELECT UserID FROM AppUser WHERE CompID = CompanyAccess.CompID AND MarkDeleted = 'N' )) AS UserDeviationCount ");
            query.Append("FROM AccessCodes INNER JOIN CompanyAccess ON CompanyAccess.AccessCodeID = AccessCodes.AccessCodeID LEFT OUTER JOIN PublicationTitles ON PublicationTitles.AccessCodeID = CompanyAccess.AccessCodeID ");
            query.Append("LEFT OUTER JOIN Publishers ON Publishers.ID = PublicationTitles.PublisherID ");
            query.Append("WHERE AccessCodes.AccessCodeID NOT IN (SELECT AccessCodeID FROM AccessCodes WHERE AccessCode LIKE '" + DigibiebAccessCode.DigibiebAccessCodePrefix.EscapeSqlLikeWildcardCharacter() + "%' OR  AccessCode LIKE '" + DigibiebAccessCode.CollectionAccessCodePrefix.EscapeSqlLikeWildcardCharacter() + "%') AND AccessCodes.IsFree = 0 AND CompanyAccess.CompID = @CompanyId AND CompanyAccess.SiteID = @SiteID ORDER BY CompanyAccess.AccessCodeID;");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@SiteID", id);
                objDb.AddParameter("@CompanyId", companyId);
                return objDb.ExecuteDataSet(query.ToString());
            }
        }

        /// <summary>
        /// Gets the access code details.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns access code details.
        /// </returns>
        public ICollection<AccessCodesDTO> GetAccessCodeDetails(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.CompanyAccesses.GroupBy(x => new { x.CompID, x.AccessCodeID }).Where(x => x.Key.CompID == companyId && x.Any()).Select(g => new AccessCodesDTO
                {
                    CompID = g.Key.CompID,
                    AccessCodeID = g.Key.AccessCodeID,
                    Count = g.Count()
                }).ToList();
            }
        }

        /// <summary>
        /// Gets the company access data.
        /// </summary>
        /// <returns>
        /// Returns company access data.
        /// </returns>
        public ICollection<CompanyAccess> GetCompanyAccessData()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.CompanyAccesses.Select(x => x).ToList();
            }
        }

        /// <summary>
        /// Gets the access codes details for publisher contract.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="accessCodesIds">The access codes ids.</param>
        /// <returns>
        /// Returns access code details for publication contract
        /// </returns>
        public DataSet GetAccessCodesDetailsForPublisherContract(int companyId, int subSiteId, ICollection<int> accessCodesIds)
        {
            var query = new StringBuilder();
            query.Append("SELECT CompID,AccessCodeID,ISNULL(IsAccessToAllUsers,0) AS IsAccessToAllUsers FROM CompanyAccess WHERE CompID=@CompID AND SiteID=@SiteID AND IsExcluded=0  ");
            if (accessCodesIds != null && accessCodesIds.Count > 0)
            {
                query.Append("AND CompanyAccess.AccessCodeID IN (" + string.Join(",", accessCodesIds) + ") ");
            }
            query.Append("ORDER BY CompID; ");
            if (accessCodesIds != null && accessCodesIds.Count > 0)
            {
                query.Append("SELECT AccessCodeID FROM AccessCodes WHERE AccessCodeID IN (" + string.Join(",", accessCodesIds) + ") ");
            }
            using (var objDd = new DatabaseHelper(ConnectionString))
            {
                objDd.AddParameter("@CompID", companyId);
                objDd.AddParameter("@SiteID", subSiteId);
                return objDd.ExecuteDataSet(query.ToString());
            }
        }

        /// <summary>
        /// Updates the company access code.
        /// </summary>
        /// <param name="companyAccess">The company access.</param>
        public void UpdateCompanyAccessCode(ICollection<CompanyAccess> companyAccess)
        {
            if (companyAccess != null && companyAccess.Count > 0)
            {
                var sqlQuery = new StringBuilder();
                using (var objDb = new DatabaseHelper(ConnectionString))
                {
                    sqlQuery.Append("Update CompanyAccess Set IsAccessToAllUsers=@IsAccessToAllUsers, LastModified=GETDATE() Where CompID=@CompID AND SiteID=@SiteID AND AccessCodeID=@AccessCodeID");
                    foreach (var item in companyAccess)
                    {
                        objDb.AddParameter("@CompID", item.CompID);
                        objDb.AddParameter("@AccessCodeID", item.AccessCodeID);
                        objDb.AddParameter("@IsAccessToAllUsers", item.IsAccessToAllUsers);
                        objDb.AddParameter("@SiteID", item.SiteID);
                        objDb.ExecuteNonQuery(sqlQuery.ToString());
                    }
                }
            }
        }

        /// <summary>
        /// Gets the company access details.
        /// </summary>
        /// <param name="accessCodeId">The access code identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns company access details.
        /// </returns>
        public CompanyAccess GetCompanyAccessDetails(int accessCodeId, int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.CompanyAccesses.Where(c => c.AccessCodeID == accessCodeId && c.CompID == companyId).Select(c => c).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the recent inactive access codes.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Return access codes
        /// </returns>
        public DataSet GetRecentActiveAccessCodes(int? companyId)
        {
            var query = new StringBuilder();
            query.Append("SELECT Company.Name AS CompanyName, TMP.CompID, PTitle.Name AS Title, AccessCodes.AccessCode, TMP.AccessCodeID,TMP.SiteID, SiteInformation.Name AS SiteName,TMP.StartDate,TMP.EndDate, TMP.PubTitleStartDate, TMP.PubTitleEndDate FROM ( ");
            query.Append("SELECT CA.AccessCodeID,CA.CompID,CA.SiteID,PC.StartDate,PC.EndDate,IPTC.StartDate AS PubTitleStartDate, IPTC.EndDate AS PubTitleEndDate FROM PublisherContract AS PC INNER JOIN PublicationTitles AS PT ON PC.PublisherID = PT.PublisherID ");
            query.Append("INNER JOIN CompanyAccess CA ON CA.CompID=PC.CompID AND CA.AccessCodeID=PT.AccessCodeID AND CA.SiteID=PC.SiteID ");
            query.Append("LEFT OUTER JOIN PubTitleContract AS IPTC ON IPTC.AccessCodeID=PT.AccessCodeID AND IPTC.CompID=PC.CompID AND IPTC.SiteID=PC.SiteID  ");
            query.Append("WHERE ((PC.StartDate IS NOT NULL AND PC.StartDate > GETDATE()) OR (PC.EndDate IS NOT NULL AND PC.EndDate < CAST(CONVERT(VARCHAR(10), getdate(), 101) AS datetime))) AND (CA.IsInActive IS NULL OR CA.IsInActive=0) ");
            if (companyId.HasValue)
            {
                query.Append("AND PC.CompID=@CompID ");
            }
            query.Append("UNION ");
            query.Append("SELECT CA.AccessCodeID,CA.CompID,CA.SiteID,PC.StartDate,PC.EndDate,NULL AS PubTitleStartDate, NULL AS PubTitleEndDate   ");
            query.Append("FROM PubTitleContract AS PC INNER JOIN CompanyAccess CA ON CA.CompID=PC.CompID AND CA.AccessCodeID=PC.AccessCodeID AND CA.SiteID=PC.SiteID ");
            query.Append("WHERE ((PC.StartDate IS NOT NULL AND PC.StartDate > GETDATE()) OR (PC.EndDate IS NOT NULL AND PC.EndDate < CAST(CONVERT(VARCHAR(10), getdate(), 101) AS datetime))) AND (CA.IsInActive IS NULL OR CA.IsInActive=0) ");
            if (companyId.HasValue)
            {
                query.Append("AND PC.CompID=@CompID ");
            }
            query.Append(") AS TMP ");
            query.Append("INNER JOIN Company ON Company.CompID=TMP.CompID ");
            query.Append("INNER JOIN AccessCodes ON AccessCodes.AccessCodeID=TMP.AccessCodeID ");
            query.Append("INNER JOIN SiteInformation ON SiteInformation.ID = TMP.SiteID ");
            query.Append("LEFT OUTER JOIN PublicationTitles AS PTitle ON PTitle.AccessCodeID = TMP.AccessCodeID ");
            query.Append("WHERE AccessCodes.AccessCode NOT LIKE '" + DigibiebAccessCode.DigibiebAccessCodePrefix.EscapeSqlLikeWildcardCharacter() + "%' ");
            query.Append("ORDER BY Company.Name, PTitle.Name ");
            
            using (var objDd = new DatabaseHelper(ConnectionString))
            {
                if (companyId.HasValue)
                {
                    objDd.AddParameter("@CompID", companyId);
                }
                return objDd.ExecuteDataSet(query.ToString());
            }
        }

        /// <summary>
        /// Adds the specified company accesses.
        /// </summary>
        /// <param name="companyAccesses">The company accesses.</param>
        public void Add(ICollection<CompanyAccess> companyAccesses)
        {
            if (companyAccesses != null && companyAccesses.Count > 0)
            {
                var query = new StringBuilder();
                query.Append("INSERT INTO CompanyAccess(CompID,AccessCodeID,IsAccessToAllUsers,IsExcluded,SiteID) VALUES (@CompanyId,@AccessCodeId,@IsAccessToAllUsers,@IsExcluded,@SubSiteId)");
                using (var objDd = new DatabaseHelper(ConnectionString))
                {
                    foreach (var companyAccess in companyAccesses)
                    {
                        objDd.AddParameter("@CompanyId", companyAccess.CompID);
                        objDd.AddParameter("@AccessCodeId", companyAccess.AccessCodeID);
                        objDd.AddParameter("@IsAccessToAllUsers", companyAccess.IsAccessToAllUsers);
                        objDd.AddParameter("@IsExcluded", companyAccess.IsExcluded);
                        objDd.AddParameter("@SubSiteId", companyAccess.SiteID);
                        objDd.ExecuteNonQuery(query.ToString());
                    }
                }
            }
        }

        /// <summary>
        /// Deletes the specified company accesses.
        /// </summary>
        /// <param name="companyAccesses">The company accesses.</param>
        public void Delete(ICollection<CompanyAccess> companyAccesses)
        {
            if (companyAccesses != null && companyAccesses.Count > 0)
            {
                var query = new StringBuilder();
                query.Append("Delete From CompanyAccess Where CompID=@CompanyId And AccessCodeID=@AccessCodeId And SiteID=@SubSiteId");
                using (var objDd = new DatabaseHelper(ConnectionString))
                {
                    foreach (var companyAccess in companyAccesses)
                    {
                        objDd.AddParameter("@CompanyId", companyAccess.CompID);
                        objDd.AddParameter("@AccessCodeId", companyAccess.AccessCodeID);
                        objDd.AddParameter("@SubSiteId", companyAccess.SiteID);
                        objDd.ExecuteNonQuery(query.ToString());
                    }
                }
            }
        }

        /// <summary>
        /// Gets the digibieb access codes by company.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns result set contain digibieb access code details
        /// </returns>
        public DataSet GetDigibiebAccessCodesByCompany(int id)
        {
            var query = new StringBuilder();
            query.Append("SELECT A.AccessCodeID,CA.SiteID,A.AccessCode,CA.IsExcluded ");
            query.Append("FROM AccessCodes A INNER JOIN CompanyAccess CA ON A.AccessCodeID=CA.AccessCodeID AND CA.CompID=@CompID ");
            query.Append("WHERE A.IsFree=0 AND A.AccessCode LIKE '" + DigibiebAccessCode.DigibiebAccessCodePrefix.EscapeSqlLikeWildcardCharacter() + "%' AND CA.SiteID IN (SELECT CompanySiteAccess.SiteID FROM CompanySiteAccess WHERE CompanySiteAccess.CompID=@CompID) ORDER BY A.AccessCodeID ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CompID", id);
                return objDb.ExecuteDataSet(query.ToString());
            }
        }

        /// <summary>
        /// Gets the digibieb access codes by sub site.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns assigned digibieb access codes based on subsiteId and companyId
        /// </returns>
        public ICollection<AccessCodesDTO> GetAssignedDigibiebAccessCodesBySubSite(int id, int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AccessCodes.Join(ctx.CompanyAccesses, access => access.AccessCodeID, comp => comp.AccessCodeID, (access, comp) => new { accessCode = access, compAccess = comp })
                    .Where(x => !x.accessCode.IsFree && x.accessCode.AccessCode1.StartsWith(DigibiebAccessCode.DigibiebAccessCodePrefix) && x.compAccess.CompID.Equals(companyId) && x.compAccess.SiteID.Equals(id))
                    .Select(x => new AccessCodesDTO
                    {
                        AccessCode1 = x.accessCode.AccessCode1,
                        AccessCodeID = x.accessCode.AccessCodeID,
                        CompID = x.accessCode.CompID,
                        IsExclude = x.compAccess.IsExcluded
                    }).ToList();
            }
        }

        /// <summary>
        /// Gets all assigned digibieb access codes by company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns assigned digibieb access codes based on companyId
        /// </returns>
        public ICollection<Entity.AccessCode> GetAssignedDigibiebAccessCodesByCompany(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AccessCodes.Join(ctx.CompanyAccesses, access => access.AccessCodeID, comp => comp.AccessCodeID, (access, comp) => new { accessCode = access, compAccess = comp })
                    .Where(x => !x.accessCode.IsFree && x.accessCode.AccessCode1.StartsWith(DigibiebAccessCode.DigibiebAccessCodePrefix) && x.compAccess.CompID.Equals(companyId) && x.compAccess.IsExcluded.Equals(false))
                    .Select(x => x.accessCode).Distinct().ToList();
            }
        }

        /// <summary>
        /// Gets the assigned library book access codes by company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns>
        /// Return assigned library book access codes
        /// </returns>
        public ICollection<string> GetAssignedLibraryBookAccessCodesByCompany(int companyId, int siteId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AccessCodes.Join(ctx.CompanyAccesses, access => access.AccessCodeID, comp => comp.AccessCodeID, (access, comp) => new { accessCode = access, compAccess = comp })
                    .Where(x => x.compAccess.SiteID == siteId && !x.accessCode.IsFree && x.accessCode.AccessCode1.StartsWith(DigibiebAccessCode.DigibiebAccessCodePrefix) && x.compAccess.CompID.Equals(companyId))
                    .Select(x => x.accessCode.AccessCode1).Distinct().ToList();
            }
        }

        /// <summary>
        /// Gets all assigned library book access codes.
        /// </summary>
        /// <returns>
        /// Returns all assigned library access codes
        /// </returns>
        public ICollection<AccessCodesDTO> GetAllAssignedLibraryBookAccessCodes()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var result = (from ac in ctx.AccessCodes
                              join ca in ctx.CompanyAccesses on ac.AccessCodeID equals ca.AccessCodeID
                              join c in ctx.Companies on ca.CompID equals c.CompID
                              where !ac.IsFree && ac.AccessCode1.StartsWith(DigibiebAccessCode.DigibiebAccessCodePrefix)
                              select new AccessCodesDTO { AccessCode1 = ac.AccessCode1, CompanyName = c.Name }).Distinct().OrderBy(x => x.CompanyName);
                return result.ToList();
            }
        }

        /// <summary>
        /// Gets the library book sub site access.
        /// </summary>
        /// <param name="accessCodeId">The access code identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns of sub-sites access
        /// </returns>
        public ICollection<int> GetLibraryBookSubSiteAccess(int accessCodeId, int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AccessCodes.Join(ctx.CompanyAccesses, access => access.AccessCodeID, comp => comp.AccessCodeID, (access, comp) => new { accessCode = access, compAccess = comp })
                    .Where(x => !x.accessCode.IsFree && x.accessCode.AccessCode1.StartsWith(DigibiebAccessCode.DigibiebAccessCodePrefix) && x.compAccess.CompID.Equals(companyId) && x.compAccess.AccessCodeID.Equals(accessCodeId))
                    .Select(x => x.compAccess.SiteID).Distinct().ToList();
            }
        }

        /// <summary>
        /// Gets the library book accesses of company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns library book accesses
        /// </returns>
        public ICollection<AccessCodesDTO> GetLibraryBookAccesses(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return (from ac in ctx.AccessCodes
                        join ca in ctx.CompanyAccesses on ac.AccessCodeID equals ca.AccessCodeID
                        join c in ctx.Companies on ca.CompID equals c.CompID
                        where !ac.IsFree && !ca.IsExcluded && ac.AccessCode1.StartsWith(DigibiebAccessCode.DigibiebAccessCodePrefix) && ca.CompID.Equals(companyId)
                        select new AccessCodesDTO { AccessCode1 = ac.AccessCode1, CompanyName = c.Name, CompID = ca.CompID }).Distinct().ToList();
            }
        }

        /// <summary>
        /// Gets the library book allotted companies.
        /// </summary>
        /// <returns>
        /// Returns all allotted companies Id.
        /// </returns>
        public ICollection<int> GetLibraryBookAllottedCompanyIds()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return (from ac in ctx.AccessCodes
                        join ca in ctx.CompanyAccesses on ac.AccessCodeID equals ca.AccessCodeID
                        join c in ctx.Companies on ca.CompID equals c.CompID
                        where !ac.IsFree && !ca.IsExcluded && ac.AccessCode1.StartsWith(DigibiebAccessCode.DigibiebAccessCodePrefix)
                        select ca.CompID).Distinct().ToList();
            }
        }

        /// <summary>
        /// Gets the company accesses.
        /// </summary>
        /// <param name="publisherIds">The publisher ids.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Return company accesses based on publisher and company.
        /// </returns>
        public ICollection<CompanyAccessDTO> GetCompanyAccesses(ICollection<int> publisherIds, int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.CompanyAccesses
                    .Join(ctx.PublicationTitles, companyAccess => companyAccess.AccessCodeID, publicationTitle => publicationTitle.AccessCodeID, (companyAccess, publicationTitle) => new { CompanyAccess = companyAccess, PublicationTitle = publicationTitle })
                    .Join(ctx.Publishers, publicationTitleCompanyAccess => publicationTitleCompanyAccess.PublicationTitle.PublisherID, publishers => publishers.ID, (publicationTitleCompanyAccess, publishers) => new { Publishers = publishers, PublicationTitleCompanyAccess = publicationTitleCompanyAccess })
                    .Where(x => x.PublicationTitleCompanyAccess.CompanyAccess.CompID == companyId && publisherIds.Contains(x.Publishers.ID))
                    .Select(x => new CompanyAccessDTO
                    {
                        AccessCodeID = x.PublicationTitleCompanyAccess.CompanyAccess.AccessCodeID,
                        IsExcluded = x.PublicationTitleCompanyAccess.CompanyAccess.IsExcluded,
                        SiteID = x.PublicationTitleCompanyAccess.CompanyAccess.SiteID
                    }).Distinct().ToList();
            }
        }

        /// <summary>
        /// Gets the company access.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="accessCodeId">The access code identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns>
        /// Return company access
        /// </returns>
        public CompanyAccess GetCompanyAccess(int companyId, int accessCodeId, int siteId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.CompanyAccesses.FirstOrDefault(x => x.CompID == companyId && x.AccessCodeID == accessCodeId && x.SiteID == siteId);
            }
        }

        /// <summary>
        /// Gets the recently added access codes by company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="lastCheckDate">The last check date.</param>
        /// <returns>
        /// Returns recently added access codes
        /// </returns>
        public ICollection<string> GetRecentlyAddedAccessCodesByCompany(int companyId, int subSiteId, DateTime lastCheckDate)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AccessCodes.Join(ctx.CompanyAccesses, access => access.AccessCodeID, comp => comp.AccessCodeID, (access, comp) => new { accessCode = access, compAccess = comp })
                    .Where(x => !x.accessCode.IsFree && x.compAccess.CompID.Equals(companyId) && x.compAccess.DateAdded > lastCheckDate && x.compAccess.SiteID.Equals(subSiteId))
                    .Select(x => x.accessCode.AccessCode1).Distinct().ToList();
            }
        }

        /// <summary>
        /// Gets the access codes by company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns company access code
        /// </returns>
        public ICollection<AccessCodesDTO> GetLibraryBookAccessCodesByCompany(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AccessCodes.Join(ctx.CompanyAccesses, access => access.AccessCodeID, comp => comp.AccessCodeID, (access, comp) => new { accessCode = access, compAccess = comp })
                    .Where(x => !x.accessCode.IsFree && x.accessCode.AccessCode1.StartsWith(DigibiebAccessCode.DigibiebAccessCodePrefix) && x.compAccess.CompID.Equals(companyId) && !x.compAccess.IsExcluded).Select(x => new AccessCodesDTO
                    {
                        AccessCodeID = x.compAccess.AccessCodeID,
                        SiteId = x.compAccess.SiteID,
                        AccessCode1 = x.accessCode.AccessCode1
                    }).OrderBy(x => x.AccessCode1).ToList();
            }
        }

        /// <summary>
        /// Gets the assign library book company ids.
        /// </summary>
        /// <param name="accessCode">The access code.</param>
        /// <returns>
        /// Returns all allotted companies Id.
        /// </returns>
        public ICollection<CompanyAccessDTO> GetAssignLibraryBookCompanyIds(string accessCode)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AccessCodes.Join(ctx.CompanyAccesses, access => access.AccessCodeID, comp => comp.AccessCodeID, (access, comp) => new { accessCode = access, compAccess = comp })
                    .Where(x => !x.accessCode.IsFree && x.accessCode.AccessCode1.StartsWith(DigibiebAccessCode.DigibiebAccessCodePrefix) && x.accessCode.AccessCode1.Equals(accessCode)).Select(x => new CompanyAccessDTO()
                    {
                        AccessCodeID = x.compAccess.AccessCodeID,
                        CompID = x.compAccess.CompID
                    }).ToList();
            }
        }

        #endregion
    }
}
