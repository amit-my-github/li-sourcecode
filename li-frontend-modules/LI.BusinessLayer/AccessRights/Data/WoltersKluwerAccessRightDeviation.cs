using System;

namespace LI.BusinessLayer.AccessRights.Data
{
    /// <summary>
    /// Wolters kluwer access right deviation report data
    /// </summary>
    public class WoltersKluwerAccessRightDeviation
    {
        #region Properties

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public string CompanyName { get; set; }

        /// <summary>
        /// Gets or sets the sub site identifier.
        /// </summary>
        /// <value>
        /// The sub site identifier.
        /// </value>
        public int SubSiteId { get; set; }

        /// <summary>
        /// Gets or sets the sub site code.
        /// </summary>
        /// <value>
        /// The sub site code.
        /// </value>
        public string SubSiteCode { get; set; }

        /// <summary>
        /// Gets or sets the access code identifier.
        /// </summary>
        /// <value>
        /// The access code identifier.
        /// </value>
        public int AccessCodeId { get; set; }

        /// <summary>
        /// Gets or sets the operation.
        /// </summary>
        /// <value>
        /// The operation.
        /// </value>
        public string Operation { get; set; }

        /// <summary>
        /// Gets or sets the publication title identifier.
        /// </summary>
        /// <value>
        /// The publication title identifier.
        /// </value>
        public int PublicationTitleId { get; set; }

        /// <summary>
        /// Gets or sets the publication title.
        /// </summary>
        /// <value>
        /// The publication title.
        /// </value>
        public string PublicationTitle { get; set; }

        /// <summary>
        /// Gets or sets the legal intelligence contract.
        /// </summary>
        /// <value>
        /// The legal intelligence contract.
        /// </value>
        public string LegalIntelligenceContract { get; set; }

        /// <summary>
        /// Gets or sets the publisher contract.
        /// </summary>
        /// <value>
        /// The publisher contract.
        /// </value>
        public string PublisherContract { get; set; }

        /// <summary>
        /// Gets or sets the publication status.
        /// </summary>
        /// <value>
        /// The publication status.
        /// </value>
        public string PublicationStatus { get; set; }

        /// <summary>
        /// Gets or sets the name of the publisher.
        /// </summary>
        /// <value>
        /// The name of the publisher.
        /// </value>
        public string PublisherName { get; set; }

        /// <summary>
        /// Gets or sets the publication title code.
        /// </summary>
        /// <value>
        /// The publication title code.
        /// </value>
        public string PublicationTitleCode { get; set; }

        /// <summary>
        /// Gets or sets the company contract start date.
        /// </summary>
        /// <value>
        /// The company contract start date.
        /// </value>
        public DateTime CompanyContractStartDate { get; set; }

        /// <summary>
        /// Gets or sets the company contract end date.
        /// </summary>
        /// <value>
        /// The company contract end date.
        /// </value>
        public DateTime? CompanyContractEndDate { get; set; }

        /// <summary>
        /// Gets or sets the session request variable.
        /// </summary>
        /// <value>
        /// The session request variable.
        /// </value>
        public string SessionRequestVariable { get; set; }


        /// <summary>
        /// Gets or sets a value indicating whether this instance is auto-correct access rights.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is auto-correct access rights; otherwise, <c>false</c>.
        /// </value>
        public bool IsAutocorrectAccessRights { get; set; }

        /// <summary>
        /// Gets or sets the fallback.
        /// </summary>
        /// <value>
        /// The fallback.
        /// </value>
        public string Fallback { get; set; }

        /// <summary>
        /// Gets or sets the difference.
        /// </summary>
        /// <value>
        /// The difference.
        /// </value>
        public string Difference { get; set; }

        #endregion

    }
}
