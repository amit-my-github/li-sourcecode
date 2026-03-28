using LI.Model.BusinessModel.Dossier;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Dossier result option provider interface.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IDossierResultOptionProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the dossier result option response.
        /// </summary>
        /// <param name="dossierResultOptionRequest">The dossier result option request.</param>
        /// <returns>
        /// Returns dossier result option response.
        /// </returns>
        DossierResultOptionResponse GetDossierResultOption(DossierResultOptionRequest dossierResultOptionRequest); 

        #endregion
    }
}
