using LI.Model.BusinessModel.Dossier;
using System.Collections.Generic;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Interface for the sub dossier data structure updater.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface ISubDossierDataStructureUpdater : IBusinessBase
    {
        /// <summary>
        /// Prepares the move sub dossier data structure.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <param name="dossierData">The dossier data.</param>
        /// <returns>
        /// Returns structured dossier documents.
        /// </returns>
        ICollection<DossierData> PrepareSubDossierDataStructure(MoveSubDossierRequest requestData, ICollection<DossierData> dossierData);
    }
}
