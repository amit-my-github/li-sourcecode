using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;

namespace LI.Data.Repository.Source
{
    /// <summary>
    /// Publication title repository class
    /// </summary>
    public class PublicationTitleRepository : RepositoryBase, IPublicationTitleRepository
    {
        #region Methods

        /// <summary>
        /// Gets the publication titles with publisher.
        /// </summary>
        /// <returns>
        /// Returns publication titles
        /// </returns>
        public ICollection<PublicationTitleDTO> GetPublicationTitlesWithPublisher()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.PublicationTitles.Join(ctx.Publishers, pt => pt.PublisherID, p => p.ID, (pt, p) => new { PT = pt, P = p }).Select(x => new PublicationTitleDTO { Displaycode = x.PT.Displaycode, PublisherName = x.P.Name }).ToList();
            }
        }

        /// <summary>
        /// Gets the access code public source mapping.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns access code public source mapping
        /// </returns>
        public DataSet GetAccessCodePublicSourceMapping(int companyId, int? subSiteId)
        {
            var sqlQuery = new StringBuilder();
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                sqlQuery.Append("SELECT DISTINCT P.DisplayCode, AC.AccessCode FROM PublicationTitles AS P INNER JOIN PublicSourcesAccess AS PSA ON P.ID=PSA.PubTitleID ");
                sqlQuery.Append("INNER JOIN AccessCodes AS AC ON P.AccessCodeID=AC.AccessCodeID ");
                sqlQuery.Append("INNER JOIN PublicSourcesLanguageAccess AS PSLA ON P.ID=PSLA.PublicationTitleId ");
                sqlQuery.Append("WHERE P.Status='Y' ");
                if (subSiteId.HasValue)
                {
                    sqlQuery.Append("AND PSA.SiteID=@SiteId ");
                    objDb.AddParameter("@SiteId", subSiteId.Value);
                }
                else
                {
                    sqlQuery.Append("AND PSA.SiteID IN (SELECT SiteID FROM CompanySiteAccess WHERE CompID=@CompanyId) ");
                }
                sqlQuery.Append("AND PSLA.LanguageId IN (SELECT LanguageId FROM CompanyLanguageAccess WHERE CompanyId=@CompanyId) ");
                sqlQuery.Append("AND P.ID NOT IN (SELECT PT.ID FROM ExcludedPublicSources UPS INNER JOIN PublicationTitles PT ON UPS.PubTitleID=PT.ID WHERE CompID=@CompanyId ");
                sqlQuery.Append(subSiteId.HasValue ? "AND UPS.SiteID=@SiteId " : "AND UPS.SiteID IN (SELECT SiteID FROM CompanySiteAccess WHERE CompID=@CompanyId) AND UPS.PubTitleID NOT IN (SELECT PSAI.PubTitleID FROM PublicSourcesAccess AS PSAI WHERE PSAI.SiteID IN (SELECT SiteID FROM CompanySiteAccess WHERE CompID=@CompanyId) AND PSAI.PubTitleID NOT IN (SELECT PubTitleID FROM EXCLUDEDPUBLICSOURCES WHERE SiteID=PSAI.SiteID AND CompID=@CompanyId)) ");
                sqlQuery.Append(")");
                objDb.AddParameter("@CompanyId", companyId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the excluded sources identifier.
        /// </summary>
        /// <returns>
        /// Returns excluded source ids
        /// </returns>
        public DataSet GetExcludedSourcesId()
        {
            var sqlQuery = new StringBuilder();
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                sqlQuery.Append("SELECT PublicationTitles.ID AS SourceId FROM PublicationTitles INNER JOIN Publishers ON PublicationTitles.PublisherID=Publishers.ID WHERE (PublicationTitles.[Status]='N' OR PublicationTitles.[Status]='C' OR Publishers.[Status]='N') AND PublicationTitles.[Type] <> @SourceType");
                objDb.AddParameter("@SourceType", SourceType.Internal, DbType.AnsiString);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the public sources.
        /// </summary>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns public source data.
        /// </returns>
        public DataSet GetPublicSources(int subSiteId, int companyId)
        {
            var sqlQuery = new StringBuilder();
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                sqlQuery.Append("SELECT PT.DisplayCode, PT.Name, ");
                sqlQuery.Append("P.Name AS PublisherName,ISNULL(PT.PublisherId,-1 ) AS PublisherId,PT.Id AS Id ");
                sqlQuery.Append("FROM PublicationTitles PT ");
                sqlQuery.Append("INNER JOIN Publishers P ON PT.PublisherId = P.Id and PT.Status = 'y' ");
                sqlQuery.Append("AND PT.AccessCodeId IN(SELECT AccessCodeId FROM AccessCodes WHERE IsFree = 1) ");
                sqlQuery.Append("AND PT.Id IN(SELECT PubTitleId FROM PublicSourcesAccess WHERE SiteId = @SiteId) ");
                sqlQuery.Append("AND PT.Id IN (SELECT PSLA.PublicationTitleId FROM PublicSourcesLanguageAccess AS PSLA INNER JOIN CompanyLanguageAccess AS C ON C.LanguageId = PSLA.LanguageId WHERE C.CompanyId = @CompanyId) ");
                sqlQuery.Append("ORDER BY PublisherName,PT.DisplayCode,PT.Name ");
                objDb.AddParameter("@SiteId", subSiteId);
                objDb.AddParameter("@CompanyId", companyId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets all public sources data.
        /// </summary>
        /// <returns>
        /// Returns all public sources data
        /// </returns>
        public DataSet GetAllPublicSourcesData()
        {
            var query = new StringBuilder();
            query.Append("SELECT PT.DisplayCode AS DisplayCode,PT.Name AS Name,P.Name AS PublisherName,PT.PublisherId AS PublisherId,PT.id AS Id ");
            query.Append("FROM PublicationTitles PT ");
            query.Append("INNER JOIN Publishers P ON PT.PublisherId=P.id AND PT.Status='y' ");
            query.Append("AND PT.AccessCodeId IN(SELECT AccessCodeId FROM AccessCodes WHERE IsFree=1) ");
            query.Append("ORDER BY PublisherName,PT.DisplayCode,PT.Name");
            using (var objDd = new DatabaseHelper(ConnectionString))
            {
                return objDd.ExecuteDataSet(query.ToString());
            }
        }

        /// <summary>
        /// Gets the company publication access detail.
        /// </summary>
        /// <param name="publisherId">The publisher identifier.</param>
        /// <returns>
        /// Returns company publication access detail
        /// </returns>
        public ICollection<CompanyAccessDTO> GetCompanyPublicationAccessDetail(int publisherId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var today = DateTime.Now.Date;
                return (from compAccess in ctx.CompanyAccesses
                        join accessCodes in ctx.AccessCodes on compAccess.AccessCodeID equals accessCodes.AccessCodeID
                        join title in ctx.PublicationTitles on accessCodes.AccessCodeID equals title.AccessCodeID
                        join comp in ctx.Companies on compAccess.CompID equals comp.CompID
                        where !compAccess.IsExcluded && title.PublisherID == publisherId && comp.MarkDeleted == "N" && (comp.Contract_End.Equals(null) || comp.Contract_End >= today)
                        select new CompanyAccessDTO { CompID = comp.CompID, CompanyName = comp.Name, DisplayCode = title.Displaycode, PublicationTitleName = title.Name, AccessCodeID = accessCodes.AccessCodeID }).Distinct().ToList();
            }
        }

        /// <summary>
        /// Gets the company free publication access detail.
        /// </summary>
        /// <param name="publisherId">The publisher identifier.</param>
        /// <returns>
        /// Returns company free publication access detail
        /// </returns>
        public ICollection<ExcludedPublicSourceDTO> GetCompanyFreePublicationAccessDetail(int publisherId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return (from company in ctx.Companies
                        join eps in ctx.ExcludedPublicSources on company.CompID equals eps.CompID
                        join title in ctx.PublicationTitles on eps.PubTitleID equals title.ID
                        join publisher in ctx.Publishers on title.PublisherID equals publisher.ID
                        where publisher.ID == publisherId && company.MarkDeleted == "N"
                        select new ExcludedPublicSourceDTO { CompID = company.CompID, CompanyName = company.Name, DisplayCode = title.Displaycode, PublicationTitleName = title.Name }).Distinct().ToList();
            }
        }

        /// <summary>
        /// Gets the display codes for automatic complete.
        /// </summary>
        /// <param name="prefix">The prefix.</param>
        /// <returns>
        /// Returns display code list.
        /// </returns>
        public ICollection<string> GetDisplayCodesForAutoComplete(string prefix)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var publicationTitlesData = ctx.PublicationTitles
                    .Join(ctx.AccessCodes, accessCodes => accessCodes.AccessCodeID, publicationTitles => publicationTitles.AccessCodeID, (publicationTitles, accessCode) => new { PublicationTitles = publicationTitles, AccessCode = accessCode })
                    .Where(item => !item.AccessCode.IsFree)
                    .Select(x => x.PublicationTitles.Displaycode).ToList();
                if (!string.IsNullOrWhiteSpace(prefix))
                {
                    publicationTitlesData = publicationTitlesData.Where(c => c.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)).ToList();
                }
                return publicationTitlesData.Distinct().OrderBy(o => o).ToList();
            }
        }

        /// <summary>
        /// Gets the publication titles by access code ids.
        /// </summary>
        /// <param name="accessCodeIds">The access code ids.</param>
        /// <returns>
        /// Returns publication title by access code ids.
        /// </returns>
        public DataSet GetPublicationTitlesByAccessCodeIds(ICollection<int> accessCodeIds)
        {
            var query = new StringBuilder();
            query.Append("SELECT PT.Name AS PublicationTitleName,PT.PublisherId,AC.AccessCode,PT.AccessCodeId,P.Name AS PublisherName ");
            query.Append("FROM PublicationTitles AS PT INNER JOIN AccessCodes AS AC ON PT.AccessCodeId = AC.AccessCodeId ");
            query.Append("LEFT OUTER JOIN Publishers AS P ON PT.PublisherId = P.Id ");
            query.Append("WHERE PT.AccessCodeId IN ({0}) AND PT.Status = 'Y'");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)accessCodeIds);
                return objDb.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, query.ToString(), param));
            }
        }

        /// <summary>
        /// Gets the company publication access for publisher admin.
        /// </summary>
        /// <param name="publisherId">The publisher identifier.</param>
        /// <returns>
        /// Returns company publication access for publisher admin
        /// </returns>
        public ICollection<CompanyAccessDTO> GetCompanyPublicationAccessForPublisherAdmin(int publisherId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var today = DateTime.Now.Date;
                return (from compAccess in ctx.CompanyAccesses
                        join accessCodes in ctx.AccessCodes on compAccess.AccessCodeID equals accessCodes.AccessCodeID
                        join title in ctx.PublicationTitles on accessCodes.AccessCodeID equals title.AccessCodeID
                        join comp in ctx.Companies on compAccess.CompID equals comp.CompID
                        where !compAccess.IsExcluded && title.PublisherID == publisherId && comp.MarkDeleted == "N"
                              && !accessCodes.AccessCode1.StartsWith(DigibiebAccessCode.DigibiebAccessCodePrefix)
                              && !accessCodes.AccessCode1.StartsWith(DigibiebAccessCode.CollectionAccessCodePrefix)
                              && (comp.PilotType.Equals(null) || comp.PilotType == "")
                              && (comp.IsInternalCompany == null || !comp.IsInternalCompany.Value)
                              && (comp.Contract_End.Equals(null) || comp.Contract_End >= today)
                        select new CompanyAccessDTO
                        {
                            CompID = comp.CompID,
                            CompanyName = comp.Name,
                            DisplayCode = title.Displaycode,
                            PublicationTitleName = title.Name,
                            AccessCodeID = accessCodes.AccessCodeID
                        }).Distinct().ToList();
            }
        }

        /// <summary>
        /// Gets the publication title access detail.
        /// </summary>
        /// <param name="publisherIds">The publisher ids.</param>
        /// <returns>
        /// Publication title access details
        /// </returns>
        public ICollection<PublicationTitleDTO> GetPublicationTitleAccessDetail(ICollection<int> publisherIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return (from pt in ctx.PublicationTitles
                        join p in ctx.Publishers on pt.PublisherID equals p.ID
                        join ac in ctx.AccessCodes on pt.AccessCodeID equals ac.AccessCodeID into accessCodeMappings
                        from accessCodes in accessCodeMappings.DefaultIfEmpty()
                        where publisherIds.Contains(p.ID)
                        select new PublicationTitleDTO
                        {
                            ID = pt.ID,
                            Name = pt.Name,
                            Displaycode = pt.Displaycode,
                            AccessCodeID = pt.AccessCodeID,
                            Status = pt.Status,
                            PublisherName = p.Name,
                            AccessCode = accessCodes.AccessCode1
                        }).ToList();
            }
        }

        #endregion
    }
}
