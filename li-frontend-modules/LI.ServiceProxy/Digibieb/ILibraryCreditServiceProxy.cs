using LI.Model.BusinessModel.Publisher;
using System.Collections.Generic;

namespace LI.ServiceProxy.Digibieb
{
    /// <summary>
    /// Interface for the library credit service proxy.
    /// </summary>
    /// <seealso cref="IServiceProxyBase" />
    public interface ILibraryCreditServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the library credits.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="publisher">The publisher.</param>
        /// <returns>
        /// Returns the library credits.
        /// </returns>
        ICollection<LibraryCredit> GetLibraryCredits(int companyId, string publisher);

        /// <summary>
        /// Adds the specified library credit.
        /// </summary>
        /// <param name="libraryCredit">The library credit.</param>
        void ChangeStatus(LibraryCredit libraryCredit);

        /// <summary>
        /// Adds the specified library credit.
        /// </summary>
        /// <param name="libraryCredit">The library credit.</param>
        /// <returns>
        /// Returns the status.
        /// </returns>
        string Add(LibraryCredit libraryCredit);

        #endregion
    }
}
