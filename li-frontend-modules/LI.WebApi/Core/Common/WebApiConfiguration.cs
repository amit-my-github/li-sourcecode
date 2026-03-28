namespace LI.WebApi.Core.Common
{
    /// <summary>
    /// Web API configuration class
    /// </summary>
    public static class WebApiConfiguration
    {

        /// <summary>
        /// The service timeout
        /// </summary>
        public const int ServiceTimeout = 100;

        /// <summary>
        /// The unsafe characters
        /// </summary>
        public const string UnsafeCharacters = "<|>";
        
        /// <summary>
        /// The o authentication access token expire time span
        /// </summary>
        public const int OAuthAccessTokenExpireTimeSpan = 1440;

    }
}