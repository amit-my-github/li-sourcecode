using System.Diagnostics.CodeAnalysis;

namespace LI.Core.Database.Tables
{
    /// <summary>
    /// Customer sso detail class
    /// </summary>
    public static class CustomerSsoDetail
    {
        /// <summary>
        /// The code
        /// </summary>
        public const int Code = 50;

        /// <summary>
        /// The full sso URL
        /// </summary>
        public const int FullSsoUrl = 1000;

        /// <summary>
        /// The partner identifier p identifier
        /// </summary>
        [SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "PId")]
        public const int PartnerIdPId = 100;

        /// <summary>
        /// The URL code
        /// </summary>
        public const int UrlCode = 30;
    }
}
