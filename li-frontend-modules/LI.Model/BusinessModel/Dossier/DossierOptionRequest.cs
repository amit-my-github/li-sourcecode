using System.Collections.Generic;

namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Dossier option request class
    /// </summary>
    public class DossierOptionRequest
    {
        #region Constructors & Finalizers        

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierOptionRequest"/> class.
        /// </summary>
        public DossierOptionRequest()
        {
            DossierIds = new List<long>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets the dossier ids.
        /// </summary>
        /// <value>
        /// The dossier ids.
        /// </value>
        public ICollection<long> DossierIds { get; private set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        #endregion
    }
}
