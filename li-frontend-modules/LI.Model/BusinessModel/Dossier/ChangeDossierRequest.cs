namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Change dossier request class
    /// </summary>
    public class ChangeDossierRequest
    {
        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the remarks.
        /// </summary>
        /// <value>
        /// The remarks.
        /// </value>
        public string Remarks { get; set; }

        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long DossierId { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the owner identifier.
        /// </summary>
        /// <value>
        /// The owner identifier.
        /// </value>
        public int OwnerId { get; set; }

        /// <summary>
        /// Gets or sets the sub dossier document identifier.
        /// </summary>
        /// <value>
        /// The sub dossier document identifier.
        /// </value>
        public long? SubDossierDocId { get; set; }
    }
}