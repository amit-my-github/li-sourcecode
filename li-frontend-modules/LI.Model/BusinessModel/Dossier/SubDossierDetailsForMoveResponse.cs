using System.Collections.Generic;
using LI.Model.BusinessModel.Search;

namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Sub dossier details for move response class
    /// </summary>
    public class SubDossierDetailsForMoveResponse
    {
        #region Properties

        /// <summary>
        /// Gets or sets the sub dossier list.
        /// </summary>
        /// <value>
        /// The sub dossier list.
        /// </value>
        public List<SubDossierData> SubDossierList { get; set; }

        /// <summary>
        /// Gets or sets the sub dossier depth.
        /// </summary>
        /// <value>
        /// The sub dossier depth.
        /// </value>
        public int? SubDossierDepth { get; set; }

        #endregion
    }
}