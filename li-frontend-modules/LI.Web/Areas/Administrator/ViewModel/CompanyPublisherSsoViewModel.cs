using LI.Web.Core.Annotations;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Company publisher sso class
    /// </summary>
    public class CompanyPublisherSsoViewModel
    {
        /// <summary>
        /// Gets or sets the sso identifier.
        /// </summary>
        /// <value>
        /// The sso identifier.
        /// </value>
        public long SsoId { get; set; }

        /// <summary>
        /// Gets or sets the session request variable.
        /// </summary>
        /// <value>
        /// The session request variable.
        /// </value>
        [InputValidation]
        public string SessionRequestVariable { get; set; }
    }
}