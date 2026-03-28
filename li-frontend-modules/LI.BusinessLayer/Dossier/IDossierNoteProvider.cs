using LI.Model.BusinessModel.Dossier;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Interface for the dossier note provider.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IDossierNoteProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the dossier note details.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Return the dossier note details</returns>
         DossierNoteResponse GetDossierNoteDetails(DossierNoteDetailRequest request);

        #endregion
    }
}