using System.Collections.Generic;

namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Delete dossier request class
    /// </summary>
    public class DeleteDossierRequest
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteDossierRequest"/> class.
        /// </summary>
        public DeleteDossierRequest()
        {
            SelectedDossiers = new List<DeleteDossierData>();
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
        /// Gets or sets the dossiers.
        /// </summary>
        /// <value>
        /// The dossiers.
        /// </value>
        public ICollection<DeleteDossierData> SelectedDossiers { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is send notification email to user.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is send notification email to user; otherwise, <c>false</c>.
        /// </value>
        public bool IsSendNotificationEmailToSharedUsers { get; set; }

        #endregion
    }
}