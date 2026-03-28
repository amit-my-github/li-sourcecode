using LI.Core.Extensions;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.Publisher
{
    /// <summary>
    /// Book contract repository class
    /// </summary>
    /// <seealso cref="RepositoryBase" />
    /// <seealso cref="IBookContractRepository" />
    public class BookContractRepository : RepositoryBase, IBookContractRepository
    {
        #region Methods

        /// <summary>
        /// Gets all book contracts.
        /// </summary>
        /// <returns>
        /// Returns all book contracts.
        /// </returns>
        public ICollection<Entity.BookContract> GetAll()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.BookContracts.Select(x => x).ToList();
            }
        }

        /// <summary>
        /// Gets the book contracts by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns list of book contract.
        /// </returns>
        public ICollection<Entity.BookContract> GetByCompanyId(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.BookContracts.Where(x => x.CompanyId == companyId).Select(x => x).ToList();
            }
        }

        /// <summary>
        /// Removes the book contracts.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        public void Remove(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var bookContracts = ctx.BookContracts.Where(x => x.CompanyId == companyId).ToList();
                if (bookContracts.HasItem())
                {
                    foreach (var bookContract in bookContracts)
                    {
                        ctx.BookContracts.Remove(bookContract);
                    }
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Adds the book contracts.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="bookContracts">The book contracts.</param>
        public void Add(int companyId, ICollection<Entity.BookContract> bookContracts)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                if (bookContracts != null && bookContracts.Count > 0)
                {
                    foreach (var bookContract in bookContracts)
                    {
                        bookContract.CompanyId = companyId;
                        ctx.BookContracts.Add(bookContract);
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Deletes the book contracts by company ids.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompanyIds(ICollection<int> companyIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var bookContracts = ctx.BookContracts.Where(x => companyIds.Contains(x.CompanyId));
                foreach (var bookContract in bookContracts)
                {
                    ctx.BookContracts.Remove(bookContract);
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Determines whether the book contract is exist.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="publisher">The publisher.</param>
        /// <returns>
        ///   <c>true</c> if the book contract is exist; otherwise, <c>false</c>.
        /// </returns>
        public bool IsExist(int companyId, string publisher)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                if (companyId > 0 && !string.IsNullOrWhiteSpace(publisher))
                {
                    return ctx.BookContracts.Count(x => x.CompanyId == companyId && x.Publisher == publisher) > 0;
                }
            }
            return false;
        }

        /// <summary>
        /// Determines whether [is access to book contract] [the specified access code ids].
        /// </summary>
        /// <param name="accessCodeIds">The access code ids.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns i list
        /// </returns>
        public ICollection<int?> AccessToBookContract(ICollection<int> accessCodeIds, int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.PublicationTitles
                .Join(ctx.Publishers, x => x.PublisherID, y => y.ID, (x, y) => new { PublicationTitles = x, Publishers = y })
                .Join(ctx.BookContracts, x => x.Publishers.Name, y => y.Publisher, (x, y) => new { Shared = x, BookContracts = y })
                .Where(item => item.BookContracts.CompanyId == companyId && accessCodeIds.Contains(item.Shared.PublicationTitles.AccessCodeID.Value))
                .Select(x => x.Shared.PublicationTitles.AccessCodeID).ToList();
            }
        }
        #endregion
    }
}
