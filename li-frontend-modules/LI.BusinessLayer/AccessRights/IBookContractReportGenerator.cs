using LI.Model.BusinessModel.Digibieb;
using System.Collections.Generic;

namespace LI.BusinessLayer.AccessRights
{

    /// <summary>
    /// Interface for the book contract report generator.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IBookContractReportGenerator : IBusinessBase
    {
        #region Method

        /// <summary>
        /// Gets the report file.
        /// </summary>
        /// <param name="bookContractDocuments">The book contract documents.</param>
        /// <param name="fileName">Name of the file.</param>
        /// <returns>
        /// Returns byte array.
        /// </returns>
        byte[] GetReportFile(ICollection<BookContractDocument> bookContractDocuments, string fileName);

        #endregion
    }
}
