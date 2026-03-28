using LI.Model.BusinessModel.Dossier;
using LI.Web.Core.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// View Model of Delete Dossier.
    /// </summary>
    public class DeleteDossierViewModel
    {
        #region  Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteDossierViewModel"/> class.
        /// </summary>
        public DeleteDossierViewModel()
        {
            SelectedDossiers = new List<DeleteDossierData>();
        }

        #endregion

        #region Properties
        
        /// <summary>
        /// Gets or sets the selected dossiers.
        /// </summary>
        /// <value>
        /// The selected dossiers.
        /// </value>
        public ICollection<DeleteDossierData> SelectedDossiers { get; private set; }

        /// <summary>
        /// Gets or Sets the dossier having private note.
        /// </summary>
        public Dictionary<long, string> PrivateNoteDossiers { get; set; }
        /// <summary>
        /// Gets or sets the show message.
        /// </summary>
        /// <value>
        /// The show message.
        /// </value>
        public string Message { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is send notification email to user.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is send notification email to user; otherwise, <c>false</c>.
        /// </value>

        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.ConfirmSendNotificationEmailToSharedUsers))]
        public bool IsSendNotificationEmailToSharedUsers { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is shared to users.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is shared to users; otherwise, <c>false</c>.
        /// </value>
        public bool IsSharedToUsers { get; set; }

        #endregion
    }
}