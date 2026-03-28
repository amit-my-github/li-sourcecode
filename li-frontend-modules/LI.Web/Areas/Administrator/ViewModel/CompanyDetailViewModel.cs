using LI.Core.Common.RegularExpressions;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Language;
using LI.Web.Core.Annotations;
using LI.Web.Core.Resources;
using LI.Web.ViewModel;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Company = LI.Core.Database.Tables.Company;

namespace LI.Web.Areas.Administrator.ViewModel
{

	/// <summary>
	/// Company detail view model class.
	/// </summary>
	public class CompanyDetailViewModel
	{
		#region Constructors & Finalizers

		/// <summary>
		/// Initializes a new instance of the <see cref="CompanyDetailViewModel"/> class.
		/// </summary>
		public CompanyDetailViewModel()
		{
			PilotTypeOptions = new List<SelectListItem>();
			CustomerSegmentItems = new List<SelectListItem>();
			Languages = new List<LanguageDetail>();
			CompanyLanguageAccesses = new List<CompanyLanguageAccess>();
			CompanyTypeOptions = new List<SelectListItem>();
			Publishers = new List<SelectListItem>();
			BillingMethods = new List<SelectListItem>();
			MetadataDeliveryFormats = new List<SelectListItem>();
			SubSiteAccessViewModel = new List<SubSiteAccessViewModel>();
		}

		#endregion

