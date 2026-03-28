using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Customer SSO detail repository class.
    /// </summary>
    public class CustomerSsoDetailsRepository : RepositoryBase, ICustomerSsoDetailsRepository
    {
        #region Methods

        /// <summary>
        /// Gets the user sso details data.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Return user SSO details data.
        /// </returns>
        /// <value>
        /// The user sso details data.
        /// </value>
        public CustomerSSODetailDTO GetCustomerSsoDetails(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.CustomerSSODetails.Join(ctx.Companies, sso => sso.CompID, c => c.CompID, (sso, c) => new { customerSsoDetail = sso, company = c })
                    .Where(data => data.customerSsoDetail.CompID.Equals(companyId))
                     .Select(x => new CustomerSSODetailDTO
                     {
                         CompID = x.company.CompID,
                         SSOID = x.customerSsoDetail.SSOID,
                         SubscriptionType = x.company.SubscriptionType,
                         SSOStatus = x.customerSsoDetail.SSOStatus,
                         AllowAutoAccCreation = x.customerSsoDetail.AllowAutoAccCreation,
                         CheckUserLimit = x.customerSsoDetail.CheckUserLimit,
                         PartnerIdPID = x.customerSsoDetail.PartnerIdPID,
                         FullSSOURL = x.customerSsoDetail.FullSSOURL,
                         ServerDetailType = x.customerSsoDetail.ServerDetailType,
                         Code = x.customerSsoDetail.Code,
                         UrlCode = x.customerSsoDetail.UrlCode,
                         UseAlternativeUserIdentification = x.customerSsoDetail.UseAlternativeUserIdentification,
                         AllowSelfService = x.company.AllowSelfService,
                         ValidateEmailDomain = x.customerSsoDetail.ValidateEmailDomain,
                         SSOPasswordGeneration = x.customerSsoDetail.SSOPasswordGeneration
                     }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the alternative user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns alternative userId
        /// </returns>
        public DataSet GetAlternativeUserId(int userId)
        {
            const string sql = "SELECT CustomerSSODetail.Code, AppUser.SAMLSubject FROM  AppUser,CustomerSSODetail  WHERE  CustomerSSODetail.CompID =AppUser.CompID AND AppUser.UserID=@UserId";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@UserId", userId);
                return objDb.ExecuteDataSet(sql);
            }
        }

        /// <summary>
        /// Edits the specified customer sso.
        /// </summary>
        /// <param name="customerSso">The customer sso.</param>
        public void Edit(CustomerSSODetail customerSso)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                if (customerSso.CompID <= 0) return;
                var sso = ctx.CustomerSSODetails.FirstOrDefault(s => s.CompID == customerSso.CompID);
                if (sso == null) return;
                sso.SSOID = customerSso.SSOID;
                sso.CompID = customerSso.CompID;
                sso.SSOStatus = customerSso.SSOStatus;
                sso.AllowAutoAccCreation = customerSso.AllowAutoAccCreation;
                sso.CheckUserLimit = customerSso.CheckUserLimit;
                sso.PartnerIdPID = customerSso.PartnerIdPID;
                sso.Code = customerSso.Code;
                sso.UrlCode = customerSso.UrlCode;
                sso.UseAlternativeUserIdentification = customerSso.UseAlternativeUserIdentification;
                sso.FullSSOURL = customerSso.FullSSOURL;
                sso.ServerDetailType = customerSso.ServerDetailType;
                sso.ValidateEmailDomain = customerSso.ValidateEmailDomain;
                sso.SSOPasswordGeneration = customerSso.SSOPasswordGeneration;
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Adds the specified customer sso.
        /// </summary>
        /// <param name="customerSso">The customer sso.</param>
        public void Add(CustomerSSODetail customerSso)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                ctx.CustomerSSODetails.Add(customerSso);
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Gets the identifier.
        /// </summary>
        /// <returns>
        /// Returns maximum ipaddress Id 
        /// </returns>
        public int GetMaximumId()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.CustomerSSODetails.Max(x => (int?)x.SSOID) ?? 0;
            }
        }

        /// <summary>
        /// Gets the sso identifier by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns ssoid
        /// </returns>
        public int GetSsoIdByCompanyId(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.CustomerSSODetails.Where(c => c.CompID.Equals(companyId)).Select(c => c.SSOID).FirstOrDefault();
            }
        }

        /// <summary>
        /// Deletes the SSOSAML data.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteSsoDataPrefixByCompanyId(ICollection<int> companyIds)
        {
            const string sqlSsosamlData = "DELETE FROM SSOSAMLData where SSOID in (select SSOID from CustomerSSODetail where CompID  IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlSsosamlData, param));
            }
        }

        /// <summary>
        /// Deletes the publisher SSOURLPrefix data.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeletePublisherSsoUrlPrefixByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQueryPublisherSsourlPrefix = "DELETE FROM PublisherSSOURLPrefix where SSOID in (select SSOID from CustomerSSODetail where CompID  IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQueryPublisherSsourlPrefix, param));
            }
        }

        /// <summary>
        /// Deletes the publisher SSOURLPrefix data.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteCompanySsoDataByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQueryCompanySsosamlData = "DELETE FROM CompanySSOSAMLData WHERE CompID IN ({0})";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQueryCompanySsosamlData, param));
            }
        }

        /// <summary>
        /// Deletes by company sso details identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void Delete(ICollection<int> companyIds)
        {
            const string sqlQuery = "DELETE FROM CustomerSSODetail WHERE CompID IN ({0})";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Gets the sso data by email suffix.
        /// </summary>
        /// <param name="emailSuffix">The email suffix.</param>
        /// <param name="companyCode">The company code.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        public DataSet GetSsoDataByEmailSuffix(ICollection<string> emailSuffix, string companyCode)
        {
            if (emailSuffix != null && emailSuffix.Count > 0)
            {
                var sqlQuery = new StringBuilder();
                sqlQuery.Append("SELECT C.CompID, C.CompanyType, ISNULL(CSD.UseAlternativeUserIdentification,0) AS UseAlternativeUserIdentification, ISNULL(CSD.ValidateEmailDomain,0 ) AS ValidateEmailDomain FROM CustomerSSODetail CSD ");
                sqlQuery.Append("INNER JOIN Company C ON C.CompID=CSD.CompID ");
                sqlQuery.Append("INNER JOIN CustomerEmailSuffix E ON C.CompID=E.CompID ");
                sqlQuery.Append("WHERE C.MarkDeleted <> 'Y' AND E.EmailSuffix IN ({0}) AND C.SubscriptionType=@SubscriptionType ");
                sqlQuery.Append("AND C.Contract_Start <= CONVERT(DATETIME,CONVERT(VARCHAR(10),GETDATE(),101),101) AND (C.Contract_End IS NULL OR CAST(CONVERT(VARCHAR(10), C.Contract_End, 101) AS DATETIME) >= CAST(CONVERT(VARCHAR(10), GETDATE(), 101) AS DATETIME)) ");
                if (!string.IsNullOrWhiteSpace(companyCode))
                {
                    sqlQuery.Append("AND CSD.Code=@CompanyCode");
                }
                using (var db = new DatabaseHelper(ConnectionString))
                {
                    var param = db.AddParameters("e", emailSuffix, DbType.AnsiString);
                    db.AddParameter("@SubscriptionType", SubscriptionTypeCode.Sso, DbType.AnsiString);
                    if (!string.IsNullOrWhiteSpace(companyCode))
                    {
                        db.AddParameter("@CompanyCode", companyCode, DbType.AnsiString);
                    }
                    return db.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, sqlQuery.ToString(), param));
                }
            }
            return null;
        }

        /// <summary>
        /// Gets the sso data by code.
        /// </summary>
        /// <param name="companyCode">The company code.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        public DataSet GetSsoDataByCode(string companyCode)
        {
            if (!string.IsNullOrWhiteSpace(companyCode))
            {
                var sqlQuery = new StringBuilder();
                sqlQuery.Append("SELECT C.CompID, C.CompanyType, ISNULL(CSD.UseAlternativeUserIdentification,0) AS UseAlternativeUserIdentification, ISNULL(CSD.ValidateEmailDomain,0 ) AS ValidateEmailDomain FROM CustomerSSODetail CSD ");
                sqlQuery.Append("INNER JOIN Company C ON C.CompID=CSD.CompID ");
                sqlQuery.Append("WHERE C.MarkDeleted <> 'Y' AND CSD.Code=@CompanyCode AND C.SubscriptionType=@SubscriptionType ");
                sqlQuery.Append("AND C.Contract_Start <= CONVERT(DATETIME,CONVERT(VARCHAR(10),GETDATE(),101),101) AND (C.Contract_End IS NULL OR CAST(CONVERT(VARCHAR(10), C.Contract_End, 101) AS DATETIME) >= CAST(CONVERT(VARCHAR(10), GETDATE(), 101) AS DATETIME))");
                using (var db = new DatabaseHelper(ConnectionString))
                {
                    db.AddParameter("@CompanyCode", companyCode, DbType.AnsiString);
                    db.AddParameter("@SubscriptionType", SubscriptionTypeCode.Sso, DbType.AnsiString);
                    return db.ExecuteDataSet(sqlQuery.ToString());
                }
            }
            return null;
        }

        /// <summary>
        /// Gets the sso data by ip addresses.
        /// </summary>
        /// <param name="ipAddresses">The ip addresses.</param>
        /// <param name="companyCode">The company code.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        public DataSet GetSsoDataByIpAddresses(ICollection<string> ipAddresses, string companyCode)
        {
            if (ipAddresses != null && ipAddresses.Count > 0)
            {
                var sqlQuery = new StringBuilder();
                sqlQuery.Append("SELECT C.CompID, C.CompanyType, ISNULL(CSD.UseAlternativeUserIdentification,0) AS UseAlternativeUserIdentification, ISNULL(CSD.ValidateEmailDomain,0 ) AS ValidateEmailDomain FROM CustomerSSODetail CSD ");
                sqlQuery.Append("INNER JOIN Company C ON C.CompID=CSD.CompID ");
                sqlQuery.Append("INNER JOIN CustomerIP P ON C.CompID=P.CompID ");
                sqlQuery.Append("WHERE C.MarkDeleted <> 'Y' AND P.IPAddress IN ({0}) AND C.SubscriptionType=@SubscriptionType ");
                sqlQuery.Append("AND C.Contract_Start <= CONVERT(DATETIME,CONVERT(VARCHAR(10),GETDATE(),101),101) AND (C.Contract_End IS NULL OR CAST(CONVERT(VARCHAR(10), C.Contract_End, 101) AS DATETIME) >= CAST(CONVERT(VARCHAR(10), GETDATE(), 101) AS DATETIME)) ");
                if (!string.IsNullOrWhiteSpace(companyCode))
                {
                    sqlQuery.Append("AND CSD.Code=@CompanyCode");
                }
                using (var db = new DatabaseHelper(ConnectionString))
                {
                    var param = db.AddParameters("p", ipAddresses, DbType.AnsiString);
                    db.AddParameter("@SubscriptionType", SubscriptionTypeCode.Sso, DbType.AnsiString);
                    if (!string.IsNullOrWhiteSpace(companyCode))
                    {
                        db.AddParameter("@CompanyCode", companyCode, DbType.AnsiString);
                    }
                    return db.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, sqlQuery.ToString(), param));
                }
            }
            return null;
        }

        /// <summary>
        /// Gets the subnet mask.
        /// </summary>
        /// <param name="companyCode">The company code.</param>
        /// <returns>
        /// Returns subnet masks
        /// </returns>
        public DataSet GetSubnetMask(string companyCode)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT C.CompID, P.IPAddress, C.CompanyType, ISNULL(CSD.UseAlternativeUserIdentification,0) AS UseAlternativeUserIdentification, ISNULL(CSD.ValidateEmailDomain,0 ) AS ValidateEmailDomain FROM CustomerSSODetail CSD ");
            sqlQuery.Append("INNER JOIN Company C ON C.CompID=CSD.CompID ");
            sqlQuery.Append("INNER JOIN CustomerIP P ON C.CompID=P.CompID ");
            sqlQuery.Append("WHERE C.MarkDeleted <> 'Y' AND LEN(P.IPAddress) > 15 AND C.SubscriptionType=@SubscriptionType ");
            sqlQuery.Append("AND C.Contract_Start <= CONVERT(DATETIME,CONVERT(VARCHAR(10),GETDATE(),101),101) AND (C.Contract_End IS NULL OR CAST(CONVERT(VARCHAR(10), C.Contract_End, 101) AS DATETIME) >= CAST(CONVERT(VARCHAR(10), GETDATE(), 101) AS DATETIME)) ");
            if (!string.IsNullOrWhiteSpace(companyCode))
            {
                sqlQuery.Append("AND CSD.Code=@CompanyCode");
            }
            using (var db = new DatabaseHelper(ConnectionString))
            {
                db.AddParameter("@SubscriptionType", SubscriptionTypeCode.Sso, DbType.AnsiString);
                if (!string.IsNullOrWhiteSpace(companyCode))
                {
                    db.AddParameter("@CompanyCode", companyCode, DbType.AnsiString);
                }
                return db.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Determines whether URL code exists or not.
        /// </summary>
        /// <param name="urlCode">The URL code.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        ///  Returns true if URL code exists otherwise false.
        /// </returns>
        
        public bool IsUrlCodeExists(string urlCode, int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.CustomerSSODetails.Join(ctx.Companies, sso => sso.CompID, c => c.CompID, (sso, c) => new { Sso = sso, Company = c }).Where(data => data.Company.CompID != companyId && data.Sso.UrlCode.Equals(urlCode) && data.Company.MarkDeleted.Equals(DeleteStatus.No)).Count() > 0;
            }
        }

        /// <summary>
        /// Gets the sso data by URL code.
        /// </summary>
        /// <param name="urlCode">The URL code.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        public DataSet GetSsoDataByUrlCode(string urlCode)
        {
            if (!string.IsNullOrWhiteSpace(urlCode))
            {
                var sqlQuery = new StringBuilder();
                sqlQuery.Append("SELECT C.CompID, C.CompanyType FROM CustomerSSODetail CSD ");
                sqlQuery.Append("INNER JOIN Company C ON C.CompID=CSD.CompID ");
                sqlQuery.Append("WHERE C.MarkDeleted <> 'Y' AND CSD.UrlCode=@UrlCode AND C.SubscriptionType=@SubscriptionType ");
                sqlQuery.Append("AND C.Contract_Start <= CONVERT(DATETIME,CONVERT(VARCHAR(10),GETDATE(),101),101) AND (C.Contract_End IS NULL OR CAST(CONVERT(VARCHAR(10), C.Contract_End, 101) AS DATETIME) >= CAST(CONVERT(VARCHAR(10), GETDATE(), 101) AS DATETIME)) ");
                using (var db = new DatabaseHelper(ConnectionString))
                {
                    db.AddParameter("@UrlCode", urlCode, DbType.AnsiString);
                    db.AddParameter("@SubscriptionType", SubscriptionTypeCode.Sso, DbType.AnsiString);
                    return db.ExecuteDataSet(sqlQuery.ToString());
                }
            }
            return null;
        }

        #endregion
    }
}
