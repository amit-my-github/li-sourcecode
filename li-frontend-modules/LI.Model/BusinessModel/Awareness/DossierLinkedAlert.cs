using System.Collections.Generic;

namespace LI.Model.BusinessModel.Awareness
{
    /// <summary>
    /// Dossier linked alert class
    /// </summary>
    public class DossierLinkedAlert
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierLinkedAlert"/> class.
        /// </summary>
        public DossierLinkedAlert()
        {
            AlertInfo = new Dictionary<string, ICollection<string>>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the dossier alert map identifier.
        /// </summary>
        /// <value>
        /// The dossier alert map identifier.
        /// </value>
        public int DossierAlertMapId { get; set; }

        /// <summary>
        /// Gets or sets the alert identifier.
        /// </summary>
        /// <value>
        /// The alert identifier.
        /// </value>
        public int AlertId { get; set; }

        /// <summary>
        /// Gets or sets the name of the alert.
        /// </summary>
        /// <value>
        /// The name of the alert.
        /// </value>
        public string AlertName { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="DossierLinkedAlert"/> is deleted.
        /// </summary>
        /// <value>
        ///   <c>true</c> if deleted; otherwise, <c>false</c>.
        /// </value>
        public bool Deleted { get; set; }

        /// <summary>
        /// Gets or sets the new results.
        /// </summary>
        /// <value>
        /// The new results.
        /// </value>
        public int? NewResults { get; set; }

        /// <summary>
        /// Gets or sets the alert information.
        /// </summary>
        /// <value>
        /// The alert information.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public IDictionary<string, ICollection<string>> AlertInfo { get; private set; }

        #endregion
    }
}
