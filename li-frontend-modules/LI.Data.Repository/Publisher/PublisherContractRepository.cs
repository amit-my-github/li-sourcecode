using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;

namespace LI.Data.Repository.Publisher
{
    /// <summary>
    /// Publisher contract repository class
    /// </summary>
    public class PublisherContractRepository : RepositoryBase, IPublisherContractRepository
    {
        #region Methods
        
        /// <summary>
        /// Gets the contract by company.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns publishers contract 
        /// </returns>
        public ICollection<int> GetContractByCompany(int id)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.PublisherContracts.Where(c => c.CompID == id && (!c.StartDate.Equals(null) || !c.EndDate.Equals(null) || !(c.Remarks.Equals("") || c.Remarks.Equals(null)) || !(c.ContractType.Equals("") || c.ContractType.Equals(null)))).Select(c => c.PublisherID).ToList();
            }
        }

        /// <summary>
        /// Deletes the contract by publisher.
        /// </summary>
        /// <param name="ids">The ids.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        public void DeleteContractByPublisher(ICollection<int> ids, int companyId, int subSiteId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var publisherContract = ctx.PublisherContracts.Where(x => x.CompID == companyId && x.SiteID == subSiteId && ids.Contains(x.PublisherID)).ToList();
                if (publisherContract.HasItem())
                {
                    foreach (var item in publisherContract)
                    {
                        ctx.PublisherContracts.Remove(item);
                    }
                    ctx.SaveChanges();
                }

            }
        }

        /// <summary>
        /// Gets the publisher contract.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="publisherIds">The ids.</param>
        /// <returns>
        /// Returns Publisher contract details
        /// </returns>
        public DataSet GetPublisherContract(int companyId, int subSiteId, ICollection<int> publisherIds)
        {
            var query = new StringBuilder();
            if (publisherIds.HasItem())
            {
                query.Append("SELECT P.ID AS PublisherID,Name AS Publisher,StartDate,EndDate,Remarks,ISNULL(ContractType,'') AS ContractType FROM Publishers P LEFT OUTER JOIN PublisherContract PC ON P.ID=PC.PublisherID AND PC.CompID=@CompanyId AND PC.SiteID=@SubSiteId WHERE P.ID IN (" + string.Join(",", publisherIds.Select(x => x)) + ")   ");
                query.Append("UNION ALL ");
                query.Append("SELECT 0 AS PublisherID,'--' AS Publisher,StartDate,EndDate,Remarks,'' AS ContractType FROM PublisherContract WHERE PublisherID=0 AND CompID=@CompanyId AND SiteID=@SubSiteId ORDER BY Publisher");
            }
            else
            {
                query.Append("SELECT 0 AS PublisherID,'--' AS Publisher,StartDate,EndDate,Remarks,'' AS ContractType FROM PublisherContract WHERE PublisherID=0 AND CompID=@CompanyId AND SiteID=@SubSiteId ");
            }
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CompanyId", companyId);
                objDb.AddParameter("@SubSiteId", subSiteId);
                return objDb.ExecuteDataSet(query.ToString());
            }
        }

        /// <summary>
        /// Gets the publisher contract.
        /// </summary>
        /// <param name="publisherIds">The publisher ids.</param>
        /// <returns>Return publishers contract</returns>
        public DataSet GetPublisherContract(ICollection<int> publisherIds)
        {
            if (publisherIds.HasItem())
            {
                var query = new StringBuilder();
                query.Append("SELECT * FROM (SELECT DISTINCT CompanyAccess.CompID, CompanyAccess.SiteID, PublicationTitles.ID AS PublicationTitleID, PublicationTitles.Name AS PublicationTitleName, PublicationTitles.AccessCodeID, ISNULL(PubTitleContract.StartDate, PublisherContract.StartDate) AS PublicationTitleStartDate, ISNULL(PubTitleContract.EndDate, PublisherContract.EndDate) AS PublicationTitleEndDate FROM PublicationTitles ");
                query.Append("INNER JOIN CompanyAccess ON PublicationTitles.AccessCodeID = CompanyAccess.AccessCodeID ");
                query.Append("LEFT JOIN PubTitleContract ON PubTitleContract.AccessCodeID = CompanyAccess.AccessCodeID AND PubTitleContract.CompID = CompanyAccess.CompID AND PubTitleContract.SiteID = CompanyAccess.SiteID ");
                query.Append("LEFT JOIN PublisherContract ON PublisherContract.CompID = CompanyAccess.CompID AND PublisherContract.SiteID = CompanyAccess.SiteID AND PublicationTitles.PublisherID = PublisherContract.PublisherID ");
                query.Append("WHERE PublicationTitles.PublisherID IN ({0})) AS TBL WHERE PublicationTitleStartDate IS NOT NULL OR PublicationTitleEndDate IS NOT NULL");
                using (var objDb = new DatabaseHelper(ConnectionString))
                {
                    var param = objDb.AddParameters("p", publisherIds);
                    return objDb.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, query.ToString(), param));
                }
            }
            return null;
        }

        /// <summary>
        /// Deletes the contract by company.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        public void DeleteContractByCompany(int id, int subSiteId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var publisherContract = ctx.PublisherContracts.Where(x => x.CompID == id && x.SiteID == subSiteId).ToList();
                if (publisherContract.HasItem())
                {
                    foreach (var item in publisherContract)
                    {
                        ctx.PublisherContracts.Remove(item);
                    }
                    ctx.SaveChanges();
                }

            }
        }

        /// <summary>
        /// Saves the specified publisher contract.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="publisherContract">The publisher contract.</param>
        public void Save(int companyId, int subSiteId, ICollection<PublisherContract> publisherContract)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                foreach (var item in publisherContract)
                {
                    item.CompID = companyId;
                    item.SiteID = subSiteId;
                    ctx.PublisherContracts.Add(item);
                }
                ctx.SaveChanges();
            }

        }

        /// <summary>
        /// Gets the publisher contract by company.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns  collection
        /// </returns>
        public ICollection<PublisherContractDTO> GetPublisherContractByCompany(int id, int subSiteId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return
                    ctx.PublisherContracts.Where(x => x.SiteID == subSiteId && x.CompID == id)
                        .Select(
                            x =>
                                new PublisherContractDTO
                                {
                                    CompID = x.CompID,
                                    StartDate = x.StartDate.Value,
                                    EndDate = x.EndDate.Value,
                                    Remarks = x.Remarks,
                                    PublisherID = x.PublisherID,
                                    ContractType = x.ContractType,
                                    SiteID = x.SiteID
                                })
                        .ToList();
            }
        }

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQuery = "DELETE FROM PublisherContract WHERE CompID IN ({0})";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Gets the publisher contract details.
        /// </summary>
        /// <returns>
        /// Returns Publisher contract details
        /// </returns>
        public DataSet GetPublisherContractDetail()
        {
            var query = new StringBuilder();
            query.Append("SELECT PC.CompId, PC.PublisherID, C.Name AS CompanyName, PC.SiteID, SI.Name AS SiteName, SI.Code AS SiteCode FROM PublisherContract PC,Publishers P,Company C,SiteInformation SI  ");
            query.Append("WHERE PC.CompID=C.CompID AND PC.PublisherID=P.ID AND SI.ID = PC.SiteID AND Isnull(ContractType,'') <> '' AND P.Status='Y' AND C.MarkDeleted='N' ORDER BY PC.CompId, PC.SiteID ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                return objDb.ExecuteDataSet(query.ToString());
            }
        }

        #endregion

    }
}