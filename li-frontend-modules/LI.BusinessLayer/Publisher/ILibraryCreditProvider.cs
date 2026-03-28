using LI.Model.BusinessModel.Publisher;
using System.Collections.Generic;

namespace LI.BusinessLayer.Publisher
{
    /// <summary>
    /// Interface for the library credit provider.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface ILibraryCreditProvider : IBusinessBase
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

        #endregion
    }
}
