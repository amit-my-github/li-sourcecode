namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Change dossier owner response class. 
    /// </summary>
    public class ChangeDossierOwnerResponse
    {
        #region Properties

        /// <summary>
        /// Gets or sets the full name of the user.
        /// </summary>
        /// <value>
        /// The full name of the user.
        /// </value>
        public string UserFullName { get; set; }

        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long DossierId { get; set; }

        /// <summary>
        /// Gets or sets the shared count.
        /// </summary>
        /// <value>
        /// The shared count.
        /// </value>
        public int SharedCount { get; set; }

        #endregion
    }
}