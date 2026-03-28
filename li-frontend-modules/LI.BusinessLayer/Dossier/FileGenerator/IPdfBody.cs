using System;

namespace LI.BusinessLayer.Dossier.FileGenerator
{
    /// <summary>
    /// Interface for the PDF body.
    /// </summary>
    [CLSCompliant(false)]
    public interface IPdfBody : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the PDF body.
        /// </summary>
        /// <param name="dossier">The dossier.</param>
        /// <returns>Returns pdf body part</returns>
        string GetPdfBody(DossierData dossier);

        #endregion
    }
}