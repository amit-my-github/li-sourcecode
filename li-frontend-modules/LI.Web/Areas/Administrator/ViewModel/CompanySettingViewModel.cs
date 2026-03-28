using LI.Core.Common.RegularExpressions;
using LI.Web.Core.Annotations;
using LI.Web.Core.Resources;
using LI.Web.ViewModel;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using MaximumLengthValue = LI.Core.Database.Tables.Company;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Company setting view model class
    /// </summary>
    public class CompanySettingViewModel
    {
        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        [Mandatory]
        [InputValidation]
        [MaximumLength(MaximumLengthValue.Name)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Name))]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the address.
        /// </summary>
        /// <value>
        /// The address.
        /// </value>
        [Mandatory]
        [InputValidation]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.CompanySettingAddress))]
        public string Address { get; set; }

        /// <summary>;
        /// Gets or sets the postcode.
        /// </summary>
        /// <value>
        /// The postcode.
        /// </value>
        [Mandatory]
        [InputValidation]
        [MaximumLength(MaximumLengthValue.Postcode)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.CompanySettingPostcode))]
        public string Postcode { get; set; }

        /// <summary>
        /// Gets or sets the place.
        /// </summary>
        /// <value>
        /// The place.
        /// </value>
        [Mandatory]
        [InputValidation]
        [MaximumLength(MaximumLengthValue.Place)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.CompanySettingPlace))]
        public string Place { get; set; }

        /// <summary>
        /// Gets or sets the contactperson name.
        /// </summary>
        /// <value>
        /// The contactperson name.
        /// </value>
        [Mandatory]
        [InputValidation]
        [MaximumLength(MaximumLengthValue.ContactPersonName)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Name))]
        public string ContactPersonName { get; set; }

        /// <summary>
        /// Gets or sets the phonenumber.
        /// </summary>
        /// <value>
        /// The phonenumber.
        /// </value>
        [Mandatory]
        [InputValidation]
        [MaximumLength(MaximumLengthValue.PhoneNo)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.TelephoneNumber))]
        [RegularExpression(TelephoneRegex.Telephone, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.InvalidPhoneNo))]
        public string PhoneNumber { get; set; }

        /// <summary>
        /// Gets or sets the emailaddress.
        /// </summary>
        /// <value>
        /// The emailaddress.
        /// </value>
        [Mandatory]
        [RegularExpression(EmailAddressRegex.Email, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.InvalidEmail))]
        [MaximumLength(MaximumLengthValue.ContactPersonEmailAddress)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.EmailAddress))]
        public string EmailAddress { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [help desk available].
        /// </summary>
        /// <value>
        /// <c>true</c> if [is help desk available]; otherwise, <c>false</c>.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.CompanySettingAvailableHelpdesk))]
        public bool HelpdeskAvailable { get; set; }

        /// <summary>
        /// Gets or sets the help desk email.
        /// </summary>
        /// <value>
        /// The help desk email.
        /// </value>
        [RegularExpression(EmailAddressRegex.Email, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.InvalidEmail))]
        [MaximumLength(MaximumLengthValue.HelpdeskEmail)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.EmailAddress))]
        public string HelpdeskEmail { get; set; }

        /// <summary>
        /// Gets or sets the text on feedback page.
        /// </summary>
        /// <value>
        /// The text on feedback page.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.CompanySettingFeedbackPageText))]
        public string CompanySettingTextOnFeedbackPage { get; set; }

        /// <summary>
        /// Gets or Sets the Message of Light Box.
        /// </summary>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

        /// <summary>
        /// Gets or Sets the companysetting siteconfiguration viewmodel.
        /// </summary>
        public List<CompanySettingSiteConfigurationViewModel> CompanySettingSiteConfigurationViewModel { get; set; }

        /// <summary>
        /// Gets or sets the log visited document and source.
        /// </summary>
        /// <value>
        /// true, if log the visited document and source else false.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.CompanyDetailOptionLogVisitedDocumentAndSource))]
        public bool LogVisitedDocumentAndSource { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is show separate companynews.
        /// </summary>
        /// <value>
        /// true,if this instance is show separate companynews; else false.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.IsShowSeparateWidgetForCompanyInternalNews))]
        public bool IsShowSeparateWidgetForCompanyInternalNews { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is allow Nps feedback campaign.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is allow Nps feedback campaign; otherwise, <c>false</c>.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public bool IsAllowNpsFeedbackCampaign { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is enable nps feedback campaign.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is enable nps feedback campaign; otherwise, <c>false</c>.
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
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminCompanyDetailOptionEnableHelpdeskChat))]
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