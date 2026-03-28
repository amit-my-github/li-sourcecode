using LI.Model.BusinessModel.General;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Change dossier owner request class
    /// </summary>
    public class ChangeDossierOwnerRequest
    {
        #region  Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ChangeDossierOwnerRequest"/> class.
        /// </summary>
        public ChangeDossierOwnerRequest()
        {
            DossierOwners = new List<DossierOwner>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the dossier owners.
        /// </summary>
        /// <value>
        /// The dossier owners.
        /// </value>
        public ICollection<DossierOwner> DossierOwners { get; private set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the email template data.
        /// </summary>
        /// <value>
        /// The email template data.
        /// </value>
        public EmailTemplate EmailTemplateData { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is admin request.
        /// </summary>
        /// <value>
        ///   true, if this instance is admin request otherwise return false.
        /// </value>
        public bool IsAdminRequest { get; set; }

        #endregion
    }
}