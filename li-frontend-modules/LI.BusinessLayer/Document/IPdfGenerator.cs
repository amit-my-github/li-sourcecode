using LI.Model.BusinessModel.Documents;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Interface for the pdf generator.
    /// </summary>
    public interface IPdfGenerator : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the PDF.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns the pdf response</returns>
        PdfResponse GetPdf(PdfRequest request);

        #endregion
    }
}