using LI.Model.BusinessModel.Awareness;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Dossier owner response class
    /// </summary>
    public class DossierOwnerResponse
    {
        #region  Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierOwnerResponse"/> class.
        /// </summary>
        public DossierOwnerResponse()
        {
            Owners = new Dictionary<int, string>();
            MappedAlerts = new List<MappedAlert>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long DossierId { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets the owners.
        /// </summary>
        /// <value>
        /// The owners.
        /// </value>
        public IDictionary<int, string> Owners { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance has write access.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance has write access; otherwise, <c>false</c>.
        /// </value>
        public bool HasWriteAccess { get; set; }
        
        /// <summary>
        /// Gets or sets the type of the dossier.
        /// </summary>
        /// <value>
        /// The type of the dossier.
        /// </value>
        public string DossierType { get; set; }

        /// <summary>
        /// Gets the mapped alerts.
        /// </summary>
        /// <value>
        /// The mapped alerts.
        /// </value>
        public ICollection<MappedAlert> MappedAlerts { get; private set; }

        #endregion
    }
}