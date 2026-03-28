using System.Collections.Generic;
using System.Data;

namespace LI.BusinessLayer.AcademicBookshop
{
    /// <summary>
    /// Interface for the book purchased report generator.
    /// </summary>
    public interface IBookPurchasedReportGenerator : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Exports the books.
        /// </summary>
        /// <param name="purchasedBooks">The purchased books.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <param name="fileName">Name of the file.</param>
        /// <returns>
        /// Return byte array of books data.
        /// </returns>
        byte[] ExportToExcel(DataSet purchasedBooks, string cultureCode, string fileName);

        /// <summary>
        /// Exports the books for Wolters kluwer.
        /// </summary>
        /// <param name="purchasedBooks">The purchased books.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <param name="fileName">Name of the file.</param>
        /// <param name="publishers">The publishers.</param>
        /// <returns>Returns the byte array of books data.</returns>
        byte[] WoltersKluwerExport(DataSet purchasedBooks, string cultureCode, string fileName, ICollection<string> publishers);

        #endregion
    }
}
