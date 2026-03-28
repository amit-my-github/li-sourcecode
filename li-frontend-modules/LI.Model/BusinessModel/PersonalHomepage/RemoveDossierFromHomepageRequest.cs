namespace LI.Model.BusinessModel.PersonalHomepage
{
    /// <summary>
    /// Remove dossier from homepage request.
    /// </summary>
    public class RemoveDossierFromHomepageRequest
    {
        #region Properties

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        #endregion
    }
}
