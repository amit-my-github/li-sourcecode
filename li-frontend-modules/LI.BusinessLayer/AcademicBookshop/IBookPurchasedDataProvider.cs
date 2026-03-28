using System.Collections.Generic;
using System.Data;

namespace LI.BusinessLayer.AcademicBookshop
{
    /// <summary>
    /// Interface for the book purchased data provider.
    /// </summary>
    public interface IBookPurchasedDataProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the book data.
        /// </summary>
        /// <param name="month">The month.</param>
        /// <param name="year">The year.</param>
        /// <param name="publishers">The publishers.</param>
        /// <returns>
        /// Returns the book data.
        /// </returns>
        DataSet GetBookData(int month, int year, ICollection<string> publishers);

        #endregion
    }
}
