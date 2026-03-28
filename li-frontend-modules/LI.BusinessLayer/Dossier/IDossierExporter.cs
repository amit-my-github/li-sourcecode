using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.SearchV2;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Interface for the dossier exporter.
    /// </summary>
    public interface IDossierExporter : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Exports the specified request.
        /// </summary>
        /// <param name="dossierPdfExportRequest">The dossier PDF export request.</param>
        /// <returns>Returns the status after exporting dossier.</returns>
        string Export(DossierPdfExportRequest dossierPdfExportRequest);

        /// <summary>
        /// Gets the documents.
        /// </summary>
        /// <param name="dossierPdfExportRequest">The dossier PDF export request.</param>
        /// <returns>
        /// Returns documents for sending news letter
        /// </returns>
        SearchResponse GetDocumentsForNewsletter(DossierPdfExportRequest dossierPdfExportRequest);

        /// <summary>
        /// Gets the dossier data for PDF request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="searchResponse">The search response.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns dossier data for pdf request.
        /// </returns>
        FileGenerator.DossierData GetDossierDataForPdfRequest(DossierPdfExportRequest request, SearchResponse searchResponse, int companyId);

        #endregion
    }
}
