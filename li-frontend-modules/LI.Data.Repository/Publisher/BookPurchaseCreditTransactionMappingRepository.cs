using LI.Data.Framework;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace LI.Data.Repository.Publisher
{
    /// <summary>
    /// Book purchase credit transaction mapping repository class
    /// </summary>
    /// <seealso cref="RepositoryBase" />
    /// <seealso cref="IBookPurchaseCreditTransactionMappingRepository" />
    public class BookPurchaseCreditTransactionMappingRepository : RepositoryBase, IBookPurchaseCreditTransactionMappingRepository
    {
        #region Methods

        /// <summary>
        /// Adds the specified book purchase credit transaction mapping.
        /// </summary>
        /// <param name="bookPurchaseCreditTransactionMapping">The book purchase credit transaction mapping.</param>
        public void Add(Entity.BookPurchaseCreditTransactionMapping bookPurchaseCreditTransactionMapping)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                if (bookPurchaseCreditTransactionMapping != null)
                {
                    ctx.BookPurchaseCreditTransactionMappings.Add(bookPurchaseCreditTransactionMapping);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Deletes the book purchase credit transaction mapping by company ids.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompanyIds(ICollection<int> companyIds)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("DELETE BookPurchaseCreditTransactionMapping FROM BookPurchaseCreditTransactionMapping ");
            sqlQuery.Append("INNER JOIN LibraryCreditTransaction ON LibraryCreditTransaction.Id = BookPurchaseCreditTransactionMapping.LibraryCreditTransactionId ");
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
