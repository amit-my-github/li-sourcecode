using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;

namespace LI.Data.Repository.AccessCode
{
    /// <summary>
    /// Access code repository class.
    /// </summary>
    public class AccessCodeRepository : RepositoryBase, IAccessCodeRepository
    {
        #region Methods

        /// <summary>
        /// Gets the access codes.
        /// </summary>
        /// <returns>
        /// Returns list of access codes.
        /// </returns>
        public ICollection<AccessCodesDTO> GetAccessCodes()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AccessCodes.Where(a => !a.IsFree).OrderBy(a => a.AccessCode1).Select(a => new AccessCodesDTO
                {
                    AccessCode1 = a.AccessCode1,
                    AccessCodeID = a.AccessCodeID
                }).ToList();
            }
        }

        /// <summary>
        /// Gets the access codes.
        /// </summary>
        /// <param name="accessCodes">The access codes.</param>
        /// <returns>
        /// Returns access codes.
        /// </returns>
        public ICollection<AccessCodesDTO> GetAccessCodes(ICollection<string> accessCodes)
        {
            var accessCodeList = new List<AccessCodesDTO>();
            if (accessCodes != null && accessCodes.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    accessCodeList = ctx.AccessCodes.Where(x => accessCodes.Contains(x.AccessCode1)).Select(a => new AccessCodesDTO { AccessCode1 = a.AccessCode1, AccessCodeID = a.AccessCodeID }).ToList();
                }
            }
            return accessCodeList;
        }

        /// <summary>
        /// Gets the company access codes.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns access codes
        /// </returns>
        public ICollection<string> GetCompanyAccessCodes(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AccessCodes.Where(a => a.CompID == companyId).Select(a => a.AccessCode1).ToList();
            }
        }

        /// <summary>
        /// Gets the free access code with sub site.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns free access code with sub site
        /// </returns>
        public DataSet GetFreeAccessCodeWithSubSite(int companyId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT DISTINCT A.AccessCode, SI.Code FROM AccessCodes AS A INNER JOIN PublicationTitles AS PT ON A.AccessCodeID=PT.AccessCodeID ");
            sqlQuery.Append("INNER JOIN PublicSourcesAccess AS PSA ON PT.ID=PSA.PubTitleID INNER JOIN SiteInformation AS SI ON SI.ID = PSA.SiteID ");
            sqlQuery.Append("INNER JOIN PublicSourcesLanguageAccess AS PSLA ON PT.ID=PSLA.PublicationTitleId ");
            sqlQuery.Append("WHERE A.IsFree=1 AND PSLA.LanguageId IN (SELECT LanguageId FROM CompanyLanguageAccess WHERE CompanyId=@CompanyId)");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CompanyId", companyId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the free access codes.
        /// </summary>
        /// <returns>
        /// Returns free access codes
        /// </returns>
        public ICollection<string> GetFreeAccessCodes()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AccessCodes.Where(a => a.IsFree).Select(a => a.AccessCode1).ToList();
            }
        }

        /// <summary>
        /// Gets all access code.
        /// </summary>
        /// <returns>
        /// Returns all access code.
        /// </returns>
        public DataSet GetAllAccessCode()
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT AccessCode FROM AccessCodes");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the access codes count.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns result set that contain access code count
        /// </returns>
        public DataSet GetAccessCodesCount(int companyId)
        {
            var query = new StringBuilder();
            query.Append("SELECT  Distinct IsNull(Publishers.ID,0) AS PublisherID ,ISNULL( Publishers.Name,'--') AS Name, Count(Distinct AccessCodes.AccessCodeID) AS AccessCount ");
            query.Append("FROM AccessCodes LEFT OUTER JOIN PublicationTitles ON PublicationTitles.AccessCodeID = AccessCodes.AccessCodeID ");
            query.Append("LEFT OUTER JOIN Publishers ON Publishers.ID = PublicationTitles.PublisherID ");
            query.Append("WHERE AccessCodes.AccessCodeID NOT IN (SELECT AccessCodeID FROM AccessCodes WHERE AccessCode LIKE '" + DigibiebAccessCode.DigibiebAccessCodePrefix.EscapeSqlLikeWildcardCharacter() + "%' OR AccessCode LIKE '" + DigibiebAccessCode.CollectionAccessCodePrefix.EscapeSqlLikeWildcardCharacter() + "%') AND AccessCodes.IsFree=0 AND ( AccessCodes.compid IS NULL OR AccessCodes.CompID = @CompID ) AND ( IsHiddenOnAccessRights IS NULL OR IsHiddenOnAccessRights=0 ) ");
            query.Append("GROUP BY Publishers.ID,Publishers.Name ORDER BY Name ; ");
            using (var objDd = new DatabaseHelper(ConnectionString))
            {
                objDd.AddParameter("@CompID", companyId);
                return objDd.ExecuteDataSet(query.ToString());
            }
        }

        /// <summary>
        /// Gets the access codes by publisher.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns access code information based on publisher id
        /// </returns>
        public DataSet GetAccessCodesByPublisher(int? id, int companyId, string searchText)
        {
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var query = new StringBuilder();
                query.Append("SELECT PublicationTitles.Name,Displaycode,IsNull(PublicationTitles.Status,'Y') As Status,PubSpecFeatures AS Description,AccessCodes.AccessCodeID,AccessCodes.AccessCode ");
                query.Append("FROM AccessCodes LEFT OUTER JOIN PublicationTitles ");
                query.Append("ON AccessCodes.AccessCodeID =PublicationTitles.AccessCodeID LEFT OUTER JOIN Publishers on ");
                query.Append("PublicationTitles.PublisherID =Publishers.ID  ");
                query.Append("WHERE AccessCodes.IsFree=0  AND AccessCodes.AccessCodeID NOT IN (SELECT AccessCodeID FROM AccessCodes WHERE AccessCode LIKE '" + DigibiebAccessCode.DigibiebAccessCodePrefix.EscapeSqlLikeWildcardCharacter() + "%' OR AccessCode LIKE '" + DigibiebAccessCode.CollectionAccessCodePrefix.EscapeSqlLikeWildcardCharacter() + "%') AND (AccessCodes.CompID IS NULL OR AccessCodes.CompID=@CompID) AND ( IsHiddenOnAccessRights IS NULL OR IsHiddenOnAccessRights=0 ) ");
                query.Append(id.HasValue ? "AND PublicationTitles.PublisherID = @PublisherId " : " AND PublicationTitles.PublisherID IS NULL ");
                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    query.Append("AND (PublicationTitles.Name LIKE @SearchText OR PublicationTitles.Displaycode LIKE @SearchText OR AccessCodes.AccessCode LIKE @SearchText) ");
                    objDb.AddParameter("@SearchText", string.Format(CultureInfo.InvariantCulture, "%{0}%", searchText.Trim().EscapeSqlLikeWildcardCharacter()));
                }
                query.Append("ORDER BY PublicationTitles.Displaycode,PublicationTitles.Name  ");
                objDb.AddParameter("@CompID", companyId);
                if (id.HasValue)
                {
                    objDb.AddParameter("@PublisherId", id);
                }
                return objDb.ExecuteDataSet(query.ToString());
            }
        }

        /// <summary>
        /// Gets the access codes by publisher.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="searchText">The search text.</param>
        /// <param name="accessCodes">The access code ids.</param>
        /// <returns>
        /// Returns access code information based on publisher id
        /// </returns>
        public DataSet GetAccessCodesByPublisher(int? id, int companyId, string searchText, ICollection<int> accessCodes)
        {
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var query = new StringBuilder();
                query.Append("SELECT PublicationTitles.Name,Displaycode,IsNull(PublicationTitles.Status,'Y') As Status,PubSpecFeatures AS Description,AccessCodes.AccessCodeID,AccessCodes.AccessCode ");
                query.Append("FROM PublicationTitles RIGHT OUTER JOIN AccessCodes ON PublicationTitles.AccessCodeID=AccessCodes.AccessCodeID INNER JOIN VW_CompanyUserAccessCodes UA ON UA.AccessCodeID = AccessCodes.AccessCodeID ");
                query.Append("WHERE AccessCodes.IsFree=0 AND UA.CompID=@CompID and UA.UserID IS NULL AND UA.SiteID IN (SELECT SiteID FROM CompanySiteAccess WHERE CompID=@CompID) AND AccessCodes.AccessCode NOT LIKE '" + DigibiebAccessCode.DigibiebAccessCodePrefix.EscapeSqlLikeWildcardCharacter() + "%' AND AccessCodes.AccessCode NOT LIKE '" + DigibiebAccessCode.CollectionAccessCodePrefix.EscapeSqlLikeWildcardCharacter() + "%' ");
                query.Append(id.HasValue ? "AND PublicationTitles.PublisherID = @PublisherId " : "AND PublicationTitles.PublisherID IS NULL ");
                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    query.Append("AND (PublicationTitles.Name LIKE @SearchText OR PublicationTitles.Displaycode LIKE @SearchText OR AccessCodes.AccessCode LIKE @SearchText) ");
                    objDb.AddParameter("@SearchText", string.Format(CultureInfo.InvariantCulture, "%{0}%", searchText.Trim().EscapeSqlLikeWildcardCharacter()));
                }
                if (accessCodes.HasItem())
                {
                    var codes = string.Join(",", accessCodes.Select(x => x));
                    query.Append("UNION ALL ");
                    query.Append("SELECT PublicationTitles.Name,Displaycode,ISNULL(PublicationTitles.Status, 'Y') AS Status,PubSpecFeatures as Description,AccessCodes.AccessCodeID,AccessCodes.AccessCode ");
                    query.Append("FROM PublicationTitles RIGHT OUTER JOIN AccessCodes ON PublicationTitles.AccessCodeID=AccessCodes.AccessCodeID  ");
                    query.Append("WHERE AccessCodes.IsFree=0 AND AccessCodes.AccessCodeID IN (" + codes + ") AND AccessCodes.AccessCode NOT LIKE '" + DigibiebAccessCode.DigibiebAccessCodePrefix.EscapeSqlLikeWildcardCharacter() + "%' AND AccessCodes.AccessCode NOT LIKE '" + DigibiebAccessCode.CollectionAccessCodePrefix.EscapeSqlLikeWildcardCharacter() + "%' ");
                    query.Append(id.HasValue ? "AND PublicationTitles.PublisherID = @PublisherId " : "AND PublicationTitles.PublisherID IS NULL ");
                }
                query.Append("ORDER BY PublicationTitles.Displaycode,PublicationTitles.Name  ");
                objDb.AddParameter("@CompID", companyId);
                if (id.HasValue)
                {
                    objDb.AddParameter("@PublisherId", id);
                }
                return objDb.ExecuteDataSet(query.ToString());
            }
        }

        /// <summary>
        /// Gets all access code.
        /// </summary>
        /// <param name="accessCodeIds">The access code ids.</param>
        /// <returns>
        /// Returns result set contain access code
        /// </returns>
        public DataSet GetAccessCode(ICollection<int> accessCodeIds)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT AccessCode FROM AccessCodes WHERE AccessCodeID IN (" + accessCodeIds.ToSeparateString(",") + ") ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets all library access codes.
        /// </summary>
        /// <param name="accessCode">The access code.</param>
        /// <returns>
        /// Returns accessCode based on isbn number.
        /// </returns>
        /// Returns accessCode based on isbn number.
        public string GetAccessCode(string accessCode)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AccessCodes.Where(a => !a.IsFree && a.AccessCode1 == accessCode).Select(x => x.AccessCode1).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the access code ids.
        /// </summary>
        /// <param name="accessCodes">The access codes.</param>
        /// <returns>
        /// Returns result set contain access code
        /// </returns>
        public DataSet GetAccessCodeIds(ICollection<string> accessCodes)
        {
            var sqlQuery = new StringBuilder();
            var codes = string.Join(",", accessCodes.Select(x => "'" + x.ToSafeSqlString() + "'"));
            sqlQuery.Append("SELECT AccessCodeID FROM AccessCodes WHERE AccessCode IN (" + codes + ")  ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the company access code data.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns company access code data
        /// </returns>
        public ICollection<AccessCodesDTO> GetCompanyAccessCodeData(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AccessCodes.Where(a => a.CompID == companyId).Select(a => new AccessCodesDTO { AccessCodeID = a.AccessCodeID, AccessCode1 = a.AccessCode1 }).ToList();
            }
        }

        /// <summary>
        /// Gets the access code details.
        /// </summary>
        /// <param name="filterOption">The filter option.</param>
        /// <param name="filterText">The filter text.</param>
        /// <returns>
        /// Returns access code details
        /// </returns>
        public DataSet GetAccessCodeDetails(string filterOption, string filterText)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT AC.AccessCode,PT.Name AS Title,PB.Name AS PublisherName,AC.AccessCodeId,PB.Id AS PublisherId,PT.DisplayCode ");
            sqlQuery.Append("FROM Accesscodes AC ");
            sqlQuery.Append("LEFT OUTER JOIN PublicationTitles PT ON AC.AccessCodeId = PT.AccessCodeId ");
            sqlQuery.Append("LEFT OUTER JOIN Publishers PB ON PT.PublisherId = PB.Id ");
            sqlQuery.Append("WHERE AC.IsFree = 0 AND  AC.AccessCodeID NOT IN ( SELECT AccessCodeID FROM AccessCodes WHERE  AccessCode LIKE '" + DigibiebAccessCode.DigibiebAccessCodePrefix.EscapeSqlLikeWildcardCharacter() + "%' ) ");
            return AccessCodeDetails(filterOption, filterText, sqlQuery);
        }

        /// <summary>
        /// Gets the access code sub site mapping data.
        /// </summary>
        /// <param name="filterOption">The filter option.</param>
        /// <param name="filterText">The filter text.</param>
        /// <returns>
        /// Returns access code sub-site mapping data.
        /// </returns>
        public DataSet GetAccessCodeSubSiteMappingData(string filterOption, string filterText)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT DISTINCT AC.AccessCodeId AccessCodeId,SAM.SiteId ");
            sqlQuery.Append("FROM AccessCodes AC ");
            sqlQuery.Append("INNER JOIN SiteAccessCodeMapping SAM ON AC.AccessCodeId = SAM.AccessCodeId ");
            sqlQuery.Append("LEFT OUTER JOIN PublicationTitles PT ON AC.AccessCodeId = PT.AccessCodeId ");
            sqlQuery.Append("LEFT OUTER JOIN Publishers PB ON PT.PublisherId = PB.Id ");
            return AccessCodeDetails(filterOption, filterText, sqlQuery);
        }

        /// <summary>
        /// Gets the access code for automatic complete.
        /// </summary>
        /// <param name="prefix">The prefix.</param>
        /// <returns>
        /// Returns access code list.
        /// </returns>
        public ICollection<string> GetAccessCodeForAutoComplete(string prefix)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var publicationTitlesData = ctx.AccessCodes.Where(item => !item.IsFree).Select(x => x.AccessCode1).ToList();
                if (!string.IsNullOrWhiteSpace(prefix))
                {
                    publicationTitlesData = publicationTitlesData.Where(c => c.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)).ToList();
                }
                return publicationTitlesData.Distinct().OrderBy(o => o).ToList();
            }
        }

        /// <summary>
        /// Accesses the code details.
        /// </summary>
        /// <param name="filterOption">The filter option.</param>
        /// <param name="filterText">The filter text.</param>
        /// <param name="sqlQuery">The SQL query.</param>
        /// <returns>
        /// Returns access code details.
        /// </returns>
        private DataSet AccessCodeDetails(string filterOption, string filterText, StringBuilder sqlQuery)
        {
            if (!string.IsNullOrWhiteSpace(filterText))
            {
                if (string.Equals(filterOption, AccessCodeSubSiteMappingFilterOptions.Publisher, StringComparison.OrdinalIgnoreCase))
                {
                    sqlQuery.Append("AND PB.Name=@WhereClause ");
                }
                if (string.Equals(filterOption, AccessCodeSubSiteMappingFilterOptions.Title, StringComparison.OrdinalIgnoreCase))
                {
                    sqlQuery.Append("AND PT.DisplayCode=@WhereClause ");
                }
                if (string.Equals(filterOption, AccessCodeSubSiteMappingFilterOptions.AccessCode, StringComparison.OrdinalIgnoreCase))
                {
                    sqlQuery.Append("AND AC.AccessCode=@WhereClause ");
                }
            }
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                if (!string.IsNullOrWhiteSpace(filterText))
                {
                    objDb.AddParameter("@WhereClause", filterText);
                }
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets all digibieb access code.
        /// </summary>
        /// <returns>
        /// Returns all digibieb access codes
        /// </returns>
        public ICollection<AccessCodesDTO> GetDigibiebAccessCodes()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AccessCodes.Where(a => !a.IsFree && a.AccessCode1.StartsWith(DigibiebAccessCode.DigibiebAccessCodePrefix)).OrderBy(a => a.AccessCode1).Select(a => new AccessCodesDTO { AccessCode1 = a.AccessCode1, AccessCodeID = a.AccessCodeID }).ToList();
            }
        }

        /// <summary>
        /// Gets the digibieb access codes.
        /// </summary>
        /// <param name="libraryBookAccessCodes">The library book access codes.</param>
        /// <returns>
        /// Returns library book access codes
        /// </returns>
        public ICollection<Entity.AccessCode> GetDigibiebAccessCodes(IList<string> libraryBookAccessCodes)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AccessCodes.Where(x => !x.IsFree && x.AccessCode1.StartsWith(DigibiebAccessCode.DigibiebAccessCodePrefix) && libraryBookAccessCodes.Contains(x.AccessCode1)).Select(x => x).Distinct().ToList();
            }
        }

        /// <summary>
        /// Gets the access codes by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the access codes.
        /// </returns>
        public DataSet GetAccessCodesByCompanyId(int companyId)
        {
            var query = new StringBuilder();

            query.Append("SELECT DISTINCT AccessCode,AccessCodeID FROM AccessCodes WHERE AccessCode LIKE '" + DigibiebAccessCode.DigibiebAccessCodePrefix.EscapeSqlLikeWildcardCharacter() + "%' AND IsFree=0 ");
            query.Append("AND AccessCodeID NOT IN (SELECT DISTINCT AccessCodeID FROM CompanyAccess WHERE CompID = @CompanyId)");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CompanyId", companyId);
                return objDb.ExecuteDataSet(query.ToString());
            }
        }


        /// <summary>
        /// Gets all library access code.
        /// </summary>
        /// <returns>
        /// Returns all library access codes
        /// </returns>
        public ICollection<string> GetAllLibraryAccessCodes()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AccessCodes.Where(a => !a.IsFree && a.AccessCode1.StartsWith(DigibiebAccessCode.DigibiebAccessCodePrefix)).OrderBy(x => x.AccessCode1).Select(x => x.AccessCode1).ToList();
            }
        }

        /// <summary>
        /// Gets the access codes details.
        /// </summary>
        /// <param name="accessCodes">The access codes.</param>
        /// <returns>Return access codes associated publication information</returns>
        public DataSet GetAccessCodesDetails(ICollection<string> accessCodes)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT AC.AccessCodeId, AC.AccessCode, PT.Name AS Title, PB.Name AS PublisherName ");
            sqlQuery.Append("FROM Accesscodes AC ");
            sqlQuery.Append("LEFT JOIN PublicationTitles PT ON AC.AccessCodeId = PT.AccessCodeId ");
            sqlQuery.Append("LEFT JOIN Publishers PB ON PT.PublisherId = PB.Id ");
            sqlQuery.Append("WHERE AC.AccessCode IN ({0})");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var ids = objDb.AddParameters("a", accessCodes.ToList(), DbType.AnsiString);
                return objDb.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, sqlQuery.ToString(), ids));
            }
        }

        /// <summary>
        /// Gets the access codes details.
        /// </summary>
        /// <param name="accessCodes">The access codes.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        public DataSet GetAccessCodesDetails(ICollection<int> accessCodes)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT AccessCodeId, AccessCode ");
            sqlQuery.Append("FROM AccessCodes ");
            sqlQuery.Append("WHERE AccessCodeID IN ({0})");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var ids = objDb.AddParameters("a", (List<int>)accessCodes);
                return objDb.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, sqlQuery.ToString(), ids));
            }
        }

        #endregion
    }
}
