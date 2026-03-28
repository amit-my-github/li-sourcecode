using System;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Nps
{
    /// <summary>
    /// Campaign data class
    /// </summary>
    public class CampaignData
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignData"/> class.
        /// </summary>
        public CampaignData()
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
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public string CompanyName { get; set; }

        /// <summary>
        /// Gets or sets the name of the user.
        /// </summary>
        /// <value>
        /// The name of the user.
        /// </value>
        public string UserName { get; set; }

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
		/// True, if contact to user is allowed; otherwise false.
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
        /// Gets or sets the date added.
        /// </summary>
        /// <value>
        /// The date added.
        /// </value>
        public DateTime DateAdded { get; set; }

        /// <summary>
        /// Gets or sets the feedback campaign identifier.
        /// </summary>
        /// <value>
        /// The feedback campaign identifier.
        /// </value>
        public long FeedbackCampaignId { get; set; }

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
        /// Gets or sets the type of the usage.
        /// </summary>
        /// <value>
        /// The type of the usage.
        /// </value>
        public string UsageType { get; set; }

        /// <summary>
        /// Gets or sets the usage criteria triggered point.
        /// </summary>
        /// <value>
        /// The usage criteria triggered point.
        /// </value>
        public string UsageCriteriaTriggeredPoint { get; set; }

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
        /// Gets or sets a value indicating whether [send feedback mail].
        /// </summary>
        /// <value>
        /// True, if send feedback mail; otherwise false.
        /// </value>
        public bool SendFeedbackMail { get; set; }

		/// <summary>
		/// Gets or sets the contact.
		/// </summary>
		/// <value>
		/// The contact.
		/// </value>
		public string Contact { get; set; }

        #endregion
    }
}
