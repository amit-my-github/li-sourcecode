using LI.Data.Framework;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace LI.Data.Repository.Publisher
{
    /// <summary>
    /// Library credit transaction repository class
    /// </summary>
    /// <seealso cref="RepositoryBase" />
    /// <seealso cref="ILibraryCreditTransactionRepository" />
    public class LibraryCreditTransactionRepository : RepositoryBase, ILibraryCreditTransactionRepository
    {
        #region Methods

        /// <summary>
        /// Adds the specified library credit transaction.
        /// </summary>
        /// <param name="libraryCreditTransaction">The library credit transaction.</param>
        public long Add(Entity.LibraryCreditTransaction libraryCreditTransaction)
        {
            long id = 0;
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                if (libraryCreditTransaction != null)
                {
                    libraryCreditTransaction.TransactionDate = DateTime.Now;
                    ctx.LibraryCreditTransactions.Add(libraryCreditTransaction);
                    ctx.SaveChanges();
                    id = libraryCreditTransaction.Id;
                }
            }
            return id;
        }

        /// <summary>
        /// Gets the amount.
        /// </summary>
        /// <param name="libraryCreditId">The library credit identifier.</param>
        /// <returns>
        /// Returns the amount.
        /// </returns>
        public ICollection<decimal> GetTransactionAmounts(long libraryCreditId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.LibraryCreditTransactions.Where(x => x.LibraryCreditId == libraryCreditId).Select(x => x.Amount).ToList();
            }
        }

        /// <summary>
        /// Deletes the library credit transaction by company ids.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompanyIds(ICollection<int> companyIds)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("DELETE LibraryCreditTransaction FROM LibraryCreditTransaction ");
            sqlQuery.Append("INNER JOIN LibraryCredit ON LibraryCredit.id = LibraryCreditTransaction.LibraryCreditId ");
            sqlQuery.Append("WHERE LibraryCredit.CompanyId in ({0}) ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery.ToString(), param));
            }
        }

        #endregion
    }
}
