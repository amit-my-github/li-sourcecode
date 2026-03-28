using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using System.Text;


namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Knowhow customer integration repository class
    /// </summary>
    public class KnowhowCustomerIntegrationRepository : RepositoryBase, IKnowhowCustomerIntegrationRepository
    {
        #region Methods

        /// <summary>
        /// Gets the knowhow customer integration list.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns List of knowhow customer integration
        /// </returns>
        public List<KnowhowCustomerIntegrationDTO> GetDataByCompanyId(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var q = from i in ctx.KnowhowCustomerIntegrations
                        join c in ctx.KnowhowCustomers on i.KnowhowCustomerId equals c.Id
                        join l in ctx.KnowhowLibrarySystems on i.KnowhowLibrarySystemId equals l.Id
                        where c.CompanyId == companyId && !c.MarkDeleted
                        select new KnowhowCustomerIntegrationDTO { Id = i.Id, AccountName = i.AccountName, AccountPassword = i.AccountPassword, KnowhowLibrarySystemId = i.KnowhowLibrarySystemId, RemotePath = i.RemotePath, CustomerBaseUrl = i.CustomerBaseUrl, AccessCode = i.AccessCode, IsActive = i.IsActive, Priority = i.Priority, Threshold = i.Threshold, LibrarySystemName = l.Name, KnowhowCustomerId = i.KnowhowCustomerId };
                return q.ToList();
            }
        }

        /// <summary>
        /// Saves the knowhow customer integration.
        /// </summary>
        /// <param name="knowhowCustomerIntegrationList">The knowhow customer integration list.</param>
        public void Save(List<KnowhowCustomerIntegration> knowhowCustomerIntegrationList)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                if (knowhowCustomerIntegrationList != null && knowhowCustomerIntegrationList.Count > 0)
                {
                    ctx.KnowhowCustomerIntegrations.AddRange(knowhowCustomerIntegrationList);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Updates the knowhow customer integration.
        /// </summary>
        /// <param name="knowhowCustomerIntegrationList">The knowhow customer integration list.</param>
        public void Update(List<KnowhowCustomerIntegration> knowhowCustomerIntegrationList)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                foreach (var knowhowCustomerIntegration in knowhowCustomerIntegrationList)
                {
                    var data = ctx.KnowhowCustomerIntegrations.FirstOrDefault(item => item.KnowhowCustomerId == knowhowCustomerIntegration.KnowhowCustomerId && item.Id == knowhowCustomerIntegration.Id);
                    if (data != null)
                    {
                        data.KnowhowCustomerId = knowhowCustomerIntegration.KnowhowCustomerId;
                        data.KnowhowLibrarySystemId = knowhowCustomerIntegration.KnowhowLibrarySystemId;
                        data.AccountName = knowhowCustomerIntegration.AccountName;
                        data.AccountPassword = knowhowCustomerIntegration.AccountPassword;
                        data.RemotePath = knowhowCustomerIntegration.RemotePath;
                        data.CustomerBaseUrl = knowhowCustomerIntegration.CustomerBaseUrl;
                        data.Priority = knowhowCustomerIntegration.Priority;
                        data.Threshold = knowhowCustomerIntegration.Threshold;
                        data.IsActive = knowhowCustomerIntegration.IsActive;
                        data.AccessCode = knowhowCustomerIntegration.AccessCode;

                    }
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Updates the knowhow status.
        /// </summary>
        /// <param name="companyId">The companyId.</param>
        public void DeactivateKnowhowStatus(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var knowHowCustomers = (from knowhowCustomers in ctx.KnowhowCustomers
                                        join knowhowIntegrations in ctx.KnowhowCustomerIntegrations on knowhowCustomers.Id equals knowhowIntegrations.KnowhowCustomerId
                                        where knowhowCustomers.CompanyId == companyId && knowhowIntegrations.IsActive.Equals(true)
                                        select knowhowIntegrations).ToList();
                if (knowHowCustomers.Count > 0)
                {
                    foreach (var knowhowCustomer in knowHowCustomers)
                    {
                        var data = ctx.KnowhowCustomerIntegrations.FirstOrDefault(item => item.Id == knowhowCustomer.Id);
                        if (data != null)
                        {
                            data.IsActive = false;
                        }
                        ctx.SaveChanges();
                    }
                }
            }
        }

        /// <summary>
        /// Automatically deactivated the know how content which company has expired.
        /// </summary>
        /// <returns>
        /// Returns list of company details which is expire.
        /// </returns>
        public ICollection<CompanyDTO> DeactivateKnowhow()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var baselineDate = DateTime.Now.AddDays(-1);
                var deactivateKnowhow = new Collection<CompanyDTO>();
                var knowHowCustomers = (from knowhowCustomers in ctx.KnowhowCustomers
                                        join knowhowIntegrations in ctx.KnowhowCustomerIntegrations on knowhowCustomers.Id equals knowhowIntegrations.KnowhowCustomerId
                                        join company in ctx.Companies on knowhowCustomers.CompanyId equals company.CompID
                                        where company.Contract_End <= baselineDate && knowhowIntegrations.IsActive.Equals(true)
                                        select new CompanyDTO { MaxUsers = knowhowIntegrations.Id, Name = company.Name, CompID = company.CompID }).ToList();
                if (knowHowCustomers.ToList().Count > 0)
                {
                    foreach (var knowhowCustomer in knowHowCustomers)
                    {
                        var data = ctx.KnowhowCustomerIntegrations.FirstOrDefault(item => item.Id == knowhowCustomer.MaxUsers);
                        if (data != null)
                        {
                            data.IsActive = false;
                        }
                        ctx.SaveChanges();
                        deactivateKnowhow.Add(new CompanyDTO
                        {
                            Name = knowhowCustomer.Name,
                            CompID = knowhowCustomer.CompID
                        });
                    }
                }
                return deactivateKnowhow;
            }
        }

        /// <summary>
        /// Gets the publisher email.
        /// </summary>
        /// <param name="publisher">The publisher.</param>
        /// <returns>
        /// Returns publisher email
        /// </returns>
        public DataSet GetPublisherInfo(string publisher)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT Company.BillingEmailAddress,Company.BillingMethod,ISNULL(Language.CultureCode,'" + Core.Common.Constants.CultureCode.DutchNetherlands + "') AS DefaultLanguage ");
            sqlQuery.Append("From Company INNER JOIN Publishers ON Company.PublisherID = Publishers.ID ");
            sqlQuery.Append("LEFT OUTER JOIN CompanyLanguageAccess ON Company.CompID  = CompanyLanguageAccess.CompanyId  AND CompanyLanguageAccess.IsDefault=1 ");
            sqlQuery.Append("LEFT OUTER JOIN Language ON CompanyLanguageAccess.LanguageId = Language.Id ");
            sqlQuery.Append("WHERE Company.MarkDeleted='" + Core.Common.Constants.DeleteStatus.No + "' AND Company.IsPublisher=1  AND Publishers.Status='Y' AND  Publishers.Name=@publisher ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@publisher", publisher, DbType.AnsiString);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Deletes the knowhow customer integration.
        /// </summary>
        /// <param name="knowhowCustomerIntegrationIds">The knowhow customer integration ids.</param>
        public void Delete(List<int> knowhowCustomerIntegrationIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                foreach (var id in knowhowCustomerIntegrationIds)
                {
                    var data = ctx.KnowhowCustomerIntegrations.FirstOrDefault(item => item.Id == id);
                    if (data != null)
                    {
                        ctx.KnowhowCustomerIntegrations.Remove(data);
                    }
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Gets the library knowhow detail.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="knowhowLiLibrarySystemName">Name of the knowhow li library system.</param>
        /// <returns>
        /// Returns Knowhow customer integration dto
        /// </returns>
        public KnowhowCustomerIntegrationDTO GetLibraryKnowhowDetail(int companyId, string knowhowLiLibrarySystemName)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.KnowhowCustomerIntegrations
                    .Join(ctx.KnowhowCustomers, kci => kci.KnowhowCustomerId, kc => kc.Id, (kci, kc) => new { KnowhowCustomerIntegration = kci, KnowhowCustomer = kc })
                    .Join(ctx.KnowhowLibrarySystems, kci => kci.KnowhowCustomerIntegration.KnowhowLibrarySystemId, kls => kls.Id, (kci, kls) => new { KnowhowCustomerIntegration = kci, KnowhowLibrarySystem = kls })
                    .Where(item => item.KnowhowLibrarySystem.Name == knowhowLiLibrarySystemName && item.KnowhowCustomerIntegration.KnowhowCustomer.CompanyId == companyId && item.KnowhowCustomerIntegration.KnowhowCustomerIntegration.IsActive && !item.KnowhowCustomerIntegration.KnowhowCustomer.MarkDeleted)
                    .Select(item => new KnowhowCustomerIntegrationDTO
                    {
                        AccountName = item.KnowhowCustomerIntegration.KnowhowCustomerIntegration.AccountName,
                        AccountPassword = item.KnowhowCustomerIntegration.KnowhowCustomerIntegration.AccountPassword,
                        RemotePath = item.KnowhowCustomerIntegration.KnowhowCustomerIntegration.RemotePath
                    }).FirstOrDefault();
            }
        }

        #endregion
    }
}