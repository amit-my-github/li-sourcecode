using LI.Model.BusinessModel.Digibieb;
using System.Collections.Generic;

namespace LI.BusinessLayer.Digibieb
{
    /// <summary>
    /// Interface for the library book data mismatch excel generator.
    /// </summary>
    public interface ILibraryBookDataMismatchExcelGenerator : IBusinessBase
    {
        #region Properties


        /// <summary>
        /// Gets the library book mismatch data.
        /// </summary>
        /// <value>
        /// The library book mismatch data.
        /// </value>
        ICollection<LibraryBookDataMismatch> LibraryBookMismatchData { get; }

        /// <summary>
        /// Gets or sets the header.
        /// </summary>
        /// <value>
        /// The header.
        /// </value>
        IDictionary<string, string> Header { get; }

        #endregion

        #region Methods

        /// <summary>
        /// Generates excel.
        /// </summary>
        /// <returns>
        /// Return byte array of missing library book data.
        /// </returns>
        byte[] Generate();

        /// <summary>
        /// Resets all collection.
        /// </summary>
        void Reset();

        #endregion
    }
}
