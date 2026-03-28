using LI.Model.BusinessModel.Dossier;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Dossier filler Interface class
    /// </summary>
    public interface IDossierFiller : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Adds the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return the response
        /// </returns>
        AddDocumentInDossierResponse Add(SaveDocumentInDossierRequest request);

        #endregion
    }
}
