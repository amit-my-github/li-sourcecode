namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Shared dossier information class
    /// </summary>
    public class SharedDossierInformation
    {
        /// <summary>
        /// Gets or sets the name of the dossier.
        /// </summary>
        /// <value>
        /// The name of the dossier.
        /// </value>
        public string DossierName { get; set; }
        
        /// <summary>
        /// Gets or sets a value indicating whether this instance is public.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is public; otherwise, <c>false</c>.
        /// </value>
        public bool IsPublic { get; set; }

        /// <summary>
        /// Gets or sets the company access rights.
        /// </summary>
        /// <value>
        /// The company access rights.
        /// </value>
        public string CompanyAccessRights { get; set; }

        /// <summary>
        /// Gets or sets the type of the previous sharing.
        /// </summary>
        /// <value>
        /// The type of the previous sharing.
        /// </value>
        public int PreviousSharingType { get; set; }

        /// <summary>
        /// Gets or sets the type of the dossier.
        /// </summary>
        /// <value>
        /// The type of the dossier.
        /// </value>
        public string DossierType { get; set; }
    }
}
