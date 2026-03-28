using System;

namespace LI.Data.Entity.DTO
{
    /// <summary>
    /// Company dto class
    /// </summary>
    /// <seealso cref="Company" />
    [Serializable]
    public class CompanyDTO : Company
    {
        /// <summary>
        /// Gets or sets the is ignore sso.
        /// </summary>
        /// <value>
        /// The is ignore sso.
        /// </value>
        public bool? IsIgnoreSso { get; set; }

        /// <summary>
        /// Gets or sets the is sso password generated.
        /// </summary>
        /// <value>
        /// The is sso password generated.
        /// </value>
        public bool? IsSsoPasswordGenerated { get; set; }

        /// <summary>
        /// Gets or sets the sso password generation.
        /// </summary>
        /// <value>
        /// The sso password generation.
        /// </value>
        public string SsoPasswordGeneration { get; set; }
        
        /// <summary>
        /// Gets or sets the session request variable.
        /// </summary>
        /// <value>
        /// The session request variable.
        /// </value>
        public string SessionRequestVariable { get; set; }

        /// <summary>
        /// Gets or sets the sso identifier.
        /// </summary>
        /// <value>
        /// The sso identifier.
        /// </value>
        public long? SsoId { get; set; }

        /// <summary>
        /// Gets or sets the default language.
        /// </summary>
        /// <value>
        /// The default language.
        /// </value>
        public string DefaultLanguage { get; set; }

        /// <summary>
        /// Gets or sets the alternative user identifier.
        /// </summary>
        /// <value>
        /// The alternative user identifier.
        /// </value>
        public string AlternativeUserId { get; set; }

        /// <summary>
        /// Gets or sets the is allow user level password generation.
        /// </summary>
        /// <value>
        /// The is allow user level password generation.
        /// </value>
        public bool? IsAllowUserLevelPasswordGeneration { get; set; }
    }
}
