using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Company sso repository class
    /// </summary>
    public class CompanySsoRepository : RepositoryBase, ICompanySsoRepository
    {

        #region Methods

        /// <summary>
        /// Gets the session JWT request variables.
        /// </summary>
        /// <returns>Returns values of session request variable</returns>
        public ICollection<string> GetSessionJwtRequestVariables()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return (from op in ctx.SSODetails
                        join pg in ctx.CompanySSOes on op.ID equals pg.SSOID
                        where op.Protocol.Equals(PublisherSsoRequestProtocol.JwtBju)
                        select pg.SessionRequestVariable).ToList();
            }
        }

        /// <summary>
        /// Deletes the publisher sso by identifier.
        /// </summary>
        /// <param name="ssoId">The sso identifier.</param>
        public void Delete(long ssoId)
        {
            const string sqlQuery = "DELETE FROM CompanySSO WHERE SSoId=@SsoId";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@SsoId", ssoId);
                objDb.ExecuteNonQuery(sqlQuery);
            }
        }

        /// <summary>
        /// Gets the sso.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns sso details
        /// </returns>
        public DataSet GetSso(int companyId)
        {
            const string query = "SELECT s.Id,s.Name,s.Enabled,cs.SessionRequestVariable,s.Protocol,s.SessionRequestURL,cs.CompanyId FROM SsoDetails s LEFT OUTER JOIN CompanySso cs ON s.Id=cs.SsoId AND cs.CompanyId=@CompanyID ORDER BY S.NAME ASC";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CompanyID", companyId);
                return objDb.ExecuteDataSet(query);
            }
        }

        /// <summary>
        /// Gets the GetSsoToken.
        /// </summary>
        /// <param name="companyId">The companyId identifier.</param>
        /// <param name="ssoId">The ssoId identifier.</param>
        /// <returns>
        /// Returns sso token details
        /// </returns>
        public DataSet GetJwtSso(int companyId, long ssoId)
        {
            const string query = "SELECT s.JWTIssuer,s.JWTSecret,cs.SessionRequestVariable  FROM SsoDetails s INNER JOIN CompanySso cs ON s.Id=cs.SsoId where cs.CompanyId=@CompanyID and cs.SSOID=@SSOID";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@SSOID", ssoId);
                objDb.AddParameter("@CompanyID", companyId);
                return objDb.ExecuteDataSet(query);
            }
        }

        /// <summary>
        /// Adds the specified publisher sso.
        /// </summary>
        /// <param name="publisherSso">The publisher sso.</param>
        /// <param name="companyId">The company identifier.</param>
        public void Add(ICollection<CompanySSO> publisherSso, int companyId)
        {
            if (publisherSso != null && publisherSso.Count > 0)
            {
                const string sqlQuery = "INSERT INTO CompanySSO(CompanyID,SSOID,SessionRequestVariable) VALUES (@CompanyID,@SSOID,@SessionRequestVariable)";
                using (var objDb = new DatabaseHelper(ConnectionString))
                {
                    foreach (var sso in publisherSso)
                    {
                        objDb.AddParameter("@CompanyID", companyId);
                        objDb.AddParameter("@SSOID", sso.SSOID);
                        objDb.AddParameter("@SessionRequestVariable", string.IsNullOrWhiteSpace(sso.SessionRequestVariable) ? string.Empty : sso.SessionRequestVariable, DbType.AnsiString);
                        objDb.ExecuteNonQuery(sqlQuery);
                    }
                }
            }
        }

        /// <summary>
        /// Deletes the CompanySso.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        public void DeleteByCompanyId(int companyId)
        {
            const string sqlQuery = "DELETE FROM CompanySSO WHERE CompanyId=@CompanyId";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CompanyId", companyId);
                objDb.ExecuteNonQuery(sqlQuery);
            }
        }

        /// <summary>
        /// Gets the sso by identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="ssoId">The sso identifier.</param>
        /// <returns>
        /// Returns session request variable.
        /// </returns>
        public string GetSessionRequestVariable(int companyId, long ssoId)
        {
            const string sqlQuery = "SELECT SessionRequestVariable FROM CompanySSO WHERE SSoId=@SsoId AND CompanyID=@CompanyId";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@SsoId", ssoId);
                objDb.AddParameter("@CompanyId", companyId);
                var sessionRequestVariable = objDb.ExecuteScalar(sqlQuery);
                return sessionRequestVariable != null ? sessionRequestVariable.ToString() : string.Empty;
            }
        }


        /// <summary>
        /// Gets the sso by identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns session request variable.
        /// </returns>
        public DataSet GetSessionRequestVariableByCompanyId(int companyId)
        {
            const string sqlQuery = "SELECT SessionRequestVariable FROM SsoDetails s INNER JOIN CompanySso cs ON s.Id=cs.SsoId where cs.CompanyId=@CompanyId and Protocol = 'JWT BJU'";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CompanyId", companyId);
                return objDb.ExecuteDataSet(sqlQuery);
            }
        }

        /// <summary>
        /// Gets the sso detail.
        /// </summary>
        /// <param name="ssoIds">The sso ids.</param>
        /// <returns>
        /// Returns values of session request variable
        /// </returns>
        public ICollection<long> GetJwtSsoDetail(ICollection<long> ssoIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return (from s in ctx.SSODetails
                        where ssoIds.Contains(s.ID) && s.Protocol.Equals(PublisherSsoRequestProtocol.JwtBju)
                        select s.ID).ToList();
            }
        }

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompanyIds(ICollection<int> companyIds)
        {
            const string sqlQuery = "DELETE FROM CompanySSO WHERE CompanyID IN ({0})";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Gets the sso details.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="ssoId"></param>
        /// <returns>Return sso details</returns>
        public CompanySSO GetSsoDetails(int companyId, long ssoId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.CompanySSOes.Where(x => x.CompanyID == companyId && x.SSOID == ssoId).Select(x => x).FirstOrDefault();
            }
        }

        #endregion
    }
}