using LI.Core.Common.Constants;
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
    /// Pub title contract repository class
    /// </summary>
    public class PubTitleContractRepository : RepositoryBase, IPubTitleContractRepository
    {
        #region Methods

        /// <summary>
        /// Deletes the contract.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        public void DeleteContractByAccessCode(int id, int companyId, int subSiteId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var titleContracts = ctx.PubTitleContracts.FirstOrDefault(x => x.CompID == companyId && x.SiteID == subSiteId && x.AccessCodeID == id);
                if (titleContracts == null) return;
                ctx.PubTitleContracts.Remove(titleContracts);
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Deletes the contract by access code.
        /// </summary>
        /// <param name="ids">The ids.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        public void DeleteContractByAccessCode(ICollection<int> ids, int companyId, int subSiteId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var publicationTitleContract = ctx.PubTitleContracts.Where(x => x.CompID == companyId && x.SiteID == subSiteId && ids.Contains(x.AccessCodeID)).ToList();
                if (!publicationTitleContract.HasItem()) return;
                foreach (var item in publicationTitleContract)
                {
                    ctx.PubTitleContracts.Remove(item);
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Deletes publication title contract.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        public void DeleteContractByCompany(int id, int subSiteId)
        {

            var query = new StringBuilder();
            query.Append("DELETE FROM PubTitleContract WHERE CompID=@CompanyId AND SiteID=@SiteId AND AccessCodeID IN (SELECT AccessCodeID FROM CompanyAccess WHERE CompID=@CompanyId AND SiteID=@SiteId AND IsExcluded=1)");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@SiteId", subSiteId);
                objDb.AddParameter("@CompanyId", id);
                objDb.ExecuteNonQuery(query.ToString());
            }
        }

        /// <summary>
        /// Gets the publication title contract by company.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns publication title contract details
        /// </returns>
        public DataSet GetPublicationTitleContractByCompany(int id)
        {
            var query = new StringBuilder();
            query.Append(" SELECT PubTitleContract.AccessCodeID,PubTitleContract.StartDate,PubTitleContract.EndDate FROM PubTitleContract  ");
            query.Append(" INNER JOIN AccessCodes ON PubTitleContract.AccessCodeID=AccessCodes.AccessCodeID ");
            query.Append(" INNER JOIN PublicationTitles ON AccessCodes.AccessCodeID=PublicationTitles.AccessCodeID ");
            query.Append(" WHERE PubTitleContract.CompID=@CompanyId AND (PubTitleContract.StartDate IS NOT NULL OR PubTitleContract.EndDate IS NOT NULL) AND PublicationTitles.Status='Y' AND  AccessCodes.AccessCodeID NOT IN (SELECT AccessCodeID FROM AccessCodes WHERE AccessCode LIKE '" + DigibiebAccessCode.DigibiebAccessCodePrefix.EscapeSqlLikeWildcardCharacter() + "%' OR AccessCode LIKE '" + DigibiebAccessCode.CollectionAccessCodePrefix.EscapeSqlLikeWildcardCharacter() + "%') ");
            query.Append(" UNION ");
            query.Append(" SELECT PubTitleContract.AccessCodeID,PubTitleContract.StartDate,PubTitleContract.EndDate FROM AccessCodes ");
            query.Append(" INNER JOIN PubTitleContract ON PubTitleContract.AccessCodeID=AccessCodes.AccessCodeID ");
            query.Append(" WHERE PubTitleContract.CompID=@CompanyId AND (PubTitleContract.StartDate IS NOT NULL OR PubTitleContract.EndDate IS NOT NULL)  ");
            query.Append(" AND AccessCodes.AccessCodeID NOT IN (SELECT AccessCodeID FROM PublicationTitles WHERE Status='Y') AND  AccessCodes.AccessCodeID NOT IN (SELECT AccessCodeID FROM AccessCodes WHERE AccessCode LIKE '" + DigibiebAccessCode.DigibiebAccessCodePrefix.EscapeSqlLikeWildcardCharacter() + "%' OR AccessCode LIKE '" + DigibiebAccessCode.CollectionAccessCodePrefix.EscapeSqlLikeWildcardCharacter() + "%') ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CompanyId", id);
                return objDb.ExecuteDataSet(query.ToString());
            }
        }

        /// <summary>
        /// Gets the publication title contract by company.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns collection
        /// </returns>
        public ICollection<PubTitleContractDTO> GetPublicationTitleContractByCompany(int id, int subSiteId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return
                    ctx.PubTitleContracts.Where(x => x.SiteID == subSiteId && x.CompID == id)
                        .Select(
                            x =>
                                new PubTitleContractDTO
                                {
                                    AccessCodeID = x.AccessCodeID,
                                    CompID = x.CompID,
                                    StartDate = x.StartDate.Value,
                                    EndDate = x.EndDate.Value,
                                    SiteID = x.SiteID,
                                    Type = x.Type
                                })
                        .ToList();
            }
        }


        /// <summary>
        /// Gets the publication title contract by company.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="accessCodeIds">The access code ids.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        public DataSet GetPublicationTitleContractByCompany(int id, int subSiteId, ICollection<int> accessCodeIds)
        {
            var query = new StringBuilder();
            query.Append("SELECT * FROM PubTitleContract WHERE CompID=@CompID AND SiteID=@SiteID  ");
            if (accessCodeIds.HasItem())
            {
                query.Append("AND PubTitleContract.AccessCodeID IN (" + string.Join(",", accessCodeIds) + ") ");
            }
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CompID", id);
                objDb.AddParameter("@SiteID", subSiteId);
                return objDb.ExecuteDataSet(query.ToString());
            }
        }

        /// <summary>
        /// Gets the publication title contract detail.
        /// </summary>
        /// <param name="publisherId">The publisher identifier.</param>
        /// <returns>
        /// Returns publication title contract details
        /// </returns>
        public DataSet GetPublicationTitleContractDetail(int publisherId)
        {
            var query = new StringBuilder();
            query.Append("SELECT ptc.ID,ptc.AccessCodeID,ptc.CompID,ptc.Type,ISNULL(ptc.StartDate,pc.StartDate) AS StartDate,ISNULL(ptc.EndDate,pc.EndDate) AS EndDate,ISNULL(pc.ContractType,'') AS ContractType FROM ");
            query.Append("(SELECT ID,AccessCodeID,CompID,Type,StartDate,EndDate FROM PubTitleContract WHERE AccessCodeID IN (SELECT AccessCodeID FROM PublicationTitles WHERE PublisherID=@PublisherId)) AS ptc ");
            query.Append("LEFT OUTER JOIN ");
            query.Append("(SELECT CompID,StartDate,EndDate,ContractType FROM PublisherContract WHERE PublisherID=@PublisherId) AS pc ");
            query.Append("ON ptc.CompID=pc.CompID");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@PublisherId", publisherId);
                return objDb.ExecuteDataSet(query.ToString());
            }
        }

        /// <summary>
        /// Deletes the publication title contracts.
        /// </summary>
        /// <param name="companyAccesses">The company accesses.</param>
        public void DeletePublicationTitleContracts(ICollection<CompanyAccess> companyAccesses)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                foreach (var companyAccess in companyAccesses)
                {
                    var publicationTitleContract = ctx.PubTitleContracts.Where(x => x.CompID == companyAccess.CompID && x.SiteID == companyAccess.SiteID && x.AccessCodeID == companyAccess.AccessCodeID).ToList();
                    if (publicationTitleContract.HasItem())
                    {
                        foreach (var item in publicationTitleContract)
                        {
                            ctx.PubTitleContracts.Remove(item);
                        }
                        ctx.SaveChanges();
                    }
                }
            }
        }

        /// <summary>
        /// Gets the publication contract by company.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns publication title contract details
        /// </returns>
        public DataSet GetPublicationContractByCompany(int id, int subSiteId)
        {
            var query = new StringBuilder();
            query.Append("SELECT ISNULL( CASE ISNULL(PT.DisplayCode, '--') WHEN ISNULL(PT.Name, '--') THEN ISNULL(PT.DisplayCode, '--') ELSE ISNULL(PT.DisplayCode, '--') + ' - ' + PT.Name END, '--') AS Title,  ");
            query.Append("A.AccessCode AS AccessCode,A.AccessCodeID,ISNULL(Publishers.Name, '--') AS Publisher, ");
            query.Append("ISNULL(PT.PublisherID, 0) AS PublisherID,PTC.StartDate,PTC.EndDate ");
            query.Append("FROM PublicationTitles PT RIGHT OUTER JOIN AccessCodes A ON PT.AccessCodeID = A.AccessCodeID ");
            query.Append("LEFT OUTER JOIN PubTitleContract PTC ON A.AccessCodeID = PTC.AccessCodeID AND PTC.CompID =@CompanyId AND PTC.SiteID=@SubSiteId ");
            query.Append("LEFT OUTER JOIN Publishers ON Publishers.ID=PT.PublisherID ");
            query.Append("WHERE A.AccessCodeID IN ( SELECT AccessCodeID FROM CompanyAccess WHERE IsExcluded = 0 AND CompID =@CompanyId AND SiteID=@SubSiteId ) AND A.AccessCode NOT LIKE '" + DigibiebAccessCode.DigibiebAccessCodePrefix.EscapeSqlLikeWildcardCharacter() + "%' AND A.AccessCode NOT LIKE '" + DigibiebAccessCode.CollectionAccessCodePrefix.EscapeSqlLikeWildcardCharacter() + "%' ORDER BY AccessCode");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CompanyId", id);
                objDb.AddParameter("@SubSiteId", subSiteId);
                return objDb.ExecuteDataSet(query.ToString());
            }
        }

        /// <summary>
        /// Deletes the publication title contacts by company.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        public void DeletePublicationTitleContactsByCompany(int id, int subSiteId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var publicationTitleContract = ctx.PubTitleContracts.Where(x => x.CompID == id && x.SiteID == subSiteId).ToList();
                if (!publicationTitleContract.HasItem()) return;
                foreach (var item in publicationTitleContract)
                {
                    ctx.PubTitleContracts.Remove(item);
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Saves the specified publication title contract.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="publicationTitleContract">The publication title contract.</param>
        public void Save(int companyId, int subSiteId, ICollection<PubTitleContract> publicationTitleContract)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                foreach (var item in publicationTitleContract)
                {
                    item.CompID = companyId;
                    item.SiteID = subSiteId;
                    ctx.PubTitleContracts.Add(item);
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQuery = "DELETE FROM PubTitleContract WHERE CompID IN ({0})";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        #endregion
    }
}