using System.Diagnostics.CodeAnalysis;

namespace LI.WebApi.Core.Configuration
{
    /// <summary>
    /// Configuration parameter class
    /// </summary>
    [ExcludeFromCodeCoverage]
    public static class ConfigurationParameter
    {
        #region Member variables
        
        /// <summary>
        /// The automatic log on timeout(in minutes) for document open request.
        /// </summary>
        public const int AutoLogOnTimeoutForDocumentOpenRequest = 5;

        /// <summary>
        /// The automatic login timeout(in minutes) to access application
        /// </summary>
        [SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        public const int AutoLoginTimeoutToAccessApplication = 360;

        #endregion
    }
}