using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace LI.Data.Repository.Publisher
{
    /// <summary>
    /// Publisher repository class.
    /// </summary>
    public class PublisherRepository : RepositoryBase, IPublisherRepository
    {
        #region Methods

        /// <summary>
        /// Gets the publication titles.
        /// </summary>
        /// <returns>Returns the publication titles.</returns>
        public List<PublicationTitleDTO> GetPublicationTitles()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Publishers.Join(ctx.PublicationTitles, publisher => publisher.ID, publicationTitle => publicationTitle.PublisherID, (publisher, publicationTitle) => new { publisher, publicationTitle }).Where(item => item.publicationTitle.Status == "Y" && !ExcludedSources.Sources.Contains(item.publicationTitle.Displaycode)).Select(item => new PublicationTitleDTO
                {
                    Name = item.publicationTitle.Name,
                    PublisherName = item.publisher.Name,
                    Displaycode = item.publicationTitle.Displaycode
                }).ToList();
            }
        }

        /// <summary>
        /// Gets publisher by company Identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns the publisher data based on company identifier.</returns>
        public PublisherDTO GetPublisherByCompanyId(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Publishers.Join(ctx.Companies, publisher => publisher.ID, company => company.PublisherID, (publisher, company) => new { Publisher = publisher, Company = company })
                    .Where(item => item.Company.IsPublisher == true && item.Company.MarkDeleted == "N" && item.Company.CompID == companyId && item.Publisher.Status == "Y")
                    .Select(item => new PublisherDTO { ID = item.Publisher.ID, Name = item.Publisher.Name }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets publisher by user Identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns the publisher data based on user identifier.
        /// </returns>
        public PublisherDTO GetPublisherByUserId(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Publishers.Join(ctx.Companies, publisher => publisher.ID, company => company.PublisherID, (publisher, company) => new { Publisher = publisher, Company = company })
                    .Join(ctx.AppUsers, company => company.Company.CompID, user => user.CompID, (company, user) => new { Company = company, User = user })
                    .Where(item => item.Company.Company.IsPublisher == true && item.Company.Company.MarkDeleted == "N" && item.User.UserID == userId && item.Company.Publisher.Status == "Y")
                    .Select(item => new PublisherDTO { ID = item.Company.Publisher.ID, Name = item.Company.Publisher.Name }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the publishers.
        /// </summary>
        /// <returns>
        /// Returns Publisher details.
        /// </returns>
        public List<Entity.Publisher> GetPublishers()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Publishers.Where(p => p.Status == "Y").OrderBy(p => p.Name).ToList();
            }
        }

        /// <summary>
        /// Gets the publishers by user.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns result set of publisher based on companyid
        /// </returns>
        public DataSet GetPublishers(int companyId)
        {
            var query = new StringBuilder();
            query.Append("SELECT DISTINCT ISnull(Publishers.ID,0) AS PublisherID ,ISNULL( Publishers.Name,'--') AS Name,ISNULL(Publishers.Status,'Y' ) AS IsActive ");
            query.Append("FROM PublicationTitles INNER JOIN Publishers ON PublicationTitles.PublisherID =Publishers.ID  RIGHT OUTER JOIN AccessCodes ON PublicationTitles.AccessCodeID=AccessCodes.AccessCodeID INNER JOIN VW_CompanyUserAccessCodes ON VW_CompanyUserAccessCodes.AccessCodeID = AccessCodes.AccessCodeID ");
            query.Append("WHERE AccessCodes.IsFree=0 AND VW_CompanyUserAccessCodes.CompID=@CompID AND VW_CompanyUserAccessCodes.UserID IS NULL AND VW_CompanyUserAccessCodes.SiteID IN (Select SiteID From CompanySiteAccess Where CompID=@CompID) ");
            query.Append("ORDER BY NAME ");
            using (var objDd = new DatabaseHelper(ConnectionString))
            {
                objDd.AddParameter("@CompID", companyId);
                return objDd.ExecuteDataSet(query.ToString());
            }
        }

        /// <summary>
        /// Gets the publishers by company.
        /// </summary>
        /// <param name="id">The company identifier.</param>
        /// <returns>
        /// Returns result set of publisher based on companyId
        /// </returns>
        public DataSet GetPublishersByCompany(int id)
        {
            var query = new StringBuilder();
            query.Append("SELECT Distinct Name,PublisherID,IsActive FROM ( ");
            query.Append("SELECT A.AccessCodeID,ISNull(P.Name,'--') AS Name,ISNull(PT.PublisherID,0) AS PublisherID,IsNull(P.Status,'Y') AS IsActive ");
            query.Append("FROM PublicationTitles PT LEFT OUTER JOIN Publishers P ON P.ID =PT.PublisherID RIGHT OUTER JOIN AccessCodes A  ON PT.AccessCodeID=A.AccessCodeID ");
            query.Append("WHERE A.IsFree=0 AND (A.CompID IS NULL OR A.CompID=@CompID) ");
            query.Append(" ) AS tab ");
            query.Append("ORDER BY NAME ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CompID", id);
                return objDb.ExecuteDataSet(query.ToString());
            }
        }
        
        /// <summary>
        /// Gets all publishers. 
        /// </summary>
        /// <returns>
        /// Returns List of publishers
        /// </returns>
        public ICollection<PublisherDTO> GetAllPublishers()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Publishers.Select(item => new PublisherDTO { ID = item.ID, Name = item.Name, Status = item.Status }).OrderBy(item => item.Name).ToList();
            }
        }

        /// <summary>
        /// Gets the name of the publisher.
        /// </summary>
        /// <param name="publisherId">The publisher identifier.</param>
        /// <returns>Returns publisher name</returns>
        public string GetPublisherName(int? publisherId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Publishers.Where(item => item.ID == publisherId).Select(item => item.Name).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the publisher name for automatic complete.
        /// </summary>
        /// <param name="prefix">The prefix.</param>
        /// <returns>
        /// Returns publisher name list.
        /// </returns>
        public ICollection<string> GetPublisherNameForAutoComplete(string prefix)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var publishersData = ctx.Publishers
                    .Join(ctx.PublicationTitles, publishers => publishers.ID, publicationTitles => publicationTitles.PublisherID, (publishers, publicationTitles) => new { Publishers = publishers, PublicationTitles = publicationTitles })
                    .Join(ctx.AccessCodes, publicationTitles => publicationTitles.PublicationTitles.AccessCodeID, accessCodes => accessCodes.AccessCodeID, (publicationTitle, accessCodes) => new { AccessCodes = accessCodes, PublicationTitle = publicationTitle.PublicationTitles, publicationTitle.Publishers })
                    .Where(item => !item.AccessCodes.IsFree)
                    .Select(x => x.Publishers.Name).ToList();
                if (!string.IsNullOrWhiteSpace(prefix))
                {
                    publishersData = publishersData.Where(c => c.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)).ToList();
                }
                return publishersData.Distinct().OrderBy(o => o).ToList();
            }
        }

        /// <summary>
        /// Gets the unique access codes.
        /// </summary>
        /// <returns>
        /// Returns unique access codes.
        /// </returns>
        public ICollection<string> GetUniqueAccessCodes()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.PublicationTitles.Join(ctx.AccessCodes, p => p.AccessCodeID, a => a.AccessCodeID, (p, a) => new { P = p, A = a }).GroupBy(x => x.A.AccessCode1).Where(grp => grp.Count() > 1).Select(grp => grp.Key).ToList();
            }
        }

        /// <summary>
        /// Gets the publishers for academic bookshop.
        /// </summary>
        /// <returns>Returns the publishers for academic bookshop.</returns>
        public ICollection<string> GetPublishersForAcademicBookshop()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Publishers.Join(ctx.Companies, publisher => publisher.ID, company => company.PublisherID, (publisher, company) => new { Publisher = publisher, Company = company })
                    .Where(item => item.Company.IsPublisher == true && item.Company.AllowPublisherToIncludeBookInAcademicBookshop && item.Company.MarkDeleted == DeleteStatus.No && item.Publisher.Status == "Y")
                    .Select(item => item.Publisher.Name).ToList();
            }
        }

        #endregion
    }
}
