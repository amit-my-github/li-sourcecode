using LI.Model.BusinessModel.Dossier;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    ///  Interface for dossier tag management.
    /// </summary>
    public interface IDossierTagManagement : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the tags.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns tags.
        /// </returns>
        DossierTagResponse GetTags(long dossierId, int userId);

        /// <summary>
        /// Saves the specified dossier tag request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns response status.
        /// </returns>
        string Save(DossierTagRequest request);

        #endregion
    }
}
