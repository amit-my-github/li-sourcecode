using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Interface for the fallback status provider.
    /// </summary>
    public interface IFallbackStatusProvider : IBusinessBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the sources.
        /// </summary>
        /// <value>
        /// The sources.
        /// </value>
        ICollection<string> Sources { get; }

        /// <summary>
        /// Gets or sets the publisher.
        /// </summary>
        /// <value>
        /// The publisher.
        /// </value>
        string Publisher { get; set; }

        /// <summary>
        /// Gets or sets the document URL.
        /// </summary>
        /// <value>
        /// The document URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        string DocumentUrl { get; set; }

        /// <summary>
        /// Gets or sets the is kluwer eip enabled for company.
        /// </summary>
        /// <value>
        /// The is kluwer eip enabled for company.
        /// </value>
        bool? IsKluwerEipEnabledForCompany { get; set; }

        /// <summary>
        /// Gets or sets the publication date.
        /// </summary>
        /// <value>
        /// The publication date.
        /// </value>
        DateTime? PublicationDate { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        int CompanyId { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the status.
        /// </summary>
        /// <returns> Returns true if fallback enable, otherwise false.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        bool GetStatus();

        /// <summary>
        /// Determines whether is law browser source or not.
        /// </summary>
        /// <returns>
        /// Returns true if law browser fallback enable; otherwise false.
        /// </returns>
        bool IsLawBrowserSource();

        /// <summary>
        /// Determines whether is local presentation source or not.
        /// </summary>
        /// <returns>
        /// Returns true if local presentation fallback enable; otherwise false.
        /// </returns>
        bool IsLocalPresentationSource();

        /// <summary>
        /// Gets the law browser sources.
        /// </summary>
        /// <returns>returns all sources set for law browser</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<string> GetLawBrowserSources();

        /// <summary>
        /// Determines whether source is eligible for jurisprudence viewer.
        /// </summary>
        /// <returns>
        ///   <c>true</c> if source is eligible for jurisprudence viewer; otherwise, <c>false</c>.
        /// </returns>
        bool IsEligibleForJurisprudenceViewer();

        #endregion
    }
}