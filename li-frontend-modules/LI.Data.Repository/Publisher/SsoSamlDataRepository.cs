using LI.Data.Entity;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace LI.Data.Repository.Publisher
{
    /// <summary>
    /// Sso saml data repository class
    /// </summary>
    public class SsoSamlDataRepository : RepositoryBase, ISsoSamlDataRepository
    {
        #region Methods

        /// <summary>
        /// Deletes the publisher sso by identifier.
        /// </summary>
        /// <param name="ssoId">The sso identifier.</param>
        public void Delete(long ssoId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var ssoSaml = ctx.SSOSAMLDatas.Where(item => item.SSOID == ssoId).ToList();
                if (ssoSaml.Count <= 0) return;
                foreach (var publisherSsoSaml in ssoSaml)
                {
                    ctx.SSOSAMLDatas.Remove(publisherSsoSaml);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the sso saml by sso identifier.
        /// </summary>
        /// <param name="ssoId">The sso identifier.</param>
        /// <returns>
        /// Returns Ssosaml list
        /// </returns>
        public ICollection<SSOSAMLData> GetSsoSamlBySsoId(long ssoId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.SSOSAMLDatas.Where(c => c.SSOID == ssoId).ToList();
            }
        }

        /// <summary>
        /// Adds the publisher sso saml data.
        /// </summary>
        /// <param name="ssoSamlDataList">The sso saml list.</param>
        public void Add(ICollection<SSOSAMLData> ssoSamlDataList)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                if (ssoSamlDataList == null) return;
                foreach (var sso in ssoSamlDataList.Where(sso => sso.SSOID > 0))
                {
                    ctx.SSOSAMLDatas.Add(sso);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the saml data.
        /// </summary>
        /// <returns>
        /// Returns sso saml data.
        /// </returns>
        public DataSet GetSamlData()
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT * FROM SSOSAMLData");
            using (var db = new DatabaseHelper(ConnectionString))
            {
                return db.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        #endregion
    }
}
