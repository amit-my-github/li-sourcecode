using System;

namespace LI.Data.Entity.DTO
{
    /// <summary>
    /// SSO detail dto class
    /// </summary>
    /// <seealso cref="SSODetail" />
    [Serializable]
    public class SsoDetailDTO: SSODetail
    {
        /// <summary>
        /// Gets or sets the document URL prefix.
        /// </summary>
        /// <value>
        /// The document URL prefix.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string DocumentUrlPrefix { get; set; }
    }
}