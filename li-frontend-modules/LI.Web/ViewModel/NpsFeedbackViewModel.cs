using LI.Core.Common.RegularExpressions;
using LI.Core.Database.Tables;
using LI.Web.Core.Annotations;
using LI.Web.Core.Resources;
using LI.Web.Model;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// nps feedback view model
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
    public class NpsFeedbackViewModel
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="NpsFeedbackViewModel"/> class.
        /// </summary>
        public NpsFeedbackViewModel()
        {
            SurveyDrivers = new List<NpsFeedbackCampaignDriverData>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the URL.
        /// </summary>
        /// <value>
        /// The URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string Url { get; set; }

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
        /// Gets or sets the contact.
        /// </summary>
        /// <value>
        /// The contact.
        /// </value>
        public string Contact { get; set; }

        /// <summary>
        /// Gets or sets the sore.
        /// </summary>
        /// <value>
        /// The sore.
        /// </value>
        public short? Score { get; set; }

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
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public ICollection<NpsFeedbackCampaignDriverData> SurveyDrivers { get; private set; }

        /// <summary>
        /// Gets or sets the telephone.
        /// </summary>
        /// <value>
        /// The telephone.
        /// </value>
        [MaximumLength(Company.PhoneNo)]
        [RegularExpression(TelephoneRegex.Telephone, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.InvalidPhoneNo))]
        public string Telephone { get; set; }

        /// <summary>
        /// Gets or sets the email address.
        /// </summary>
        /// <value>
        /// The email address.
        /// </value>
        [RegularExpression(EmailAddressRegex.Email, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.InvalidEmail))]
        [MaximumLength(Company.ContactPersonEmailAddress)]
        public string EmailAddress { get; set; }

        /// <summary>
        /// Gets or sets the remarks.
        /// </summary>
        /// <value>
        /// The remarks.
        /// </value>
        public string Remarks { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether NPS disabled or not.
        /// </summary>
        /// <value>
        /// True, if NPS is disabled; otherwise false.
        /// </value>
        public bool IsNpsDisabled { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether NPS data is stored or not.
        /// </summary>
        /// <value>
        /// True, if NPS data is stored; otherwise false.
        /// </value>
        public bool IsNpsStored { get; set; }

        /// <summary>
        /// Gets or sets the feedback campaign code.
        /// </summary>
        /// <value>
        /// The feedback campaign code.
        /// </value>
        public string FeedbackCampaignCode { get; set; }

        #endregion
    }
}