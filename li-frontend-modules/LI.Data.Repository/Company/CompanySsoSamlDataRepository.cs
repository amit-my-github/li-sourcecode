using LI.Data.Entity;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Company sso saml data repository class
    /// </summary>
    public class CompanySsoSamlDataRepository : RepositoryBase, ICompanySsoSamlDataRepository
    {
        #region Methods

        /// <summary>
        /// Deletes company sso saml details by given ssoid.
        /// </summary>
        /// <param name="ssoId">The sso identifier.</param>
        public void Delete(long ssoId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var data = ctx.CompanySSOSAMLDatas.Where(x => x.SSOID == ssoId).ToList();
                if (data.Count <= 0) return;
                foreach (var companySso in data)
                {
                    ctx.CompanySSOSAMLDatas.Remove(companySso);
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Deletes the company sso saml details.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="ssoIdsToDelete">sso ids to delete.</param>
        public void Delete(int companyId, ICollection<long> ssoIdsToDelete)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var companySsosamlDetails = ctx.CompanySSOSAMLDatas.Where(x => x.CompID == companyId && ssoIdsToDelete.Contains(x.SSOID));
                foreach (var companySsosamlDetail in companySsosamlDetails)
                {
                    ctx.CompanySSOSAMLDatas.Remove(companySsosamlDetail);
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Deletes the company sso saml details.
        /// </summary>
        /// <param name="ids">The identifier.</param>
        public void Delete(ICollection<int> ids)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var companySsosamlDetails = ctx.CompanySSOSAMLDatas.Where(x => ids.Contains(x.ID));
                foreach (var companySsosamlDetail in companySsosamlDetails)
                {
                    ctx.CompanySSOSAMLDatas.Remove(companySsosamlDetail);
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Gets the affected companies.
        /// </summary>
        /// <param name="ssoId">The sso identifier.</param>
        /// <returns>
        /// Returns Affected companies.
        /// </returns>
        public ICollection<string> GetAffectedCompaniesList(long ssoId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return (from sso in ctx.CompanySSOSAMLDatas
                        join company in ctx.Companies on sso.CompID equals company.CompID
                        where sso.SSOID == ssoId
                        select company.Name).Distinct().ToList();
            }
        }

        /// <summary>
        /// Deletes company sso saml by given company ids.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompanyId(ICollection<int> companyIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var companySsosamlDetails = ctx.CompanySSOSAMLDatas.Where(x => companyIds.Contains(x.CompID));
                foreach (var companySsosamlDetail in companySsosamlDetails)
                {
                    ctx.CompanySSOSAMLDatas.Remove(companySsosamlDetail);
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Gets the saml details.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="ssoId">The sso identifier.</param>
        /// <returns>
        /// Returns sso saml data
        /// </returns>
        public ICollection<CompanySSOSAMLData> GetSamlDetails(int companyId, long ssoId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.CompanySSOSAMLDatas.Where(x => x.SSOID == ssoId && x.CompID == companyId).Select(x => x).ToList();
            }
        }

        /// <summary>
        /// Adds the publisher sso saml data.
        /// </summary>
        /// <param name="ssoSamlData">The sso saml list.</param>
        public void Add(CompanySSOSAMLData ssoSamlData)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                ctx.CompanySSOSAMLDatas.Add(ssoSamlData);
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Updates the specified sso saml data list.
        /// </summary>
        /// <param name="ssoSamlData">The sso saml data list.</param>
        /// <returns>update the sso saml data</returns>
        public void Update(CompanySSOSAMLData ssoSamlData)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                if (ssoSamlData.ID > 0)
                {
                    var samlData = ctx.CompanySSOSAMLDatas.FirstOrDefault(m => m.ID == ssoSamlData.ID);
                    if (samlData != null)
                    {
                        samlData.ParamName = ssoSamlData.ParamName;
                        samlData.ParamValue = ssoSamlData.ParamValue;
                        ctx.SaveChanges();
                    }
                }
            }
        }

        /// <summary>
        /// Determines whether sso saml exists or not.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns true if sso saml is exists otherwise false
        /// </returns>
        public bool IsSsoSamlExists(int id)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var count = ctx.CompanySSOSAMLDatas.Count(c => c.ID.Equals(id));
                return count > 0;
            }
        }

        /// <summary>
        /// Gets the saml data.
        /// </summary>
        /// <param name="ssoId">The sso identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns company sso saml data
        /// </returns>
        public DataSet GetSamlData(long ssoId, int userId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT CompanySSOSAMLData.* FROM CompanySSOSAMLData INNER JOIN AppUser ON CompanySSOSAMLData.CompID=AppUser.CompID ");
            sqlQuery.Append("INNER JOIN SSODetails ON CompanySSOSAMLData.SSOID=SSODetails.ID ");
            sqlQuery.Append("WHERE AppUser.UserID=@UserID AND SSODetails.Enabled=1 ");
            sqlQuery.Append("AND CompanySSOSAMLData.SSOID=@SSOID ");
            using (var db = new DatabaseHelper(ConnectionString))
            {
                db.AddParameter("@UserID", userId);
                db.AddParameter("@SSOID", ssoId);
                return db.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        #endregion
    }
}
