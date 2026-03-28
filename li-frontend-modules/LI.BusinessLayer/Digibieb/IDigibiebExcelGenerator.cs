using LI.Model.BusinessModel.Digibieb;
using System.Collections.Generic;

namespace LI.BusinessLayer.Digibieb
{
    /// <summary>
    /// Interface for the  digibieb excel generator.
    /// </summary>
    public interface IDigibiebExcelGenerator : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Exports the books.
        /// </summary>
        /// <returns>
        /// Return byte array of books data.
        /// </returns>
        byte[] Export();

        /// <summary>
        /// Gets or sets the excel data.
        /// </summary>
        /// <value>
        /// The excel data.
        /// </value>
        ICollection<DigibiebBook> ExcelData { get; }

        /// <summary>
        /// Gets or sets the header.
        /// </summary>
        /// <value>
        /// The header.
        /// </value>
        IDictionary<string, string> Header { get; }


        /// <summary>
        /// Resets this instance.
        /// </summary>
        void Reset();

        #endregion
    }
}