		/// <summary>
		/// Gets or sets the identifier.
		/// </summary>
		/// <value>
		/// The identifier.
		/// </value>
		[Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminCompanyDetailCompanyId))]
		public int? Id { get; set; }

		/// <summary>
		/// Gets or sets the name.
		/// </summary>
		/// <value>
		/// The name.
		/// </value>
		[Mandatory]
		[InputValidation]
		[MaximumLength(Company.Name)]
		[Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminCompanyDetailCustomerName))]
		public string Name { get; set; }

		/// <summary>
		/// Gets or sets the type of the company.
		/// </summary>
		/// <value>
		/// The type of the company.
		/// </value>
		[Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminCompanyDetailCustomerType))]
		public string CompanyType { get; set; }

		/// <summary>
		/// Gets or sets the primary contact.
		/// </summary>
		/// <value>
		/// The primary contact.
		/// </value>
		public CompanyPrimaryContactDetailViewModel PrimaryContact { get; set; }

		/// <summary>
		/// Gets or sets the contract start date.
		/// </summary>
		/// <value>
		/// The contract start date.
		/// </value>
		[Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.StartDate))]
		public string ContractStartDate { get; set; }

		/// <summary>
		/// Gets or sets the contract end date.
		/// </summary>
		/// <value>
		/// The contract end date.
		/// </value>
		[Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminCompanyDetailContractEndDate))]
		public string ContractEndDate { get; set; }

		/// <summary>
		/// Gets or sets the maximum users.
		/// </summary>
		/// <value>
		/// The maximum users.
		/// </value>
		[Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminCompanyDetailMaxUserInvalidMessage))]
		[RegularExpression(NumericRegex.Digit, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.AdminCompanyDetailMaxUserInvalidMessage))]
		public int MaxUsers { get; set; }

		/// <summary>
		/// Gets or sets the actual users.
		/// </summary>
		/// <value>
		/// The actual users.
		/// </value>
		[Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.InUse))]
		public int ActualUsers { get; set; }

		/// <summary>
		/// Gets or sets the free users.
		/// </summary>
		/// <value>
		/// The free users.
		/// </value>
		[Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminCompanyDetailFreeUsers))]
		public int FreeUsers { get; set; }

		/// <summary>
		/// Gets or sets the contract agreements.
		/// </summary>
		/// <value>
		/// The contract agreements.
		/// </value>
		[InputValidation]
		[Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminCompanyDetailContractAgreements))]
		public string ContractAgreements { get; set; }

		/// <summary>
		/// Gets or sets the is publisher.
		/// </summary>
		/// <value>
		/// The is publisher.
		/// </value>
		[Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Publisher))]
		public bool IsPublisher { get; set; }

		/// <summary>
		/// Gets or sets the publisher identifier.
		/// </summary>
		/// <value>
		/// The publisher identifier.
		/// </value>
		[Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminCompanyDetailPublisherName))]
		public int PublisherId { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether this instance is allow access to publisher subscription API.
		/// </summary>
		/// <value>
		///   <c>true</c> if this instance is allow access to publisher subscription API; otherwise, <c>false</c>.
		/// </value>
		[Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminCompanyDetailAllowAccessToPublisherSubscriptionApi))]
		public bool IsAllowAccessToPublisherSubscriptionApi { get; set; }

		/// <summary>
		/// Gets or sets the whitelisted ip address for publisher subscription API.
		/// </summary>
		/// <value>
		/// The whitelisted ip address for publisher subscription API.
		/// </value>
		[MaximumLength(Company.WhitelistedIpAddressForPublisherSubscriptionApi)]
		[Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminCompanyDetailPublisherIpAddress))]
		public string WhitelistedIpAddressForPublisherSubscriptionApi { get; set; }

		/// <summary>
		/// Gets or sets the is helpdesk.
		/// </summary>
		/// <value>
		/// The is helpdesk.
		/// </value>
		[Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminCompanyDetailHelpdeskAllow))]
		public bool IsHelpdesk { get; set; }

		/// <summary>
		/// Gets or sets the helpdesk email.
		/// </summary>
		/// <value>
		/// The helpdesk email.
		/// </value>
		[Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminCompanyDetailHelpdeskEmailAddress))]
		[RegularExpression(EmailAddressRegex.Email, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.InvalidEmail))]
		[MaximumLength(Company.HelpdeskEmail)]
		public string HelpdeskEmail { get; set; }

		/// <summary>
		/// Gets or sets the feedback text.
		/// </summary>
		/// <value>
		/// The feedback text.
		/// </value>
		[Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminCompanyDetailHelpdeskFeedbackText))]
		[MaximumLength(Company.FeedbackText)]
		public string FeedbackText { get; set; }

		/// <summary>
		/// Gets or sets the self service email suffixes.
		/// </summary>
		/// <value>
		/// The self service email suffixes.
		/// </value>
		[Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminCompanyDetailSelfServiceEmailSuffixes))]
		[InputValidation]
		public string SelfServiceEmailSuffixes { get; set; }

		/// <summary>
		/// Gets or sets the company options.
		/// </summary>
		/// <value>
		/// The company options.
		/// </value>
		public CompanyOptionViewModel CompanyOptions { get; set; }

		/// <summary>
		/// Gets or sets the send user mails after days.
		/// </summary>
		/// <value>
		/// The send user mails after days.
		/// </value>
		[MaximumLength(Company.SendUserMailsAfterDays)]
		[RegularExpression(NumericRegex.Digit, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = "AdminCompanyDetailSendUserMailingMessage")]
		public short? SendUserMailsAfterDays { get; set; }

		/// <summary>
		/// Gets or sets the company type options.
		/// </summary>
		/// <value>
		/// The company type options.
		/// </value>
		public ICollection<SelectListItem> CompanyTypeOptions { get; private set; }

		/// <summary>
		/// Gets or sets the customer segment items.
		/// </summary>
		/// <value>
		/// The customer segment items.
		/// </value>
		public ICollection<SelectListItem> CustomerSegmentItems { get; private set; }

		/// <summary>
		/// Gets or sets the sub site access view model.
		/// </summary>
		/// <value>
		/// The sub site access view model.
		/// </value>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists")]
		public List<SubSiteAccessViewModel> SubSiteAccessViewModel { get; private set; }

		/// <summary>
		/// Gets or sets the publishers.
		/// </summary>
		/// <value>
		/// The publishers.
		/// </value>
		public ICollection<SelectListItem> Publishers { get; private set; }

		/// <summary>
		/// Gets or Sets the Message of Light Box.
		/// </summary>
		public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

		/// <summary>
		/// Gets or sets the logged in user identifier.
		/// </summary>
		/// <value>
		/// The logged in user identifier.
		/// </value>
		public int? LoggedInUserId { get; set; }

		/// <summary>
		/// Gets or sets the pilot type options.
		/// </summary>
		/// <value>
		/// The pilot type options.
		/// </value>
		public ICollection<SelectListItem> PilotTypeOptions { get; private set; }

		/// <summary>
		/// Gets or sets the type of the pilot.
		/// </summary>
		/// <value>
		/// The type of the pilot.
		/// </value>
		[Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminCompanyDetailPilotType))]
		public string PilotType { get; set; }

		/// <summary>
		/// Gets or sets the type of the Knowhow Status.
		/// </summary>
		/// <value>
		/// The type of the Knowhow Status.
		/// </value>
		public string KnowhowStatus { get; set; }

		/// <summary>
		/// Gets or sets the customer segment identifier.
		/// </summary>
		/// <value>
		/// The customer segment identifier.
		/// </value>
		public long? CustomerSegmentId { get; set; }

		/// <summary>
		/// Gets or sets the billing email address.
		/// </summary>
		/// <value>
		/// The billing email address.
		/// </value>
		[InputValidation]
		[MaximumLength(Company.BillingEmailAddress)]
		[Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminCompanyBillingEmailAddress))]
		public string BillingEmailAddress { get; set; }

		/// <summary>
		/// Gets or sets the billing method.
		/// </summary>
		/// <value>
		/// The billing method.
		/// </value>
		[InputValidation]
		[Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminCompanyBillingMethod))]
		public string BillingMethod { get; set; }

		/// <summary>
		/// Gets or sets the billing methods.
		/// </summary>
		/// <value>
		/// The billing methods.
		/// </value>
		public ICollection<SelectListItem> BillingMethods { get; private set; }

		/// <summary>
		/// Gets or sets the metadata delivery format.
		/// </summary>
		/// <value>
		/// The metadata delivery format.
		/// </value>
		[Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminCompanyMetadataFormatType))]
		public string MetadataDeliveryFormat { get; set; }

		/// <summary>
		/// Gets or sets the metadata delivery formats.
		/// </summary>
		/// <value>
		/// The metadata delivery formats.
		/// </value>
		public ICollection<SelectListItem> MetadataDeliveryFormats { get; private set; }

		/// <summary>
		/// Gets or sets the account manager.
		/// </summary>
		/// <value>
		/// The account manager.
		/// </value>
		public string AccountManager { get; set; }

		/// <summary>
		/// Gets or sets the sap identifier.
		/// </summary>
		/// <value>
		/// The sap identifier.
		/// </value>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "SapId")]
		[MaximumLength(Company.SapIdHolding)]
		[RegularExpression(@"^\d*$", ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = "AdminCompanyDetailInvalidSapIdHoldingMessage")]
		[Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.SapIdHolding))]
		public string SapId { get; set; }

		/// <summary>
		/// Gets the languages.
		/// </summary>
		/// <value>
		/// The languages.
		/// </value>
		public ICollection<LanguageDetail> Languages { get; }

		/// <summary>
		/// Gets or sets the book code start value.
		/// </summary>
		/// <value>
		/// The book code start value.
		/// </value>
		[MaximumLength(Company.BookCodeStartValue)]
		[RegularExpression(NumericRegex.Digit, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = "AdminCompanyDetailStartValueForBookCodeMessage")]
		public int? BookCodeStartValue { get; set; }

		/// <summary>
		/// Gets or sets the sap identifier sold to.
		/// </summary>
		/// <value>
		/// The sap identifier sold to.
		/// </value>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "SapId")]
		[MaximumLength(Company.SapIdSoldTo)]
		[RegularExpression(@"^\d*$", ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = "AdminCompanyDetailInvalidSapIdSoldToMessage")]
		[Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.SapIdSoldTo))]
		public string SapIdSoldTo { get; set; }

		/// <summary>
		/// Gets or sets the sap identifier SapId billing.
		/// </summary>
		/// <value>
		/// The sap identifier SapId billing.
		/// </value>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "SapId")]
		[MaximumLength(Company.SapIdBilling)]
		[RegularExpression(@"^\d*$", ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = "AdminCompanyDetailInvalidSapIdBillingMessage")]
		[Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.SapIdBilling))]
		public string SapIdBilling { get; set; }

		/// <summary>
		/// Gets or sets the sap identifier SapId contact person.
		/// </summary>
		/// <value>
		/// The sap identifier SapId contact person.
		/// </value>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "SapId")]
		[MaximumLength(Company.SapIdContactPerson)]
		[RegularExpression(@"^\d*$", ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = "AdminCompanyDetailInvalidSapIdMessage")]
		[Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.SapIdContactPerson))]
		public string SapIdContactPerson { get; set; }

		/// <summary>
		/// Gets the company language accesses.
		/// </summary>
		/// <value>
		/// The company language accesses.
		/// </value>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists")]
		public List<CompanyLanguageAccess> CompanyLanguageAccesses { get; }

		/// <summary>
		/// Gets or sets the allow publisher to include book in academic bookshop.
		/// </summary>
		/// <value>
		/// The allow publisher to include book in academic bookshop.
		/// </value>
		[Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminAllowPublisherToIncludeBookInAcademicBookshop))]
		public bool AllowPublisherToIncludeBookInAcademicBookshop { get; set; }

		/// <summary>
		/// Gets or sets the simple text email.
		/// </summary>
		/// <value>
		/// true if send simple text email otherwise false.
		/// </value>
		[Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.SendEmailAsSimpleTextWithoutFormatting))]
		public bool SendNonHtmlHelpdeskEmail { get; set; }

		/// <summary>
		/// Gets or sets the billing information.
		/// </summary>
		/// <value>
		/// The billing information.
		/// </value>
		public BillingInformationViewModel BillingInformation { get; set; }
	}
}