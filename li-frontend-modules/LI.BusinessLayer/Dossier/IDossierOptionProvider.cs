using LI.Model.BusinessModel.Dossier;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Interface dossier option provider 
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IDossierOptionProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the dossier option.
        /// </summary>
        /// <param name="dossierRequest">The dossier request.</param>
        /// <returns> 
        /// Return dossier option response
        /// </returns>
        DossierOptionResponse GetDossierOption(DossierOptionRequest dossierRequest);

        #endregion
    }
}
