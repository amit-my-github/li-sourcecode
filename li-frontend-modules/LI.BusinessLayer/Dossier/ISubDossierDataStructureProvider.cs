using LI.Model.BusinessModel.Dossier;
using System.Collections.Generic;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Interface for the sub dossier data structure provider.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface ISubDossierDataStructureProvider : IBusinessBase
    {
        /// <summary>
        /// Prepares the sub dossier data structure.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <param name="dossierData">The dossier data.</param>
        /// <param name="headerName">Name of the header.</param>
        /// <returns>
        /// Returns the sub dossier data structure.
        /// </returns>
        ICollection<DossierData> PrepareSubDossierDataStructure(CreateSubDossierRequest requestData, ICollection<DossierData> dossierData, string headerName);
    }
}
