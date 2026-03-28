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

namespace LI.Data.Repository.Content
{
    /// <summary>
    /// News repository class
    /// </summary>
    public class NewsRepository : RepositoryBase, INewsRepository
    {
        #region Properties

        /// <summary>
        /// Gets the get preference field.
        /// </summary>
        /// <value>
        /// The get preference field.
        /// </value>
        public static Dictionary<string, string> GetPreferenceField => new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            {NewsCategory.News, "SendInternalNewsEmailForNewsCategory"},
            {NewsCategory.Website, "SendInternalNewsEmailForWebsiteCategory"},
            {NewsCategory.Content, "SendInternalNewsEmailForContentCategory"},
            {NewsCategory.ReleaseInformation, "SendInternalNewsEmailForReleaseCategory"}

        };

        #endregion

        #region Methods

        /// <summary>
        /// Gets the news.
        /// </summary>
        /// <param name="startOffset">The start offset.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>Returns news data.</returns>
        public ICollection<NewsDTO> GetNews(int startOffset, int pageSize, int? subSiteId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {

                var query = ctx.News.GroupJoin(ctx.AppUsers,
                    n => n.CreatedBy,
                    u => u.UserID,
                    (n, u) =>
                        new { News = n, Users = u.DefaultIfEmpty() }).Where(item => item.News.CompID.Equals(null) && item.News.CreatedBy.Equals(null))
                    .SelectMany(a => a.Users.Select(b => new { a.News, Users = b }));

                query = subSiteId.HasValue ? query.Where(item => item.News.SiteID == subSiteId.Value) : query.Where(item => item.News.SiteID.Equals(null));
                return query.Select(item => new NewsDTO
                {
                    ID = item.News.ID,
                    Header = item.News.Header,
                    DateAdded = item.News.DateAdded,
                    CreatedByUserName = item.Users.FullName,
                    IsEnable = item.News.IsEnable,
                    ExpiryDays = item.News.ExpiryDays,
                    Category = item.News.Category
                }).OrderByDescending(c => c.ID).Skip(startOffset).Take(pageSize).ToList();
            }
        }

