namespace LI.Core.Common.Constants
{
    /// <summary>
    /// Saml data class
    /// </summary>
    public static class SamlData
    {
        #region Member variables

        /// <summary>
        /// The single value regex pattern
        /// </summary>
        public const string SingleValueRegexPattern = "{.+?}";

        /// <summary>
        /// The user unique identifier
        /// </summary>
        public const string UserGuid = "{$user.guid}";

        /// <summary>
        /// The user email domain
        /// </summary>
        public const string UserEmailDomain = "{$user.mailDomain}";

        /// <summary>
        /// The company sso id
        /// </summary>
        public const string CompanySsoId = "{$companySSOID}";

        /// <summary>
        /// The literal regex pattern
        /// </summary>
        public const string LiteralRegexPattern = @"^\{(?<LiteralValue>.+?)\}$";

        /// <summary>
        /// The database field regex pattern
        /// </summary>
        public const string DbFieldRegexPattern = @"^\{\$dbField\.(?<TableName>AppUser|Company)\.(?<FieldName>.+?)\}$";


        #endregion
    }
}
