namespace LI.Model.BusinessModel.Company
{
    /// <summary>
    /// Publisher sso response class
    /// </summary>
    public class PublisherSsoResponse
    {
        /// <summary>
        /// Gets or sets the sso identifier.
        /// </summary>
        /// <value>
        /// The sso identifier.
        /// </value>
        public long SsoId { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the session request variable.
        /// </summary>
        /// <value>
        /// The session request variable.
        /// </value>
        public string SessionRequestVariable { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is show message.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is show message; otherwise, <c>false</c>.
        /// </value>
        public bool IsShowMessage { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is enable.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is enable; otherwise, <c>false</c>.
        /// </value>
        public bool IsEnable { get; set; }

        /// <summary>
        /// Gets or sets the protocol.
        /// </summary>
        /// <value>
        /// The protocol.
        /// </value>
        public string Protocol { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is enable.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is enable; otherwise, <c>false</c>.
        /// </value>
        public bool IsEnableForCompany { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is visible saml add option.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is visible saml add option; otherwise, <c>false</c>.
        /// </value>
        public bool IsVisibleSamlAddOption { get; set; }

        /// <summary>
        /// Gets or sets the session request URL.
        /// </summary>
        /// <value>
        /// The session request URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string SessionRequestUrl { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is visible subscription option.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is visible subscription option; otherwise, <c>false</c>.
        /// </value>
        public bool IsVisibleSubscriptionOption { get; set; }

    }
}