        /// <summary>
        /// Gets the company news.
        /// </summary>
        /// <param name="startOffset">The start offset.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns company news.
        /// </returns>
        public ICollection<NewsDTO> GetCompanyNews(int startOffset, int pageSize, int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return (from news in ctx.News
                        join user in ctx.AppUsers on news.CreatedBy equals user.UserID into userMap
                        from user in userMap.DefaultIfEmpty()
                        where news.CompID == companyId
                        select new NewsDTO
                        {
                            ID = news.ID,
                            Header = news.Header,
                            DateAdded = news.DateAdded,
                            CreatedByUserName = user.FullName,
                            IsEnable = news.IsEnable,
                            ExpiryDays = news.ExpiryDays,
                            Category = news.Category
                        }).OrderByDescending(c => c.ID).Skip(startOffset).Take(pageSize).ToList();
            }
        }

        /// <summary>
        /// Gets the total news.
        /// </summary>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns total
        /// </returns>
        public int GetTotalNews(int? subSiteId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var query = ctx.News.Where(item => item.CompID.Equals(null) && item.CreatedBy.Equals(null));
                query = subSiteId.HasValue ? query.Where(item => item.SiteID == subSiteId.Value) : query.Where(item => item.SiteID.Equals(null));
                return query.Count();
            }
        }

        /// <summary>
        /// Gets the total company news.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns company news total.
        /// </returns>
        public int GetTotalCompanyNews(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var query = ctx.News.Where(item => item.CompID == companyId);
                return query.Count();
            }
        }

        /// <summary>
        /// Deletes the specified identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns true if success; otherwise false.
        /// </returns>
        public bool Delete(int id)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var news = ctx.News.FirstOrDefault(c => c.ID == id);
                if (news != null)
                {
                    ctx.News.Remove(news);
                    ctx.SaveChanges();
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Gets the news by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns news by news id.
        /// </returns>
        public News GetNewsById(int id)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.News.FirstOrDefault(item => item.ID == id);
            }
        }

        /// <summary>
        /// Saves the specified news data.
        /// </summary>
        /// <param name="newsData">The news data.</param>
        public int Save(News newsData)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                int newsId = 0;
                if (newsData.ID > 0)
                {
                    var news = ctx.News.FirstOrDefault(m => m.ID == newsData.ID);
                    if (news != null)
                    {
                        news.Header = newsData.Header;
                        news.News1 = newsData.News1;
                        news.IsArchive = newsData.IsArchive;
                        news.IsEnable = newsData.IsEnable;
                        news.IsSendEmail = newsData.IsSendEmail;
                        news.SiteID = newsData.SiteID;
                        news.CompanyType = newsData.CompanyType;
                        news.ExpiryDays = newsData.ExpiryDays;
                        news.Category = newsData.Category;
                        news.IsUploadMethod = newsData.IsUploadMethod;
                        ctx.SaveChanges();
                        newsId = news.ID;
                    }
                }
                else
                {
                    ctx.News.AsNoTracking();
                    ctx.News.Add(newsData);
                    ctx.SaveChanges();
                    newsId = newsData.ID;
                }
                return newsId;
            }
        }

        /// <summary>
        /// Gets the user list for internal news email.
        /// </summary>
        /// <param name="newsData">The news data.</param>
        /// <param name="selectedRoles">The selected roles.</param>
        /// <param name="selectedAccessCodes">The selected access codes.</param>
        /// <param name="selectedCustomerSegments">The selected customer segments.</param>
        /// <param name="selectedLanguageCodes">The selected language codes.</param>
        /// Returns dataSet of user list for internal news email
        public DataSet GetUserListForInternalNewsEmail(News newsData, ICollection<string> selectedRoles, ICollection<int> selectedAccessCodes, ICollection<long> selectedCustomerSegments, ICollection<long> selectedLanguageCodes)
        {
            var dbParams = new Dictionary<string, object>();
            DataSet dsUserFinal;
            var sqlQuery = new StringBuilder();
            string fieldName;

            if (newsData.SiteID.HasValue)
            {
                sqlQuery.Append("select appuser.UserID,appuser.fullname, company.Name, UserPreferences.DefaultLanguage,(SELECT tbl.VerifiedEmail AS Email");
                sqlQuery.Append(" FROM (Select appuser.UserID ,appuser.CompID as CompanyID,appuser.MarkDeleted,");
                sqlQuery.Append(" case when IsNull((select UseAlternativeUserIdentification from CustomerSSODetail Where CustomerSSODetail.CompID=Company.CompID),0) = 1 ");
                sqlQuery.Append(" then case when IsNull(AppUser.IsEmailVerified,0)=1 then IsNull(AppUser.Email,'') else '' end ");
                sqlQuery.Append(" else IsNull(AppUser.Email,'')  end   as VerifiedEmail from AppUser ");
                sqlQuery.Append(" INNER JOIN Company On AppUser.CompID = Company.CompID) AS tbl where tbl.userid=appuser.userid) as email ");
            }
            else
            {
                sqlQuery.Append("select appuser.UserID,appuser.fullname,company.Name,(SELECT tbl.VerifiedEmail AS Email");
                sqlQuery.Append(" FROM (Select appuser.UserID ,appuser.CompID as CompanyID,appuser.MarkDeleted,");
                sqlQuery.Append(" case when IsNull((select UseAlternativeUserIdentification from CustomerSSODetail Where CustomerSSODetail.CompID=Company.CompID),0) = 1 ");
                sqlQuery.Append(" then case when IsNull(AppUser.IsEmailVerified,0)=1 then IsNull(AppUser.Email,'') else '' end ");
                sqlQuery.Append(" else IsNull(AppUser.Email,'')  end   as VerifiedEmail from AppUser ");
                sqlQuery.Append(" INNER JOIN Company On AppUser.CompID = Company.CompID) AS tbl where tbl.userid=appuser.userid) as email,");
                sqlQuery.Append(" (SELECT TOP 1 Code FROM CompanySiteAccess INNER JOIN SiteInformation ON CompanySiteAccess.SiteID=SiteInformation.ID ");
                sqlQuery.Append(" WHERE CompanySiteAccess.CompID = appuser.compID ORDER BY SiteInformation.Name)  AS sitename ");
            }

            sqlQuery.Append(" from appuser ");
            sqlQuery.Append(" Inner join company on appuser.compid=company.compid ");
            sqlQuery.Append(" Left outer join UserPreferences on appuser.userid= UserPreferences.userid ");
            sqlQuery.Append(" where appuser.MarkDeleted=@MarkDeleted  and company.MarkDeleted=@MarkDeleted and company.NotifyInternalNews=@NotifyInternalNews and appuser.userid not in ");
            sqlQuery.Append(" (select userid from appuser where cast(convert(varchar,getdate(),101) as datetime) >  cast(convert(varchar,appuser.EndDate,101) as datetime) ");
            sqlQuery.Append(" OR cast(convert(varchar,appuser.StartDate,101) as datetime) > cast(convert(varchar,getdate(),101) as datetime) OR (Status IN ('" + UserStatusCode.Unconfirmed + "','" + UserStatusCode.Released + "') AND CurrentLogIn IS NULL) OR Status='" + UserStatusCode.Deactivated + "') ");
            sqlQuery.Append(" and appuser.compid not in (select compid from company where cast(convert(varchar,getdate(),101) as datetime) >  cast(convert(varchar,company.Contract_End,101) as datetime)");
            sqlQuery.Append(" OR cast(convert(varchar,company.Contract_Start,101) as datetime) > cast(convert(varchar,getdate(),101) as datetime)) ");

            if (selectedAccessCodes != null && selectedAccessCodes.Count > 0)
            {
                sqlQuery.Append(" and appuser.userid in (Select DISTINCT UserID from VW_AccessRightsWithContract Where AccessCodeID IN (" + string.Join(",", selectedAccessCodes.Select(x => x)) + ") AND UserID IS NOT NULL)");
            }
            if (GetPreferenceField.TryGetValue(newsData.Category, out fieldName))
            {
                sqlQuery.Append(" and Appuser.UserID in (Select UserID from UserPreferences Where " + fieldName + "=1 )");
            }
            if (selectedRoles != null && selectedRoles.Count > 0)
            {
                sqlQuery.Append(" AND AppUser.UserId IN (SELECT UserId FROM AppUserRole WHERE Authority IN(" + string.Join(",", selectedRoles.Select(x => "'" + x.ToSafeSqlString() + "'")) + "))");
            }
            if (selectedCustomerSegments.HasItem()) 
            {
                sqlQuery.Append(" AND AppUser.UserID IN (SELECT UserID FROM AppUser WHERE CompID IN (SELECT CompID FROM Company WHERE CustomerSegmentId IN(" + string.Join(",", selectedCustomerSegments.Select(x => x)) + "))) ");
            }
            if (selectedLanguageCodes.HasItem())
            {
                sqlQuery.Append(" AND UserPreferences.DefaultLanguage in (SELECT CultureCode FROM Language INNER JOIN NewsLanguageMapping on NewsLanguageMapping.LanguageId = Language.Id WHERE NewsLanguageMapping.NewsId = @NewsId ) ");
                dbParams.Add("@NewsId", newsData.ID);
            }
            if (newsData.IsUploadMethod && newsData.ID > 0)
            { 
                sqlQuery.Append(" AND AppUser.UserID IN (SELECT UserId FROM NewsUserMapping WHERE NewsId = @NewsId ) ");
                dbParams.Add("@NewsId", newsData.ID);
            }
            if (newsData.CompID.HasValue)
            {
                sqlQuery.Append(" and Company.CompId=@CompID ");
                dbParams.Add("@CompID", newsData.CompID);
            }
            else
            {
                if (newsData.SiteID.HasValue)
                {
                    sqlQuery.Append(" AND Company.Compid IN (SELECT compid FROM CompanySiteAccess WHERE SiteID=@SiteID) ");
                    dbParams.Add("@SiteID", newsData.SiteID);
                }
            }

            if (newsData.CompanyType.HasValue)
            {
                if (newsData.CompanyType.Value == CompanyTypeForNews.AllGovernmentCompanies)
                {
                    sqlQuery.Append(" AND Company.CompanyType=@CompanyType");
                    dbParams.Add("@CompanyType", CompanyType.Government);
                }
                else
                {
                    sqlQuery.Append(" AND Company.CompanyType=@CompanyType");
                    dbParams.Add("@CompanyType", CompanyType.University);
                }
            }

            dbParams.Add("@NotifyInternalNews", 1);
            dbParams.Add("@MarkDeleted", "N");

            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                foreach (KeyValuePair<string, object> paramItem in dbParams)
                {
                    objDb.AddParameter(paramItem.Key, paramItem.Value);
                }
                dsUserFinal = objDb.ExecuteDataSet(sqlQuery.ToString());
            }
            return dsUserFinal;
        }

        /// <summary>
        /// Gets the company identifier by news identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns companyid by newsid.
        /// </returns>
        public int? GetCompanyIdByNewsId(int id)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var news = ctx.News.FirstOrDefault(n => n.ID == id);
                if (news != null) return news.CompID;
            }
            return null;
        }

        /// <summary>
        /// Gets the homepage news.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="userCompanyData">The user company data.</param>
        /// <param name="siteInformation">The site information.</param>
        /// <param name="maxNewsShownOnHomepage">The maximum news shown on homepage.</param>
        /// <param name="companyType">Type of the company.</param>
        /// <param name="isSeparateCompanyInternalNewsEnable">if set to <c>true</c> [is separate company internal news enable].</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        public DataSet GetHomepageNews(int userId, AppUserDTO userCompanyData, SiteInformationDTO siteInformation, int maxNewsShownOnHomepage, int? companyType, bool isSeparateCompanyInternalNewsEnable)
        {
            if (userCompanyData != null && siteInformation != null)
            {
                DataSet newsData;
                var sqlQuery = new StringBuilder();
                sqlQuery.Append("SELECT DISTINCT TOP " + maxNewsShownOnHomepage.ToString(CultureInfo.InvariantCulture) + " M.Id, M.Header, M.News,M.CompID, M.DateAdded, M.Category FROM ( ");
                sqlQuery.Append("SELECT News.Id,Header,News,DateAdded,CompId,Category FROM News LEFT OUTER JOIN NewsSecurityRole ON News.Id = NewsSecurityRole.NewsId LEFT OUTER JOIN NewsAccessCode ON News.Id = NewsAccessCode.NewsId LEFT OUTER JOIN NewsCustomerSegment ON News.Id = NewsCustomerSegment.NewsId  LEFT OUTER JOIN NewsLanguageMapping ON News.Id = NewsLanguageMapping.NewsId ");
                sqlQuery.Append("WHERE IsEnable=1 AND IsArchive=0  AND IsUploadMethod = 0 ");
                sqlQuery.Append("AND (ExpiryDays IS NULL OR (ExpiryDays IS NOT NULL AND DATEADD(day,ExpiryDays,CAST(CONVERT(VARCHAR(10),DateAdded,101) AS datetime))>=CAST(CONVERT(VARCHAR(10),getdate(),101) AS datetime))) ");
                sqlQuery.Append("AND (SiteID IS NULL OR SiteID=@SiteId) ");
                sqlQuery.Append(companyType != null ? "AND (CompanyType IS NULL OR CompanyType=" + companyType + ") " : "AND (CompanyType IS NULL) ");
                if (isSeparateCompanyInternalNewsEnable)
                {
                    sqlQuery.Append("AND ((CompId IS NULL AND (NewsAccessCode.AccessCodeId IN (SELECT DISTINCT AccessCodeID FROM VW_AccessRightsWithContract WHERE CompID=@CompId AND UserID=@UserId) OR NewsAccessCode.AccessCodeId IS NULL))) ");
                }
                else
                {
                    sqlQuery.Append("AND ((CompId IS NULL AND (NewsAccessCode.AccessCodeId IN (SELECT DISTINCT AccessCodeID FROM VW_AccessRightsWithContract WHERE CompID=@CompId AND UserID=@UserId) OR NewsAccessCode.AccessCodeId IS NULL)) OR CompId=@CompId) ");
                }
                sqlQuery.Append("AND DateAdded >= @DateAdded ");
                sqlQuery.Append("AND (NewsSecurityRole.Authority IS NULL OR NewsSecurityRole.Authority IN (SELECT Authority FROM AppUserRole WHERE UserID=@UserId))");
                sqlQuery.Append("AND (NewsCustomerSegment.CustomerSegmentId IS NULL OR NewsCustomerSegment.CustomerSegmentId IN (Select CustomerSegmentId From Company where CompID IN (Select CompId From APPUser where UserID=@UserId))) ");
                sqlQuery.Append("AND (NewsLanguageMapping.LanguageId IS NULL OR NewsLanguageMapping.LanguageId IN (SELECT DISTINCT Language.Id FROM Language INNER JOIN NewsLanguageMapping ON NewsLanguageMapping.LanguageId = Language.Id INNER JOIN UserPreferences  ON UserPreferences.DefaultLanguage = Language.CultureCode WHERE UserPreferences.UserID = @UserId)) ");
                sqlQuery.Append(" UNION All ");
                sqlQuery.Append("SELECT News.Id,Header,News,DateAdded,CompId,Category ");
                sqlQuery.Append("FROM News INNER  JOIN  NewsUserMapping  ON News.Id= NewsUserMapping.NewsId ");
                sqlQuery.Append(" WHERE NewsUserMapping.UserId = @UserId AND IsUploadMethod = 1 AND IsEnable=1 AND IsArchive=0 AND (ExpiryDays IS NULL OR (ExpiryDays IS NOT NULL AND DATEADD(day,ExpiryDays,CAST(CONVERT(VARCHAR(10),DateAdded,101) AS datetime))>=CAST(CONVERT(VARCHAR(10),getdate(),101) AS datetime))) ");
                sqlQuery.Append(")M ORDER BY M.DateAdded DESC,M.ID DESC ");
                using (var objDb = new DatabaseHelper(ConnectionString))
                {
                    objDb.AddParameter("@SiteId", siteInformation.ID);
                    objDb.AddParameter("@UserId", userId);
                    objDb.AddParameter("@CompId", userCompanyData.CompID);
                    objDb.AddParameter("@DateAdded", userCompanyData.CreateDate);
                    newsData = objDb.ExecuteDataSet(sqlQuery.ToString());
                }
                return newsData;
            }
            return null;
        }

        /// <summary>
        /// Gets the company news on home page.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="userCompanyData">The user company data.</param>
        /// <param name="siteInformation">The site information.</param>
        /// <param name="maxNewsShownOnHomepage">The maximum news shown on homepage.</param>
        /// <param name="companyType">Type of the company.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        public DataSet GetCompanyNewsHomepage(int userId, AppUserDTO userCompanyData, SiteInformationDTO siteInformation, int maxNewsShownOnHomepage, int? companyType)
        {
            if (userCompanyData != null && siteInformation != null)
            {
                DataSet newsData;
                var sqlQuery = new StringBuilder();
                sqlQuery.Append("SELECT DISTINCT TOP " + maxNewsShownOnHomepage.ToString(CultureInfo.InvariantCulture) + " News.Id,Header,News,DateAdded,CompId,Category FROM News LEFT OUTER JOIN NewsSecurityRole ON News.Id = NewsSecurityRole.NewsId LEFT OUTER JOIN NewsAccessCode ON News.Id = NewsAccessCode.NewsId ");
                sqlQuery.Append("WHERE IsEnable=1 AND IsArchive=0 ");
                sqlQuery.Append("AND (ExpiryDays IS NULL OR (ExpiryDays IS NOT NULL AND DATEADD(day,ExpiryDays,CAST(CONVERT(VARCHAR(10),DateAdded,101) AS datetime))>=CAST(CONVERT(VARCHAR(10),getdate(),101) AS datetime)))");
                sqlQuery.Append("AND (SiteID IS NULL OR SiteID=@SiteId) ");
                sqlQuery.Append(companyType != null ? "AND (CompanyType IS NULL OR CompanyType=" + companyType + ") " : "AND (CompanyType IS NULL) ");
                sqlQuery.Append("AND (NewsAccessCode.AccessCodeID IN (SELECT DISTINCT AccessCodeID FROM VW_AccessRightsWithContract WHERE CompID=@CompId AND UserID=@UserId) OR NewsAccessCode.AccessCodeID IS NULL) AND CompId=@CompId ");
                sqlQuery.Append("AND DateAdded >= @DateAdded ");
                sqlQuery.Append("AND (NewsSecurityRole.Authority IS NULL OR NewsSecurityRole.Authority IN (SELECT Authority FROM AppUserRole WHERE UserID=@UserId))");
                sqlQuery.Append("ORDER BY DateAdded DESC,ID DESC");
                using (var objDb = new DatabaseHelper(ConnectionString))
                {
                    objDb.AddParameter("@SiteId", siteInformation.ID);
                    objDb.AddParameter("@UserId", userId);
                    objDb.AddParameter("@CompId", userCompanyData.CompID);
                    objDb.AddParameter("@DateAdded", userCompanyData.CreateDate);
                    newsData = objDb.ExecuteDataSet(sqlQuery.ToString());
                }
                return newsData;
            }
            return null;
        }

        /// <summary>
        /// Deletes the news.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQuery = "DELETE FROM news WHERE CompID IN ({0})";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>) companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }
    }

    #endregion
}