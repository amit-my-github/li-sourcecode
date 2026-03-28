using System.Configuration;

namespace WoltersKluwerAccessRightValidator.Configuration
{
    /// <summary>
    /// Application setting class
    /// </summary>
    public class ApplicationSetting
    {
        #region Properties

        /// <summary>
        /// Gets the database connection string.
        /// </summary>
        /// <value>
        /// The database connection string.
        /// </value>
        public static string DatabaseConnectionString => ConfigurationManager.AppSettings["DatabaseConnectionString"];

        /// <summary>
        /// Gets the kluwer ping federate URL.
        /// </summary>
        /// <value>
        /// The kluwer ping federate URL.
        /// </value>
        public static string WoltersKluwerPingFederateUrl => ConfigurationManager.AppSettings["WoltersKluwerPingFederateUrl"];

        /// <summary>
        /// The scim token URL
        /// </summary>
        public static string ScimTokenUrl = ConfigurationManager.AppSettings["SCIM_TokenUrl"];

        /// <summary>
        /// The scim email URL
        /// </summary>
        public static string ScimEmailUrl = ConfigurationManager.AppSettings["SCIM_EmailUrl"];

        /// <summary>
        /// The scim client identifier
        /// </summary>
        public static string ScimClientId = ConfigurationManager.AppSettings["SCIM_ClientId"];

        /// <summary>
        /// The scim client secret
        /// </summary>
        public static string ScimClientSecret = ConfigurationManager.AppSettings["SCIM_ClientSecret"];

        /// <summary>
        /// The scim scope
        /// </summary>
        public static string ScimScope = ConfigurationManager.AppSettings["SCIM_Scope"];

        /// <summary>
        /// The wolters kluwer sso detail identifier
        /// </summary>
        public static string WoltersKluwerSsoDetailId = ConfigurationManager.AppSettings["WoltersKluwerSsoDetailId"];

        #endregion
    }
}
