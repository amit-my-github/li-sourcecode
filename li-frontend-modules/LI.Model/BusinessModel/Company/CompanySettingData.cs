using System;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Company
{
    /// <summary>
    /// Company setting data class
    /// </summary>
    public class CompanySettingData
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the name of the contactperson.
        /// </summary>
        /// <value>
        /// The name of the contactperson.
        /// </value>
        public string ContactPersonName { get; set; }

        /// <summary>
        /// Gets or sets the address.
        /// </summary>
        /// <value>
        /// The address.
        /// </value>
        public string Address { get; set; }

        /// <summary>
        /// Gets or sets the postcode.
        /// </summary>
        /// <value>
        /// The postcode.
        /// </value>
        public string Postcode { get; set; }

        /// <summary>
        /// Gets or sets the name of City.
        /// </summary>
        /// <value>
        /// The name of the city.
        /// </value>
        public string City { get; set; }

        /// <summary>
        /// Gets or sets the phonenumber.
        /// </summary>
        /// <value>
        /// The phonenumber.
        /// </value>
        public string PhoneNumber { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [help desk available].
        /// </summary>
        /// <value>
        /// <c>true</c> if [is help desk available]; otherwise, <c>false</c>.
        /// </value>
        public bool? IsHelpdesk { get; set; }

        /// <summary>
        /// Gets or sets the helpdeskemail.
        /// </summary>
        /// <value>
        /// The helpdeskemail.
        /// </value>
        public string HelpdeskEmail { get; set; }

        /// <summary>
        /// Gets or sets the feedbacktext.
        /// </summary>
        /// <value>
        /// The feedbacktext.
        /// </value>
        public string FeedbackText { get; set; }

        /// <summary>
        /// Gets or sets the contact person email address .
        /// </summary>
        /// <value>
        /// The contact person email address.
        /// </value>
        public string ContactPersonEmailAddress { get; set; }

        /// <summary>
        /// Gets or sets company setting site configuration object.
        /// </summary>
        /// <value>
        /// The company setting site configuration.
        /// </value>
        public ICollection<CompanySettingSiteConfiguration> CompanySettingSiteConfiguration { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the modified on.
        /// </summary>
        /// <value>
        /// The modified on.
        /// </value>
        public DateTime? ModifiedOn { get; set; }

        /// <summary>
        /// Gets or sets the log visited document and source.
        /// </summary>
        /// <value>
        /// true, if log the visited document and source else false.
        /// </value>
        public bool LogVisitedDocumentAndSource { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is show separate companynews.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is show separate companynews; otherwise, <c>false</c>.
        /// </value>
        public bool IsShowSeparateWidgetForCompanyInternalNews { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is allow Nps feedback campaign.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is allow nps feedback campaign; otherwise, <c>false</c>.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public bool IsAllowNpsFeedbackCampaign { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether enable nps feedback campaign.
        /// </summary>
        /// <value>
        /// <c>true</c> if enable nps feedback campaign; otherwise, <c>false</c>.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public bool EnableNpsFeedbackCampaign { get; set; }

        /// <summary>
        /// Gets or sets the enable help desk chat at company level.
        /// </summary>
        /// <value>
        /// The enable help desk chat at company level.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "HelpDesk")]
        public bool EnableHelpDeskChatAtCompanyLevel { get; set; }

        /// <summary>
        /// Gets or sets the enable helpdesk chat.
        /// </summary>
        /// <value>
        /// The enable helpdesk chat.
        /// </value>
        public bool EnableHelpdeskChat { get; set; }

    }
}
