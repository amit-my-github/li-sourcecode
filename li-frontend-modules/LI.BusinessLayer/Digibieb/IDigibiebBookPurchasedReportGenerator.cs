using LI.Model.BusinessModel.Digibieb;
using System.Collections.Generic;
using System.Data;

namespace LI.BusinessLayer.Digibieb
{

    /// <summary>
    /// Interface for the digibieb book purchased report generator.
    /// </summary>

    public interface IDigibiebBookPurchasedReportGenerator : IBusinessBase
    {
        
        #region Methods

        /// <summary>
        /// Exports the books.
        /// </summary>
        /// <param name="purchasedBooks">The purchased books.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <returns>
        /// Return byte array of books data.
        /// </returns>
        byte[] ExportToExcel(DataSet purchasedBooks, string cultureCode);

        /// <summary>
        /// Exports to CSV.
        /// </summary>
        /// <param name="purchasedBooks">The purchased books.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        string ExportToCsv(ICollection<LibraryBookPurchasedReportDetails> purchasedBooks);
        
        #endregion
    }
}
