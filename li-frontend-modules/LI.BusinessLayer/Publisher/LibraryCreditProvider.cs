using LI.Data.Repository.Publisher;
using LI.Model.BusinessModel.Publisher;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;

namespace LI.BusinessLayer.Publisher
{
    /// <summary>
    /// Library credit provider class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="ILibraryCreditProvider" />
    public class LibraryCreditProvider : BusinessBase, ILibraryCreditProvider
    {
        #region Member variables        

        /// <summary>
        /// The library credit repository.
        /// </summary>
        private readonly ILibraryCreditRepository _libraryCreditRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LibraryCreditProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="libraryCreditRepository">The library credit repository.</param>
        public LibraryCreditProvider(string subSiteCode, ILibraryCreditRepository libraryCreditRepository)
        {
            _libraryCreditRepository = libraryCreditRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods     

        /// <summary>
        /// Gets the library credits.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="publisher">The publisher.</param>
        /// <returns>
        /// Returns the library credits.
        /// </returns>
        public ICollection<LibraryCredit> GetLibraryCredits(int companyId, string publisher)
        {
            if (companyId > 0 && !string.IsNullOrWhiteSpace(publisher))
            {
                var libraryCredits = new List<LibraryCredit>();
                _libraryCreditRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var libraryCreditDetail = _libraryCreditRepository.GetLibraryCredits(companyId, publisher);
                var remainingCredits = _libraryCreditRepository.GetUsedLibraryCredits(companyId, publisher);
                if (libraryCreditDetail != null && libraryCreditDetail.Count > 0)
                {
                    foreach (var items in libraryCreditDetail)
                    {
                        var libraryCredit = new LibraryCredit
                        {
                            BalanceAmount = items.Amount - System.Convert.ToDecimal(remainingCredits.Tables[0].AsEnumerable().Where(x => x.Field<long>("Id") == items.Id).Select(x => x.Field<decimal>("Amount")).FirstOrDefault()),
                            Id = items.Id,
                            Amount = items.Amount,
                            AddedBy = items.AddedBy,
                            CompanyId = items.CompanyId,
                            EndDate = items.EndDate,
                            StartDate = items.StartDate,
                            IsEnabled = items.IsEnabled,
                            IsUsed = items.IsUsed
                        };
                        libraryCredits.Add(libraryCredit);
                    }
                }
                return libraryCredits;
            }
            return new List<LibraryCredit>();
        }

        #endregion
    }
}