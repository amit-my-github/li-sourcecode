using System;

namespace LI.Data.Entity.DTO
{
    /// <summary>
    /// Publisher sso URL prefix dto class
    /// </summary>
    /// <seealso cref="PublisherSSOURLPrefix" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "SSO")]
    [Serializable]
    // ReSharper disable once InconsistentNaming
    public class PublisherSSOUrlPrefixDTO : PublisherSSOURLPrefix
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PublisherSSOUrlPrefixDTO"/> class.
        /// </summary>
        public PublisherSSOUrlPrefixDTO()
        {
            RowStatus = string.Empty;
        }

        /// <summary>
        /// Gets or sets the row status.
        /// </summary>
        /// <value>
        /// The row status.
        /// </value>
        public string RowStatus { get; set; }
    }
}
