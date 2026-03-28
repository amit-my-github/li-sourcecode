using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Knowhow customer repository class
    /// </summary>
    public class KnowhowCustomerRepository : RepositoryBase, IKnowhowCustomerRepository
    {
        #region Methods

        /// <summary>
        /// Gets the data by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns knowhow customer information
        /// </returns>
        public KnowhowCustomerDTO GetDataByCompanyId(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.KnowhowCustomers.Where(item => item.CompanyId == companyId && !item.MarkDeleted).Select(item => new KnowhowCustomerDTO { Id = item.Id, ContactPersonName = item.ContactPersonName, ContactPersonEmail = item.ContactPersonEmail, ContactPersonTelephone = item.ContactPersonTelephone, TechnicalPersonEmail = item.TechnicalPersonEmail, TechnicalPersonName = item.TechnicalPersonName, TechnicalPersonTelephone = item.TechnicalPersonTelephone, SyncProgramDownloadPath = item.SyncProgramDownloadPath }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Add the knowhow customer information.
        /// </summary>
        /// <param name="customerData">The customer data.</param>
        /// <returns>
        /// Returns the knowhow customer id of the saved data
        /// </returns>
        public int Add(KnowhowCustomer customerData)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                ctx.KnowhowCustomers.Add(customerData);
                ctx.SaveChanges();
                return customerData.Id;
            }
        }

        /// <summary>
        /// Updates the knowhow customer information.
        /// </summary>
        /// <param name="customerData">The customer data.</param>
        /// <returns>
        /// Returns customer knowhow id
        /// </returns>
        public int Update(KnowhowCustomer customerData)
        {
            int id = 0;
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var data = ctx.KnowhowCustomers.FirstOrDefault(item => item.CompanyId == customerData.CompanyId && !item.MarkDeleted);
                if (data != null)
                {
                    data.ContactPersonEmail = customerData.ContactPersonEmail;
                    data.ContactPersonName = customerData.ContactPersonName;
                    data.ContactPersonTelephone = customerData.ContactPersonTelephone;
                    data.TechnicalPersonName = customerData.TechnicalPersonName;
                    data.TechnicalPersonEmail = customerData.TechnicalPersonEmail;
                    data.TechnicalPersonTelephone = customerData.TechnicalPersonTelephone;
                    data.SyncProgramDownloadPath = customerData.SyncProgramDownloadPath;
                    data.DateModified = DateTime.Now;
                    ctx.SaveChanges();
                    id = data.Id;
                }
            }
            return id;
        }

        /// <summary>
        /// Deletes the knowhow customer information.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        public void DeleteByCompanyId(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var data = ctx.KnowhowCustomers.FirstOrDefault(item => item.CompanyId == companyId && !item.MarkDeleted);
                if (data != null)
                {
                    data.MarkDeleted = true;
                    data.DeletedOn= DateTime.Now;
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
            const string sqlQuery = "DELETE FROM KnowhowCustomer WHERE CompanyId IN ({0})";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Gets the knowhow customer identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns knowhow customer id
        /// </returns>
        public int GetIdByCompanyId(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.KnowhowCustomers.Where(item => item.CompanyId == companyId && !item.MarkDeleted).Select(data => data.Id).FirstOrDefault();
            }
        }

        /// <summary>
        /// Deletes the by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteByUserId(ICollection<int> userIds)
        {
            const string sqlQuery = "DELETE FROM KnowhowCustomer WHERE CompanyId IN(select CompID from AppUser where UserID IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)userIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Deletes the knowhow customer integration by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteKnowhowCustomerIntegrationByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQuery = "DELETE from KnowhowCustomerIntegration where KnowhowCustomerID in(select Id from KnowhowCustomer WHERE CompanyId  IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Deletes the by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteKnowhowCustomerIntegrationByUserId(ICollection<int> userIds)
        {
            const string sqlQuery = "DELETE from KnowhowCustomerIntegration where KnowhowCustomerID in(select Id from KnowhowCustomer WHERE CompanyId IN(select CompID from AppUser where UserID IN ({0})))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)userIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        #endregion
    }
}