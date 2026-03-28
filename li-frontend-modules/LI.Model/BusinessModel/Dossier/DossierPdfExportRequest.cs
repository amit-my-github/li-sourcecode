using LI.Model.BusinessModel.General;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Dossier pdf export request class.
    /// </summary>
    public class DossierPdfExportRequest
    {
        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierPdfExportRequest"/> class.
        /// </summary>
        public DossierPdfExportRequest()
        {
            Recipients = new List<string>();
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
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long DossierId { get; set; }

        /// <summary>
        /// Gets or sets the sub dossier identifier.
        /// </summary>
        /// <value>
        /// The sub dossier identifier.
        /// </value>
        public long? SubDossierId { get; set; }

        /// <summary>
        /// Gets or sets the extra text.
        /// </summary>
        /// <value>
        /// The extra text.
        /// </value>
        public string ExtraText { get; set; }

        /// <summary>
        /// Gets or sets the email template data.
        /// </summary>
        /// <value>
        /// The email template data.
        /// </value>
        public EmailTemplate EmailTemplateData { get; set; }

        /// <summary>
        /// Gets or sets the topic.
        /// </summary>
        /// <value>
        /// The topic.
        /// </value>
        public string Topic { get; set; }

        /// <summary>
        /// Gets the recipients.
        /// </summary>
        /// <value>
        /// The recipients.
        /// </value>
        public ICollection<string> Recipients { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is email to owner.
        /// </summary>
        /// <value>
        /// True, if this instance is email to owner; otherwise, false.
        /// </value>
        public bool IsEmailToOwner { get; set; }

        /// <summary>
        /// Gets or sets the type of the export.
        /// </summary>
        /// <value>
        /// The type of the export.
        /// </value>
        public string ExportType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is send newsletter call.
        /// </summary>
        /// <value>
        /// True, if this instance is send newsletter call; otherwise, false.
        /// </value>
        public bool IsSendNewsletterCall { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is export sub dossier call.
        /// </summary>
        /// <value>
        /// if this instance is export sub dossier call; otherwise, false.
        /// </value>
        public bool IsExportSubDossierCall { get; set; }

        #endregion
    }
}