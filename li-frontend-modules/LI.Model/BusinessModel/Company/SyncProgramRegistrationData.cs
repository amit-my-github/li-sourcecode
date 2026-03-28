namespace LI.Model.BusinessModel.Company
{
    /// <summary>
    /// Synchronize program registration data class
    /// </summary>
    public class SyncProgramRegistrationData
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the registration.
        /// </summary>
        /// <value>
        /// The name of the registration.
        /// </value>
        public string RegistrationName { get; set; }

        /// <summary>
        /// Gets or sets the registration code.
        /// </summary>
        /// <value>
        /// The registration code.
        /// </value>
        public string RegistrationCode { get; set; }

    }
}