using System;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Company
{
	/// <summary>
	/// Company detail class.
	/// </summary>
	public class CompanyDetail
	{
		#region Constructor

		/// <summary>
		/// Initializes a new instance of the <see cref="CompanyDetail"/> class.
		/// </summary>
		public CompanyDetail()
		{
			CustomerSegmentsGroup = new List<CustomerSegment>();
			CompanyLanguageAccesses = new List<CompanyLanguageAccess>();
			SelfServiceEmailSuffixes = new List<string>();
			CompanySubSiteAccess = new List<CompanySubSiteAccess>();
		}

		#endregion

		/// <summary>
		/// Gets or sets the identifier.
		/// </summary>
		/// <value>
		/// The identifier.
		/// </value>
		public int? Id { get; set; }

		/// <summary>
		/// Gets or sets the name.
		/// </summary>
		/// <value>
		/// The name.
		/// </value>
		public string Name { get; set; }

		/// <summary>
		/// Gets or sets the type of the company.
		/// </summary>
		/// <value>
		/// The type of the company.
		/// </value>
		public string CompanyType { get; set; }

		/// <summary>
		/// Gets or sets the primary contact.
		/// </summary>
		/// <value>
		/// The primary contact.
		/// </value>
		public CompanyContactDetail PrimaryContact { get; set; }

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
		/// Gets or sets the maximum users.
		/// </summary>
		/// <value>
		/// The maximum users.
		/// </value>
		public int MaxUsers { get; set; }

		/// <summary>
		/// Gets or sets the actual users.
		/// </summary>
		/// <value>
		/// The actual users.
		/// </value>
		public int ActualUsers { get; set; }

		/// <summary>
		/// Gets or sets the free users.
		/// </summary>
		/// <value>
		/// The free users.
		/// </value>
		public int FreeUsers { get; set; }

		/// <summary>
		/// Gets or sets the contract agreements.
		/// </summary>
		/// <value>
		/// The contract agreements.
		/// </value>
		public string ContractAgreements { get; set; }

		/// <summary>
		/// Gets or sets the is publisher.
		/// </summary>
		/// <value>
		/// The is publisher.
		/// </value>
		public bool? IsPublisher { get; set; }

		/// <summary>
		/// Gets or sets the publisher identifier.
		/// </summary>
		/// <value>
		/// The publisher identifier.
		/// </value>
		public int? PublisherId { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether this instance is allow access to publisher subscription API.
		/// </summary>
		/// <value>
		///   <c>true</c> if this instance is allow access to publisher subscription API; otherwise, <c>false</c>.
		/// </value>
		public bool IsAllowAccessToPublisherSubscriptionApi { get; set; }

		/// <summary>
		/// Gets or sets the whitelisted ip address for publisher subscription API.
		/// </summary>
		/// <value>
		/// The whitelisted ip address for publisher subscription API.
		/// </value>
		public string WhitelistedIpAddressForPublisherSubscriptionApi { get; set; }

		/// <summary>
		/// Gets or sets the is helpdesk.
		/// </summary>
		/// <value>
		/// The is helpdesk.
		/// </value>
		public bool? IsHelpdesk { get; set; }

		/// <summary>
		/// Gets or sets the helpdesk email.
		/// </summary>
		/// <value>
		/// The helpdesk email.
		/// </value>
		public string HelpdeskEmail { get; set; }

		/// <summary>
		/// Gets or sets the feedback text.
		/// </summary>
		/// <value>
		/// The feedback text.
		/// </value>
		public string FeedbackText { get; set; }

		/// <summary>
		/// Gets or sets the self service email suffixes.
		/// </summary>
		/// <value>
		/// The self service email suffixes.
		/// </value>
		public ICollection<string> SelfServiceEmailSuffixes { get; private set; }

		/// <summary>
		/// Gets or sets the company options.
		/// </summary>
		/// <value>
		/// The company options.
		/// </value>
		public CompanyOption CompanyOptions { get; set; }

		/// <summary>
		/// Gets or sets the send user mails after days.
		/// </summary>
		/// <value>
		/// The send user mails after days.
		/// </value>
		public short? SendUserMailsAfterDays { get; set; }

		/// <summary>
		/// Gets or sets the company sub site access.
		/// </summary>
		/// <value>
		/// The company sub site access.
		/// </value>
		public ICollection<CompanySubSiteAccess> CompanySubSiteAccess { get; private set; }

		/// <summary>
		/// Gets or sets the logged in user identifier.
		/// </summary>
		/// <value>
		/// The logged in user identifier.
		/// </value>
		public int? LoggedInUserId { get; set; }

		/// <summary>
		/// Gets or sets the type of the pilot.
		/// </summary>
		/// <value>
		/// The type of the pilot.
		/// </value>
		public string PilotType { get; set; }

		/// <summary>
		/// Gets or sets the customer segments group.
		/// </summary>
		/// <value>
		/// The customer segments group.
		/// </value>
		public ICollection<CustomerSegment> CustomerSegmentsGroup { get; private set; }

		/// <summary>
		/// Gets or sets the customer segment identifier.
		/// </summary>
		/// <value>
		/// The customer segment identifier.
		/// </value>
		public long? CustomerSegmentId { get; set; }

		/// <summary>
		/// Gets or sets the access code.
		/// </summary>
		/// <value>
		/// The access code.
		/// </value>
		public string BillingEmailAddress { get; set; }

		/// <summary>
		/// Gets or sets the access code.
		/// </summary>
		/// <value>
		/// The access code.
		/// </value>
		public string BillingMethod { get; set; }

		/// <summary>
		/// Gets or sets the metadata delivery format.
		/// </summary>
		/// <value>
		/// The metadata delivery format.
		/// </value>
		public string MetadataDeliveryFormat { get; set; }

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
		public string SapId { get; set; }

		/// <summary>
		/// Gets or sets the book code start value.
		/// </summary>
		/// <value>
		/// The book code start value.
		/// </value>
		public int? BookCodeStartValue { get; set; }

		/// <summary>
		/// Gets or sets the sap identifier sold to.
		/// </summary>
		/// <value>
		/// The sap identifier sold to.
		/// </value>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "SapId")]
		public string SapIdSoldTo { get; set; }

		/// <summary>
		/// Gets or sets the sap identifier billing.
		/// </summary>
		/// <value>
		/// The sap identifier billing.
		/// </value>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "SapId")]
		public string SapIdBilling { get; set; }

		/// <summary>
		/// Gets or sets the sap identifier contact person.
		/// </summary>
		/// <value>
		/// The sap identifier contact person.
		/// </value>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "SapId")]
		public string SapIdContactPerson { get; set; }

		/// <summary>
		/// Gets the company language accesses.
		/// </summary>
		/// <value>
		/// The company language accesses.
		/// </value>
		public ICollection<CompanyLanguageAccess> CompanyLanguageAccesses { get; }

		/// <summary>
		/// Gets or sets the allow publisher to include book in academic bookshop.
		/// </summary>
		/// <value>
		/// The allow publisher to include book in academic bookshop.
		/// </value>
		public bool AllowPublisherToIncludeBookInAcademicBookshop { get; set; }

		/// <summary>
		/// Gets or sets the send non html helpdesk Email.
		/// </summary>
		/// <value>
		///  true if send non html helpdesk Email otherwise false.
		/// </value>
		public bool SendNonHtmlHelpdeskEmail { get; set; }

		/// <summary>
		/// Gets or sets the billing information.
		/// </summary>
		/// <value>
		/// The billing information.
		/// </value>
		public BillingInformation BillingInformation { get; set; }
	}
}