namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Dossier request class
    /// </summary>
    public class DossierRequest
    {
        /// <summary>
        /// Gets or sets the name of the dossier.
        /// </summary>
        /// <value>
        /// The name of the dossier.
        /// </value>
        public string DossierName { get; set; }

        /// <summary>
        /// Gets or sets the dossier remarks.
        /// </summary>
        /// <value>
        /// The dossier remarks.
        /// </value>
        public string DossierRemarks { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }
        
        /// <summary>
        /// Gets or sets the parent newsletter identifier.
        /// </summary>
        /// <value>
        /// The parent newsletter identifier.
        /// </value>
        public long? ParentNewsletterId { get; set; }

        /// <summary>
        /// Gets or sets the newsletter owner identifier.
        /// </summary>
        /// <value>
        /// The newsletter owner identifier.
        /// </value>
        public int? NewsletterOwnerId { get; set; }

        /// <summary>
        /// Gets or sets the type of the dossier.
        /// </summary>
        /// <value>
        /// The type of the dossier.
        /// </value>
        public string DossierType { get; set; }

        /// <summary>
        /// Gets or sets the default Note dossier.
        /// </summary>
        /// <value>
        /// Is Default Dossier for Notes
        /// </value>
        public bool IsDefaultNotesDossier { get; set; }
    }
}