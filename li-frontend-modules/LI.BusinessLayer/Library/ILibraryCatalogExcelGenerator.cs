using LI.Model.BusinessModel.Library;

namespace LI.BusinessLayer.Library
{
    /// <summary>
    /// Interface for the library catalog excel generator.
    /// </summary>
    public interface ILibraryCatalogExcelGenerator : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Exports library catalog data for the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the status.
        /// </returns>
        string Export(LibraryCatalogExportRequest request);

        #endregion
    }
}
