namespace LI.Model.BusinessModel.Company
{
    /// <summary>
    /// The external dossier company whitelist class.
    /// </summary>
    public class ExternalDossierEmailDomainWhitelist
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public int? Id { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the email domain.
        /// </summary>
        /// <value>
        /// The email domain.
        /// </value>
        public string EmailDomain { get; set; }

        /// <summary>
        /// Gets or sets the created by.
        /// </summary>
        /// <value>
        /// The created by identifier.
        /// </value>
        public int CreatedBy { get; set; }

        /// <summary>
        /// Gets or sets the remove white list send mail data.
        /// </summary>
        /// <value>
        /// The remove white list send mail data.
        /// </value>
        public SendExternalDossierWhitelistRemoveData SendExternalDossierWhitelistRemoveData { get; set; }
    }
}
