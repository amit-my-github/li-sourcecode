using LI.Data.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Text;

namespace LI.Data.Repository.Publisher
{
    /// <summary>
    /// Book credit repository class
    /// </summary>
    /// <seealso cref="RepositoryBase" />
    /// <seealso cref="ILibraryCreditRepository" />
    public class LibraryCreditRepository : RepositoryBase, ILibraryCreditRepository
    {
        #region Methods

        /// <summary>
        /// Adds the specified library credit.
        /// </summary>
        /// <param name="libraryCredit">The library credit.</param>
        public void Add(Entity.LibraryCredit libraryCredit)
        {
            if (libraryCredit != null)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    libraryCredit.DateCreated = DateTime.Now;
                    ctx.LibraryCredits.Add(libraryCredit);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Changes the status.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="isEnabled">if set to <c>true</c> is enabled.</param>
        /// <param name="companyId">The company identifier.</param>
        public void ChangeStatus(long id, bool isEnabled, int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var libraryCredit = ctx.LibraryCredits.FirstOrDefault(x => x.Id == id && x.CompanyId == companyId);
                if (libraryCredit != null)
                {
                    libraryCredit.IsEnabled = isEnabled;
                    libraryCredit.DateModified = DateTime.Now;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the library credits.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="publisher">The publisher.</param>
        /// <returns>
        /// Returns the library credits.
        /// </returns>
        public ICollection<Entity.LibraryCredit> GetLibraryCredits(int companyId, string publisher)
        {
            List<Entity.LibraryCredit> libraryCredits = null;
            if (companyId > 0 && !string.IsNullOrWhiteSpace(publisher))
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    libraryCredits = ctx.LibraryCredits.Where(x => x.CompanyId == companyId && x.Publisher == publisher).OrderByDescending(x => x.EndDate).ThenByDescending(x => x.StartDate).ToList();
                }
            }
            return libraryCredits;
        }

        /// <summary>
        /// Gets the on hand library credits.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="publisher">The publisher.</param>
        /// <returns>
        /// Returns the on hand library credits.
        /// </returns>
        public ICollection<Entity.LibraryCredit> GetOnHandLibraryCredits(int companyId, string publisher)
        {
            List<Entity.LibraryCredit> libraryCredits = null;
            if (companyId > 0 && !string.IsNullOrWhiteSpace(publisher))
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    libraryCredits = ctx.LibraryCredits.Where(x => x.CompanyId == companyId && x.Publisher == publisher && !x.IsUsed.HasValue && x.StartDate <= DbFunctions.TruncateTime(DateTime.Now) && x.EndDate >= DbFunctions.TruncateTime(DateTime.Now) && x.IsEnabled).OrderBy(x => x.EndDate).ThenBy(x => x.StartDate).ThenBy(x => x.DateCreated).ToList();
                }
            }
            return libraryCredits;
        }

        /// <summary>
        /// Updates the is-used field value.
        /// </summary>
        /// <param name="id">The identifier.</param>
        public void Update(long id)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var libraryCredit = ctx.LibraryCredits.FirstOrDefault(x => x.Id == id);
                if (libraryCredit != null)
                {
                    libraryCredit.IsUsed = true;
                    libraryCredit.DateModified = DateTime.Now;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the on hand library credits1.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="publisher">The publisher.</param>
        /// <returns>
        /// Returns Boolean
        /// </returns>
        public bool IsExistCreditOnOrder(int companyId, string publisher)
        {
            bool isExistCreditOnOrder = false;
            if (companyId > 0 && !string.IsNullOrWhiteSpace(publisher))
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    isExistCreditOnOrder = ctx.LibraryCredits.Count(x => x.CompanyId == companyId && x.Publisher == publisher && !x.IsUsed.HasValue && x.StartDate <= DbFunctions.TruncateTime(DateTime.Now) && x.EndDate >= DbFunctions.TruncateTime(DateTime.Now) && x.IsEnabled) > 0;
                }
            }
            return isExistCreditOnOrder;
        }

        /// <summary>
        /// Gets the remaining credit amount.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the remaining credit amount data.
        /// </returns>
        public DataSet GetRemainingCreditAmount(int companyId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT P.Publisher,SUM(ISNULL(P.Amount,0)) as Amount FROM ");
            sqlQuery.Append("(SELECT LibraryCredit.Publisher,Sum(LibraryCredit.Amount) - ISNULL((SELECT SUM(ISNULL(LibraryCreditTransaction.Amount, 0)) FROM LibraryCreditTransaction WHERE LibraryCreditId = LibraryCredit.Id),0) Amount FROM LibraryCredit ");
            sqlQuery.Append("WHERE CompanyId = @CompanyId AND (CONVERT(DATE, GETDATE()) >= StartDate AND CONVERT(DATE, GETDATE()) <= EndDate) AND IsEnabled = 1 AND IsUsed IS NULL ");
            sqlQuery.Append("AND Publisher NOT IN(select Publisher FROM BookContract WHERE CompanyId = @CompanyId) GROUP BY LibraryCredit.Publisher,LibraryCredit.Id  ) AS P GROUP BY P.Publisher ORDER BY  P.Publisher");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CompanyId", companyId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Deletes the library credit by company ids.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompanyIds(ICollection<int> companyIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var libraryCredits = ctx.LibraryCredits.Where(x => companyIds.Contains(x.CompanyId));
                foreach (var libraryCredit in libraryCredits)
                {
                    ctx.LibraryCredits.Remove(libraryCredit);
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Gets the used library credits.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="publisher">The publisher.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        public DataSet GetUsedLibraryCredits(int companyId, string publisher)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append(" SELECT LibraryCredit.Id, max(EndDate) AS Enddate, max(StartDate) AS Startdate, ISNULL((SELECT SUM(ISNULL(LibraryCreditTransaction.Amount, 0))FROM LibraryCreditTransaction ");
            sqlQuery.Append(" WHERE LibraryCreditId = LibraryCredit.Id), 0) Amount FROM LibraryCredit WHERE CompanyId = @CompanyId AND Publisher = @Publisher ");
            sqlQuery.Append(" AND Publisher NOT IN(select Publisher FROM BookContract WHERE CompanyId = @CompanyId) GROUP BY LibraryCredit.Id ORDER BY max(EndDate), max(StartDate) ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CompanyId", companyId);
                objDb.AddParameter("@Publisher", publisher, DbType.AnsiString);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }
        
        #endregion
    }
}
