using System;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Nps
{
    /// <summary>
    /// Nps feedback request class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
    public class NpsFeedbackRequest
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="NpsFeedbackRequest"/> class.
        /// </summary>
        public NpsFeedbackRequest()
        {
            SurveyDrivers = new List<NpsFeedbackCampaignDriverMetadata>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the added date.
        /// </summary>
        /// <value>
        /// The added date.
        /// </value>
        public DateTime AddedDate { get; set; }

        /// <summary>
        /// Gets or sets the URL.
        /// </summary>
        /// <value>
        /// The URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string Url { get; set; }

        /// <summary>
        /// Gets or sets the score.
        /// </summary>
        /// <value>
        /// The score.
        /// </value>
        public short? Score { get; set; }

        /// <summary>
        /// Gets or sets the comment.
        /// </summary>
        /// <value>
        /// The comment.
        /// </value>
        public string Comment { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether contact to user is allowed or not.
		/// </summary>
		/// <value>
		/// True, if contact is allowed to user; otherwise false.
		/// </value>
		public bool AllowContactToUser { get; set; }

        /// <summary>
        /// Gets or sets the contact information.
        /// </summary>
        /// <value>
        /// The contact information.
        /// </value>
        public string ContactInfo { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int? CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int? UserId { get; set; }

        /// <summary>
        /// Gets or sets the country.
        /// </summary>
        /// <value>
        /// The country.
        /// </value>
        public string Country { get; set; }

        /// <summary>
        /// Gets or sets the language.
        /// </summary>
        /// <value>
        /// The language.
        /// </value>
        public string Language { get; set; }

        /// <summary>
        /// Gets or sets the feedback campaign code.
        /// </summary>
        /// <value>
        /// The feedback campaign code.
        /// </value>
        public string FeedbackCampaignCode { get; set; }

        /// <summary>
        /// Gets or sets the triggered from.
        /// </summary>
        /// <value>
        /// The triggered from.
        /// </value>
        public string TriggeredFrom { get; set; }

        /// <summary>
        /// Gets or sets the tracking identifier.
        /// </summary>
        /// <value>
        /// The tracking identifier.
        /// </value>
        public string TrackingId { get; set; }

        /// <summary>
        /// Gets or sets the usage criteria triggered point.
        /// </summary>
        /// <value>
        /// The usage criteria triggered point.
        /// </value>
        public string UsageCriteriaTriggeredPoint { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is triggered manually.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is triggered manually; otherwise, <c>false</c>.
        /// </value>
        public bool IsTriggeredManually { get; set; }

        /// <summary>
        /// Gets or sets the type of the NPS usage.
        /// </summary>
        /// <value>
        /// The type of the NPS usage.
        /// </value>
        public string UsageType { get; set; }

        /// <summary>
        /// Gets the survey drivers.
        /// </summary>
        /// <value>
        /// The survey drivers.
        /// </value>
        public ICollection<NpsFeedbackCampaignDriverMetadata> SurveyDrivers { get; private set; }

        /// <summary>
        /// Gets or sets the telephone.
        /// </summary>
        /// <value>
        /// The telephone.
        /// </value>
        public string Telephone { get; set; }

        /// <summary>
        /// Gets or sets the email address.
        /// </summary>
        /// <value>
        /// The email address.
        /// </value>
        public string EmailAddress { get; set; }

        /// <summary>
        /// Gets or sets the remarks.
        /// </summary>
        /// <value>
        /// The remarks.
        /// </value>
        public string Remarks { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is NPS disabled.
        /// </summary>
        /// <value>
        /// True, if NPS is disabled; otherwise false.
        /// </value>
        public bool IsNpsDisabled { get; set; }

        #endregion
    }
}
