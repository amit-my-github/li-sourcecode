using LI.Model.BusinessModel.Dossier;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Interface for dossier preview provider
    /// </summary>
    public interface IDossierPreviewProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the preview.
        /// </summary>
        /// <param name="dossierPreviewRequest">The dossier preview request.</param>
        /// <returns>Returns the dossier preview</returns>
        DossierPreviewResponse GetPreview(DossierPreviewRequest dossierPreviewRequest);

        #endregion
    }
}