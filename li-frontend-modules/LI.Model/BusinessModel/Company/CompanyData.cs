using System;

namespace LI.Model.BusinessModel.Company
{
    /// <summary>
    /// Company data class
    /// </summary>
    public class CompanyData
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
        /// Gets or sets the contract start date.
        /// </summary>
        /// <value>
        /// The contract start date.
        /// </value>
        public DateTime ContractStartDate { get; set; }

        /// <summary>
        /// Gets or sets the contract end date.
        /// </summary>
        /// <value>
        /// The contract end date.
        /// </value>
        public DateTime? ContractEndDate { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the number of days to complete contract.
        /// </summary>
        /// <value>
        /// The number of days to complete contract.
        /// </value>
        public int? NumberOfDaysToCompleteContract { get; set; }

        /// <summary>
        /// Gets or sets the maximum user.
        /// </summary>
        /// <value>
        /// The maximum user.
        /// </value>
        public int MaximumUser { get; set; }

        /// <summary>
        /// Gets or sets the total paid user.
        /// </summary>
        /// <value>
        /// The total paid user.
        /// </value>
        public int TotalPaidUser { get; set; }

        /// <summary>
        /// Gets or sets the total free user.
        /// </summary>
        /// <value>
        /// The total free user.
        /// </value>
        public int TotalFreeUser { get; set; }

        /// <summary>
        /// Gets or sets the type of the company.
        /// </summary>
        /// <value>
        /// The type of the company.
        /// </value>
        public string CompanyType { get; set; }

        /// <summary>
        /// Gets or sets the mark deleted.
        /// </summary>
        /// <value>
        /// The mark deleted.
        /// </value>
        public string MarkDeleted { get; set; }

        /// <summary>
        /// Gets or sets the deleted on.
        /// </summary>
        /// <value>
        /// The deleted on.
        /// </value>
        public DateTime? DeletedOn { get; set; }

        /// <summary>
        /// Gets or sets the type of the pilot.
        /// </summary>
        /// <value>
        /// The type of the pilot.
        /// </value>
        public string PilotType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is allow reporting to publisher sdu.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is allow reporting to publisher sdu; otherwise, <c>false</c>.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sdu")]
        public bool IsAllowReportingToPublisherSdu { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is allow reporting to publisher bju.
        /// </summary>
        /// <value>
        ///   true, if this instance is allow reporting to publisher bju; otherwise, false.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bju")]
        public bool IsAllowReportingToPublisherBju { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is reporting to publisher.
        /// </summary>
        /// <value>
        ///   true, if this instance is reporting to publisher; otherwise, false.
        /// </value>
        public bool? IsReportingToPublisher { get; set; }

        /// <summary>
        /// Gets or sets the sap identifier.
        /// </summary>
        /// <value>
        /// The sap identifier.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "SapId")]
        public string SapId { get; set; }

        /// <summary>
        /// Gets or sets the total users.
        /// </summary>
        /// <value>
        /// The total users.
        /// </value>
        public int TotalUsers { get; set; }

        /// <summary>
        /// Gets or sets the session request variable.
        /// </summary>
        /// <value>
        /// The session request variable.
        /// </value>
        public string SessionRequestVariable { get; set; }

        /// <summary>
        /// Gets or sets the segment.
        /// </summary>
        /// <value>
        /// The segment.
        /// </value>
        public string Segment { get; set; }

        /// <summary>
        /// Gets or sets the subsegment.
        /// </summary>
        /// <value>
        /// The subsegment.
        /// </value>
        public string Subsegment { get; set; }

        /// <summary>
        /// Gets or sets the account manager.
        /// </summary>
        /// <value>
        /// The account manager.
        /// </value>
        public string AccountManager { get; set; }

        /// <summary>
        /// Gets or sets the contact person information.
        /// </summary>
        /// <value>
        /// The contact person information.
        /// </value>
        public string ContactPersonInformation { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is sso enabled.
        /// </summary>
        /// <value>
        /// true if this instance is sso enabled; otherwise, false.
        /// </value>
        public bool IsSsoEnabled { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is allow all users access to library shop.
        /// </summary>
        /// <value>
        /// true if this instance is allow all users access to library shop; otherwise, false.
        /// </value>
        public bool IsAllowAllUsersAccessToLibraryShop { get; set; }

        #endregion
    }
}