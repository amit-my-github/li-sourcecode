using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.Company;
using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using CompanyData = LI.Data.Entity.CompanyData;
using CompanyDetails = LI.Model.BusinessModel.Company.CompanyDetail;

namespace LI.BusinessLayer.Test.Company
{
	/// <summary>
	/// Company management test data.
	/// </summary>
	public static class CompanyManagementTestData
	{
		#region Properties

		/// <summary>
		/// Gets the company.
		/// </summary>
		/// <value>
		/// The company.
		/// </value>
		public static Data.Entity.Company Company => new Data.Entity.Company
		{
			CompID = 1,
			Name = "test",
			ConPerName = "harshad",
			PriContPerFunction = "Test",
			PhoneNo = "111",
			PriContPerEmailAdd = "harshad@test.com",
			Postcode = "380025",
			City = "Ahmedabad",
			Contract_Start = new DateTime(2016, 05, 01, 00, 00, 00, DateTimeKind.Unspecified),
			Contract_End = new DateTime(2020, 12, 01, 00, 00, 00, DateTimeKind.Unspecified),
			MaxUsers = 10,
			ContractAgreements = "Aggreements",
			IsPublisher = true,
			PublisherID = 10,
			WhitelistedIpAddressForPublisherSubscriptionApi = "10.0.0.3",
			IsHelpdesk = true,
			HelpdeskEmail = "test@test.com",
			FeedbackText = "test feedback",
			SendBlockNotification = true,
			EnableEnhancedInternalKnowHowAccess = true,
			IsDisplayKnowhowOnPhp = true,
			IsSendUserMailsForPilot = true,
			SendUserMailsAfterDays = 10,
			IsExcludeKluwerAccessRightsCheck = true,
			IsAllowAccessToPublisherSubscriptionApi = true,
			IsAllowInternalContent = true,
			AllowSelfService = true,
			EnableHelpDeskChat = true,
			IsReportingtoPublisher = true,
			IsNoAutocorrectKluwerAccessRights = true,
			NotifyInternalNews = true,
			IsUseKluwerEIP = true,
			IsMailtoAdmins = true,
			IsAllowAccountDeactivation = true,
			AllowInterCompanyDossierSharing = true,
			ModifiedOn = DateTime.Now,
			LogVisitedDocumentAndSource = true,
			IsAllowNpsFeedbackCampaign = false,
			EnableNpsFeedbackCampaign = true,
			CustomerSegmentId = 10,
			InvoiceAddress = "test address",
			InvoiceCity = "test city",
			InvoicePostCode = "123",
			InvoiceEmailAddress = "user@invoice.comx"
		};

		/// <summary>
		/// Gets the email suffixes.
		/// </summary>
		/// <value>
		/// The email suffixes.
		/// </value>
		public static ICollection<string> EmailSuffixes
		{
			get
			{
				var emailSuffixes = new Collection<string>
					{
						"test.com",
						"new.com"
					};
				return emailSuffixes;
			}
		}

		/// <summary>
		/// Gets the company site access data.
		/// </summary>
		/// <value>
		/// The company site access data.
		/// </value>
		public static ICollection<CompanySiteAccess> CompanySiteAccessData => new Collection<CompanySiteAccess>
		{
			new CompanySiteAccess {CompID = 1, SiteID = 1, ThemeColor = "#ff0000"},
			new CompanySiteAccess {CompID = 1, SiteID = 2, ThemeColor = "#00ff04"}
		};

		/// <summary>
		/// Gets the expected company sub site access data.
		/// </summary>
		/// <value>
		/// The expected company sub site access data.
		/// </value>
		public static ICollection<CompanySubSiteAccess> ExpectedCompanySubSiteAccessData => new Collection<CompanySubSiteAccess>
		{
			new CompanySubSiteAccess { LogoImage = new byte[] { 100, 32, 31, 24 }, LogoImageContentType = "image/jpeg", IsLogoExists = true},
			new CompanySubSiteAccess {LogoImage = new byte[] { 100, 32, 31, 24 }, LogoImageContentType = "image/png", IsLogoExists = true}
		};

		/// <summary>
		/// Gets the company data.
		/// </summary>
		/// <value>
		/// The company data.
		/// </value>
		public static ICollection<CompanyData> CompanyData => new Collection<CompanyData>
		{
			new CompanyData { LogoImage = new byte[] { 100, 32, 31, 24 }, LogoImageContentType = "image/jpeg"},
			new CompanyData {LogoImage = new byte[] { 100, 32, 31, 24 }, LogoImageContentType = "image/png"}
		};

		/// <summary>
		/// Gets the expected company data.
		/// </summary>
		/// <value>
		/// The expected company data.
		/// </value>
		public static Data.Entity.Company ExpectedCompanyData => new Data.Entity.Company
		{
			CompID = 1,
			Name = "test",
			ConPerName = "harshad",
			PriContPerFunction = "Test",
			PhoneNo = "111",
			PriContPerEmailAdd = "harshad@test.com",
			Postcode = "380025",
			City = "Ahmedabad",
			Contract_Start = new DateTime(2016, 05, 01, 00, 00, 00, DateTimeKind.Unspecified),
			Contract_End = new DateTime(2020, 12, 01, 00, 00, 00, DateTimeKind.Unspecified),
			MaxUsers = 10,
			ContractAgreements = "Aggreements",
			IsPublisher = true,
			PublisherID = 10,
			WhitelistedIpAddressForPublisherSubscriptionApi = "10.0.0.3",
			IsHelpdesk = true,
			HelpdeskEmail = "test@test.com",
			FeedbackText = "test feedback",
			SendBlockNotification = true,
			EnableEnhancedInternalKnowHowAccess = true,
			IsDisplayKnowhowOnPhp = true,
			IsSendUserMailsForPilot = true,
			SendUserMailsAfterDays = 10,
			IsExcludeKluwerAccessRightsCheck = true,
			IsAllowAccessToPublisherSubscriptionApi = true,
			IsAllowInternalContent = true,
			AllowSelfService = true,
			EnableHelpDeskChat = true,
			IsReportingtoPublisher = true,
			IsNoAutocorrectKluwerAccessRights = true,
			NotifyInternalNews = true,
			IsUseKluwerEIP = true,
			IsMailtoAdmins = true,
			IsAllowAccountDeactivation = true,
			AllowInterCompanyDossierSharing = true,
			CompanyType = CompanyType.Regular,
			LogVisitedDocumentAndSource = true,
			CustomerSegmentId = 10
		};

		/// <summary>
		/// Gets the expected company site access data.
		/// </summary>
		/// <value>
		/// The expected company site access data.
		/// </value>
		public static ICollection<CompanySiteAccess> ExpectedCompanySiteAccessData => new Collection<CompanySiteAccess>
		{
			new CompanySiteAccess {CompID = 1, SiteID = 1, ThemeColor = "#ff0000"},
			new CompanySiteAccess {CompID = 1, SiteID = 2, ThemeColor = "#00ff04"}
		};

		/// <summary>
		/// Gets the user basic information.
		/// </summary>
		/// <value>
		/// The user basic information.
		/// </value>
		public static AppUserDTO UserBasicInformation => new AppUserDTO { UserID = 1, FullName = "Harshad Rathod", Email = "harshad.rathod@gatewaytechnolabs.co.in", CompanyName = "test", CompID = 526, IsEmailVerified = true };

		/// <summary>
		/// Gets the user basic information alternative user identifier.
		/// </summary>
		/// <value>
		/// The user basic information alternative user identifier.
		/// </value>
		public static AppUserDTO UserBasicInformationAlternativeUserId => new AppUserDTO { UserID = 1, FullName = "Harshad Rathod", Email = "", CompanyName = "test", CompID = 526, IsEmailVerified = true, AlternativeUserID = "test@test.com" };

		/// <summary>
		/// Gets the update company detail.
		/// </summary>
		/// <value>
		/// The update company detail.
		/// </value>
		public static CompanyDetails UpdateCompanyDetail
		{
			get
			{
				var data = new CompanyDetails
				{
					Id = 1,
					Name = "test",
					PrimaryContact = PrimaryContactDetails,
					CompanyType = CompanyType.Regular,
					ContractStartDate = new DateTime(2016, 05, 01, 00, 00, 00, DateTimeKind.Unspecified),
					ContractEndDate = new DateTime(2020, 12, 01, 00, 00, 00, DateTimeKind.Unspecified),
					ContractAgreements = "Aggreements",
					MaxUsers = 10,
					IsPublisher = true,
					PublisherId = 10,
					IsAllowAccessToPublisherSubscriptionApi = true,
					WhitelistedIpAddressForPublisherSubscriptionApi = "10.0.0.3",
					IsHelpdesk = true,
					HelpdeskEmail = "test@test.com",
					FeedbackText = "test feedback",
					SendUserMailsAfterDays = 10,
					CompanyOptions = CompanyOption,
					LoggedInUserId = 1,
					CustomerSegmentId = 10
				};
				data.CompanySubSiteAccess.AddRange(SubSiteAccesses);
				data.SelfServiceEmailSuffixes.AddRange(EmailSuffixes);
				data.CompanyLanguageAccesses.AddRange(CompanyLanguageAccessList);
				return data;
			}
		}

		/// <summary>
		/// Gets the update company detail when alumni type is exists.
		/// </summary>
		/// <value>
		/// The update company detail when alumni type is exists.
		/// </value>
		public static CompanyDetails UpdateCompanyDetailWhenAlumniTypeIsExists
		{
			get
			{
				var data = new CompanyDetails
				{
					Id = 1,
					Name = "test",
					PrimaryContact = PrimaryContactDetails,
					CompanyType = CompanyType.Alumni,
					ContractStartDate = new DateTime(2016, 05, 01, 00, 00, 00, DateTimeKind.Unspecified),
					ContractEndDate = new DateTime(2020, 12, 01, 00, 00, 00, DateTimeKind.Unspecified),
					ContractAgreements = "Aggreements",
					MaxUsers = 10,
					IsPublisher = true,
					PublisherId = 10,
					IsAllowAccessToPublisherSubscriptionApi = true,
					WhitelistedIpAddressForPublisherSubscriptionApi = "10.0.0.3",
					IsHelpdesk = true,
					HelpdeskEmail = "test@test.com",
					FeedbackText = "test feedback",
					SendUserMailsAfterDays = 10,
					CompanyOptions = CompanyOption,
					LoggedInUserId = 1,
					CustomerSegmentId = 10
				};
				data.CompanySubSiteAccess.AddRange(SubSiteAccesses);
				data.SelfServiceEmailSuffixes.AddRange(EmailSuffixes);
				data.CompanyLanguageAccesses.AddRange(CompanyLanguageAccessList);
				return data;
			}
		}
		/// <summary>
		/// Gets the update company detail.
		/// </summary>
		/// <value>
		/// The update company detail.
		/// </value>
		public static CompanyDetails UpdateActivateCompany
		{
			get
			{
				var data = new CompanyDetails
				{
					Id = 1,
					Name = "test",
					PrimaryContact = PrimaryContactDetails,
					CompanyType = CompanyType.Regular,
					ContractStartDate = new DateTime(2016, 05, 01, 00, 00, 00, DateTimeKind.Unspecified),
					ContractEndDate = DateTime.Now.AddYears(1),
					ContractAgreements = "Aggreements",
					MaxUsers = 10,
					IsPublisher = true,
					PublisherId = 10,
					IsAllowAccessToPublisherSubscriptionApi = true,
					WhitelistedIpAddressForPublisherSubscriptionApi = "10.0.0.3",
					IsHelpdesk = true,
					HelpdeskEmail = "test@test.com",
					FeedbackText = "test feedback",
					SendUserMailsAfterDays = 10,
					CompanyOptions = CompanyOption,
					LoggedInUserId = 0
				};
				data.CompanySubSiteAccess.AddRange(SubSiteAccesses);
				data.SelfServiceEmailSuffixes.AddRange(EmailSuffixes);
				data.CompanyLanguageAccesses.AddRange(CompanyLanguageAccessList);
				return data;
			}
		}

		/// <summary>
		/// Gets the update company detail.
		/// </summary>
		/// <value>
		/// The update company detail.
		/// </value>
		public static CompanyDetails UpdateExpireCompany
		{
			get
			{
				var data = new CompanyDetails
				{
					Id = 1,
					Name = "test",
					PrimaryContact = PrimaryContactDetails,
					CompanyType = CompanyType.Regular,
					ContractStartDate = new DateTime(2016, 05, 01, 00, 00, 00, DateTimeKind.Unspecified),
					ContractEndDate = new DateTime(2017, 01, 01, 00, 00, 00, DateTimeKind.Unspecified),
					ContractAgreements = "Aggreements",
					MaxUsers = 10,
					IsPublisher = true,
					PublisherId = 10,
					IsAllowAccessToPublisherSubscriptionApi = true,
					WhitelistedIpAddressForPublisherSubscriptionApi = "10.0.0.3",
					IsHelpdesk = true,
					HelpdeskEmail = "test@test.com",
					FeedbackText = "test feedback",
					SendUserMailsAfterDays = 10,
					CompanyOptions = CompanyOption,
					LoggedInUserId = 0
				};
				data.CompanySubSiteAccess.AddRange(SubSiteAccesses);
				data.SelfServiceEmailSuffixes.AddRange(EmailSuffixes);
				data.CompanyLanguageAccesses.AddRange(CompanyLanguageAccessList);
				return data;
			}
		}

		/// <summary>
		/// Gets the company.
		/// </summary>
		/// <value>
		/// The company.
		/// </value>
		public static Data.Entity.Company ActivateCompany => new Data.Entity.Company
		{
			CompID = 1,
			Name = "test",
			ConPerName = "jainik",
			PriContPerFunction = "Test",
			PhoneNo = "111",
			PriContPerEmailAdd = "jainik@test.com",
			Postcode = "380025",
			City = "Ahmedabad",
			Contract_Start = new DateTime(2005, 05, 01, 00, 00, 00, DateTimeKind.Unspecified),
			Contract_End = DateTime.Now.AddDays(1),
			MaxUsers = 10,
			ContractAgreements = "Aggreements",
			IsPublisher = true,
			PublisherID = 10,
			WhitelistedIpAddressForPublisherSubscriptionApi = "10.0.0.3",
			IsHelpdesk = true,
			HelpdeskEmail = "test@test.com",
			FeedbackText = "test feedback",
			SendBlockNotification = true,
			EnableEnhancedInternalKnowHowAccess = true,
			IsDisplayKnowhowOnPhp = true,
			IsSendUserMailsForPilot = true,
			SendUserMailsAfterDays = 10,
			IsExcludeKluwerAccessRightsCheck = true,
			IsAllowAccessToPublisherSubscriptionApi = true,
			IsAllowInternalContent = true,
			AllowSelfService = true,
			EnableHelpDeskChat = true,
			IsReportingtoPublisher = true,
			IsNoAutocorrectKluwerAccessRights = true,
			NotifyInternalNews = true,
			IsUseKluwerEIP = true,
			IsMailtoAdmins = true,
			IsAllowAccountDeactivation = true,
			AllowInterCompanyDossierSharing = true,
			ModifiedOn = DateTime.Now,
			LogVisitedDocumentAndSource = true
		};

		/// <summary>
		/// Gets the company.
		/// </summary>
		/// <value>
		/// The company.
		/// </value>
		public static Data.Entity.Company DeactivateCompany => new Data.Entity.Company
		{
			CompID = 1,
			Name = "test",
			ConPerName = "jainik",
			PriContPerFunction = "Test",
			PhoneNo = "111",
			PriContPerEmailAdd = "jainik@test.com",
			Postcode = "380025",
			City = "Ahmedabad",
			Contract_Start = new DateTime(2016, 05, 01, 00, 00, 00, DateTimeKind.Unspecified),
			Contract_End = new DateTime(2025, 12, 01, 00, 00, 00, DateTimeKind.Unspecified),
			MaxUsers = 10,
			ContractAgreements = "Aggreements",
			IsPublisher = true,
			PublisherID = 10,
			WhitelistedIpAddressForPublisherSubscriptionApi = "10.0.0.3",
			IsHelpdesk = true,
			HelpdeskEmail = "test@test.com",
			FeedbackText = "test feedback",
			SendBlockNotification = true,
			EnableEnhancedInternalKnowHowAccess = true,
			IsDisplayKnowhowOnPhp = true,
			IsSendUserMailsForPilot = true,
			SendUserMailsAfterDays = 10,
			IsExcludeKluwerAccessRightsCheck = true,
			IsAllowAccessToPublisherSubscriptionApi = true,
			IsAllowInternalContent = true,
			AllowSelfService = true,
			EnableHelpDeskChat = true,
			IsReportingtoPublisher = true,
			IsNoAutocorrectKluwerAccessRights = true,
			NotifyInternalNews = true,
			IsUseKluwerEIP = true,
			IsMailtoAdmins = true,
			IsAllowAccountDeactivation = true,
			AllowInterCompanyDossierSharing = true,
			ModifiedOn = DateTime.Now,
			LogVisitedDocumentAndSource = true
		};

		/// <summary>
		/// Gets the update company detail with maximum user.
		/// </summary>
		/// <value>
		/// The update company detail with maximum user.
		/// </value>
		public static CompanyDetails UpdateCompanyDetailWithMaxUser
		{
			get
			{
				var data = new CompanyDetails
				{
					Id = 1,
					Name = "test",
					PrimaryContact = PrimaryContactDetails,
					CompanyType = CompanyType.Regular,
					ContractStartDate = new DateTime(2016, 05, 01, 00, 00, 00, DateTimeKind.Unspecified),
					ContractEndDate = new DateTime(2020, 12, 01, 00, 00, 00, DateTimeKind.Unspecified),
					ContractAgreements = "Aggreements",
					MaxUsers = 9,
					IsPublisher = true,
					PublisherId = 10,
					IsAllowAccessToPublisherSubscriptionApi = true,
					WhitelistedIpAddressForPublisherSubscriptionApi = "10.0.0.3",
					IsHelpdesk = true,
					HelpdeskEmail = "test@test.com",
					FeedbackText = "test feedback",
					SendUserMailsAfterDays = 10,
					CompanyOptions = CompanyOption,
					LoggedInUserId = 1
				};
				data.CompanySubSiteAccess.AddRange(SubSiteAccesses);
				data.SelfServiceEmailSuffixes.AddRange(EmailSuffixes);
				data.CompanyLanguageAccesses.AddRange(CompanyLanguageAccessList);
				return data;
			}
		}

		/// <summary>
		/// Gets the update company detail for self service email suffix.
		/// </summary>
		/// <value>
		/// The update company detail for self service email suffix.
		/// </value>
		public static CompanyDetails UpdateCompanyDetailForSelfServiceEmailSuffix
		{
			get
			{
				var data = new CompanyDetails
				{
					Id = 1,
					Name = "test",
					PrimaryContact = PrimaryContactDetails,
					CompanyType = CompanyType.Regular,
					ContractStartDate = new DateTime(2016, 05, 01, 00, 00, 00, DateTimeKind.Unspecified),
					ContractEndDate = new DateTime(2020, 12, 01, 00, 00, 00, DateTimeKind.Unspecified),
					ContractAgreements = "Aggreements",
					MaxUsers = 10,
					IsPublisher = true,
					PublisherId = 10,
					IsAllowAccessToPublisherSubscriptionApi = true,
					WhitelistedIpAddressForPublisherSubscriptionApi = "10.0.0.3",
					IsHelpdesk = true,
					HelpdeskEmail = "test@test.com",
					FeedbackText = "test feedback",
					SendUserMailsAfterDays = 10,
					CompanyOptions = CompanyOptionForSelfServiceEmailSuffix,
					LoggedInUserId = 1
				};
				data.CompanySubSiteAccess.AddRange(SubSiteAccesses);
				data.SelfServiceEmailSuffixes.AddRange(EmailSuffixes);
				data.CompanyLanguageAccesses.AddRange(CompanyLanguageAccessList);
				return data;
			}
		}

		/// <summary>
		/// Gets the add company detail.
		/// </summary>
		/// <value>
		/// The add company detail.
		/// </value>
		public static CompanyDetails AddCompanyDetail
		{
			get
			{
				var data = new CompanyDetails
				{
					Id = 1,
					Name = "test",
					PrimaryContact = PrimaryContactDetails,
					CompanyType = CompanyType.Regular,
					ContractStartDate = new DateTime(2016, 05, 01, 00, 00, 00, DateTimeKind.Unspecified),
					ContractEndDate = new DateTime(2020, 12, 01, 00, 00, 00, DateTimeKind.Unspecified),
					ContractAgreements = "Aggreements",
					MaxUsers = 10,
					IsPublisher = true,
					PublisherId = 10,
					IsAllowAccessToPublisherSubscriptionApi = true,
					WhitelistedIpAddressForPublisherSubscriptionApi = "10.0.0.3",
					IsHelpdesk = true,
					HelpdeskEmail = "test@test.com",
					FeedbackText = "test feedback",
					SendUserMailsAfterDays = 10,
					CompanyOptions = CompanyOption,
					LoggedInUserId = 1,
					CustomerSegmentId = 10
				};
				data.CompanySubSiteAccess.AddRange(SubSiteAccesses);
				data.SelfServiceEmailSuffixes.AddRange(EmailSuffixes);
				data.CompanyLanguageAccesses.AddRange(CompanyLanguageAccessList);
				return data;
			}
		}


		/// <summary>
		/// Gets the add company detail company type alumni.
		/// </summary>
		/// <value>
		/// The add company detail company type alumni.
		/// </value>
		public static CompanyDetails AddCompanyDetailCompanyTypeAlumni
		{
			get
			{
				var data = new CompanyDetails
				{
					Id = 1,
					Name = "test",
					PrimaryContact = PrimaryContactDetails,
					CompanyType = CompanyType.Alumni,
					ContractStartDate = new DateTime(2016, 05, 01, 00, 00, 00, DateTimeKind.Unspecified),
					ContractEndDate = new DateTime(2020, 12, 01, 00, 00, 00, DateTimeKind.Unspecified),
					ContractAgreements = "Aggreements",
					MaxUsers = 10,
					IsPublisher = true,
					PublisherId = 10,
					IsAllowAccessToPublisherSubscriptionApi = true,
					WhitelistedIpAddressForPublisherSubscriptionApi = "10.0.0.3",
					IsHelpdesk = true,
					HelpdeskEmail = "test@test.com",
					FeedbackText = "test feedback",
					SendUserMailsAfterDays = 10,
					CompanyOptions = CompanyOption,
					LoggedInUserId = 1,
					CustomerSegmentId = 10
				};
				data.CompanySubSiteAccess.AddRange(SubSiteAccesses);
				data.SelfServiceEmailSuffixes.AddRange(EmailSuffixes);
				data.CompanyLanguageAccesses.AddRange(CompanyLanguageAccessList);
				return data;
			}
		}

		/// <summary>
		/// Gets the add company detail self service email suffix required.
		/// </summary>
		/// <value>
		/// The add company detail self service email suffix required.
		/// </value>
		public static CompanyDetails AddCompanyDetailSelfServiceEmailSuffixRequired
		{
			get
			{
				var data = new CompanyDetails
				{
					Id = 1,
					Name = "test",
					PrimaryContact = PrimaryContactDetails,
					CompanyType = CompanyType.Regular,
					ContractStartDate = new DateTime(2016, 05, 01, 00, 00, 00, DateTimeKind.Unspecified),
					ContractEndDate = new DateTime(2020, 12, 01, 00, 00, 00, DateTimeKind.Unspecified),
					ContractAgreements = "Aggreements",
					MaxUsers = 10,
					IsPublisher = true,
					PublisherId = 10,
					IsAllowAccessToPublisherSubscriptionApi = true,
					WhitelistedIpAddressForPublisherSubscriptionApi = "10.0.0.3",
					IsHelpdesk = true,
					HelpdeskEmail = "test@test.com",
					FeedbackText = "test feedback",
					SendUserMailsAfterDays = 10,
					CompanyOptions = CompanyOption,
					LoggedInUserId = 1
				};
				data.CompanySubSiteAccess.AddRange(SubSiteAccesses);
				return data;
			}
		}

		/// <summary>
		/// Gets the add company detail self service email suffix invalid domain.
		/// </summary>
		/// <value>
		/// The add company detail self service email suffix invalid domain.
		/// </value>
		public static CompanyDetails AddCompanyDetailSelfServiceEmailSuffixInvalidDomain
		{
			get
			{
				var data = new CompanyDetails
				{
					Id = 1,
					Name = "test",
					PrimaryContact = PrimaryContactDetails,
					CompanyType = CompanyType.Regular,
					ContractStartDate = new DateTime(2016, 05, 01, 00, 00, 00, DateTimeKind.Unspecified),
					ContractEndDate = new DateTime(2020, 12, 01, 00, 00, 00, DateTimeKind.Unspecified),
					ContractAgreements = "Aggreements",
					MaxUsers = 10,
					IsPublisher = true,
					PublisherId = 10,
					IsAllowAccessToPublisherSubscriptionApi = true,
					WhitelistedIpAddressForPublisherSubscriptionApi = "10.0.0.3",
					IsHelpdesk = true,
					HelpdeskEmail = "test@test.com",
					FeedbackText = "test feedback",
					SendUserMailsAfterDays = 10,
					CompanyOptions = CompanyOption,
					LoggedInUserId = 1
				};
				data.CompanySubSiteAccess.AddRange(SubSiteAccesses);
				data.SelfServiceEmailSuffixes.AddRange(EmailSuffixesInvalidDomain);
				return data;
			}
		}

		/// <summary>
		/// Gets the null email suffixes.
		/// </summary>
		/// <value>
		/// The null email suffixes.
		/// </value>
		public static ICollection<string> NullEmailSuffixes => null;

		/// <summary>
		/// Gets the email suffixes invalid domain.
		/// </summary>
		/// <value>
		/// The email suffixes invalid domain.
		/// </value>
		public static ICollection<string> EmailSuffixesInvalidDomain
		{
			get
			{
				var emailSuffixes = new Collection<string>
					{
						"test",
						"new"
					};
				return emailSuffixes;
			}
		}

		/// <summary>
		/// Gets the primary contact details.
		/// </summary>
		/// <value>
		/// The primary contact details.
		/// </value>
		private static CompanyContactDetail PrimaryContactDetails => new CompanyContactDetail
		{
			Name = "harshad",
			FunctionArea = "Test",
			PhoneNo = "111",
			EmailAddress = "harshad@test.com",
			Postcode = "380025",
			City = "Ahmedabad"
		};

		/// <summary>
		/// Gets the company option.
		/// </summary>
		/// <value>
		/// The company option.
		/// </value>
		private static CompanyOption CompanyOption => new CompanyOption
		{
			SendBlockNotification = true,
			EnableEnhancedInternalKnowhowAccess = true,
			IsDisplayKnowhowOnPhp = true,
			IsSendUserMailsForPilot = true,
			IsExcludeKluwerAccessRightsCheck = true,
			IsAllowInternalContent = false,
			IsAllowSelfService = true,
			EnableHelpdeskChat = true,
			IsAllowReportingToPublisher = true,
			IsNoAutocorrectKluwerAccessRights = true,
			NotifyInternalNews = true,
			IsUseKluwerEip = true,
			IsMailtoAdmins = true,
			IsAllowAccountDeactivation = false,
			AllowInterCompanyDossierSharing = true,
			AllowToLoginViaAutoLoginToken = false
		};

		/// <summary>
		/// Gets the company option for self service email suffix.
		/// </summary>
		/// <value>
		/// The company option for self service email suffix.
		/// </value>
		private static CompanyOption CompanyOptionForSelfServiceEmailSuffix => new CompanyOption
		{
			SendBlockNotification = true,
			EnableEnhancedInternalKnowhowAccess = true,
			IsDisplayKnowhowOnPhp = true,
			IsSendUserMailsForPilot = true,
			IsExcludeKluwerAccessRightsCheck = true,
			IsAllowInternalContent = true,
			IsAllowSelfService = false,
			EnableHelpdeskChat = true,
			IsAllowReportingToPublisher = true,
			IsNoAutocorrectKluwerAccessRights = true,
			NotifyInternalNews = true,
			IsUseKluwerEip = true,
			IsMailtoAdmins = true,
			IsAllowAccountDeactivation = false,
			AllowToLoginViaAutoLoginToken = false,
			AllowInterCompanyDossierSharing = true
		};

		/// <summary>
		/// Gets the sub site accesses.
		/// </summary>
		/// <value>
		/// The sub site accesses.
		/// </value>
		private static ICollection<CompanySubSiteAccess> SubSiteAccesses => new Collection<CompanySubSiteAccess>
		{
			new CompanySubSiteAccess {ThemeColor = "#ff0000",SubSiteId = 1,IsLogoExists = true, LogoImage = new byte[] { 100, 32, 31, 24 }, LogoImageContentType = "image/jpeg"},
			new CompanySubSiteAccess {ThemeColor = "#00ff04",SubSiteId = 2,IsLogoExists = true, LogoImage = new byte[] { 100, 32, 31, 24 }, LogoImageContentType = "image/png"}
		};

		/// <summary>
		/// Gets the add company detail pilot send user mailing required.
		/// </summary>
		/// <value>
		/// The add company detail pilot send user mailing required.
		/// </value>
		public static CompanyDetails AddCompanyDetailPilotSendUserMailingRequired
		{
			get
			{
				var data = new CompanyDetails
				{
					Id = 1,
					Name = "test",
					PrimaryContact = PrimaryContactDetails,
					CompanyType = CompanyType.Regular,
					ContractStartDate = new DateTime(2016, 05, 01, 00, 00, 00, DateTimeKind.Unspecified),
					ContractEndDate = new DateTime(2020, 12, 01, 00, 00, 00, DateTimeKind.Unspecified),
					ContractAgreements = "Aggreements",
					MaxUsers = 10,
					IsPublisher = true,
					PublisherId = 10,
					IsAllowAccessToPublisherSubscriptionApi = true,
					WhitelistedIpAddressForPublisherSubscriptionApi = "10.0.0.3",
					IsHelpdesk = true,
					HelpdeskEmail = "test@test.com",
					FeedbackText = "test feedback",
					CompanyOptions = CompanyOption,
					LoggedInUserId = 1,
					PilotType = PilotType.Customer
				};
				data.CompanySubSiteAccess.AddRange(SubSiteAccesses);
				data.SelfServiceEmailSuffixes.AddRange(EmailSuffixes);
				return data;
			}
		}

		/// <summary>
		/// Gets the add company detail pilot send user mailing invalid.
		/// </summary>
		/// <value>
		/// The add company detail pilot send user mailing invalid.
		/// </value>
		public static CompanyDetails AddCompanyDetailPilotSendUserMailingInvalid
		{
			get
			{
				var data = new CompanyDetails
				{
					Id = 1,
					Name = "test",
					PrimaryContact = PrimaryContactDetails,
					CompanyType = CompanyType.Regular,
					ContractStartDate = new DateTime(2016, 05, 01, 00, 00, 00, DateTimeKind.Unspecified),
					ContractEndDate = new DateTime(2020, 12, 01, 00, 00, 00, DateTimeKind.Unspecified),
					ContractAgreements = "Aggreements",
					MaxUsers = 10,
					IsPublisher = true,
					PublisherId = 10,
					IsAllowAccessToPublisherSubscriptionApi = true,
					WhitelistedIpAddressForPublisherSubscriptionApi = "10.0.0.3",
					IsHelpdesk = true,
					HelpdeskEmail = "test@test.com",
					SendUserMailsAfterDays = 0,
					FeedbackText = "test feedback",
					CompanyOptions = CompanyOption,
					LoggedInUserId = 1,
					PilotType = PilotType.Customer
				};
				data.CompanySubSiteAccess.AddRange(SubSiteAccesses);
				data.SelfServiceEmailSuffixes.AddRange(EmailSuffixes);
				return data;
			}
		}

		/// <summary>
		/// Gets the add company detail helpdesk email required.
		/// </summary>
		/// <value>
		/// The add company detail helpdesk email required.
		/// </value>
		public static CompanyDetails AddCompanyDetailHelpdeskEmailRequired
		{
			get
			{
				var data = new CompanyDetails
				{
					Id = 1,
					Name = "test",
					PrimaryContact = PrimaryContactDetails,
					CompanyType = CompanyType.Regular,
					ContractStartDate = new DateTime(2016, 05, 01, 00, 00, 00, DateTimeKind.Unspecified),
					ContractEndDate = new DateTime(2020, 12, 01, 00, 00, 00, DateTimeKind.Unspecified),
					ContractAgreements = "Aggreements",
					MaxUsers = 10,
					IsPublisher = true,
					PublisherId = 10,
					IsAllowAccessToPublisherSubscriptionApi = true,
					WhitelistedIpAddressForPublisherSubscriptionApi = "10.0.0.3",
					IsHelpdesk = true,
					HelpdeskEmail = null,
					FeedbackText = "test feedback",
					SendUserMailsAfterDays = 10,
					CompanyOptions = CompanyOption,
					LoggedInUserId = 1
				};
				data.CompanySubSiteAccess.AddRange(SubSiteAccesses);
				data.SelfServiceEmailSuffixes.AddRange(EmailSuffixes);
				return data;
			}
		}

		/// <summary>
		/// Gets the add company detail helpdesk feedback required.
		/// </summary>
		/// <value>
		/// The add company detail helpdesk feedback required.
		/// </value>
		public static CompanyDetails AddCompanyDetailHelpdeskFeedbackRequired
		{
			get
			{
				var data = new CompanyDetails
				{
					Id = 1,
					Name = "test",
					PrimaryContact = PrimaryContactDetails,
					CompanyType = CompanyType.Regular,
					ContractStartDate = new DateTime(2016, 05, 01, 00, 00, 00, DateTimeKind.Unspecified),
					ContractEndDate = new DateTime(2020, 12, 01, 00, 00, 00, DateTimeKind.Unspecified),
					ContractAgreements = "Aggreements",
					MaxUsers = 10,
					IsPublisher = true,
					PublisherId = 10,
					IsAllowAccessToPublisherSubscriptionApi = true,
					WhitelistedIpAddressForPublisherSubscriptionApi = "10.0.0.3",
					IsHelpdesk = true,
					HelpdeskEmail = "test@test.com",
					FeedbackText = null,
					SendUserMailsAfterDays = 10,
					CompanyOptions = CompanyOption,
					LoggedInUserId = 1
				};
				data.CompanySubSiteAccess.AddRange(SubSiteAccesses);
				data.SelfServiceEmailSuffixes.AddRange(EmailSuffixes);
				return data;
			}
		}

		/// <summary>
		/// Gets the add company detail invalid contract date.
		/// </summary>
		/// <value>
		/// The add company detail invalid contract date.
		/// </value>
		public static CompanyDetails AddCompanyDetailInvalidContractDate
		{
			get
			{
				var data = new CompanyDetails
				{
					Id = 1,
					Name = "test",
					PrimaryContact = PrimaryContactDetails,
					CompanyType = CompanyType.Regular,
					ContractStartDate = new DateTime(2016, 05, 01, 00, 00, 00, DateTimeKind.Unspecified),
					ContractEndDate = new DateTime(2016, 01, 01, 00, 00, 00, DateTimeKind.Unspecified),
					ContractAgreements = "Aggreements",
					MaxUsers = 10,
					IsPublisher = true,
					PublisherId = 10,
					IsAllowAccessToPublisherSubscriptionApi = true,
					WhitelistedIpAddressForPublisherSubscriptionApi = "10.0.0.3",
					IsHelpdesk = true,
					HelpdeskEmail = "test@test.com",
					FeedbackText = "test feedback",
					SendUserMailsAfterDays = 10,
					CompanyOptions = CompanyOption,
					LoggedInUserId = 1
				};
				data.CompanySubSiteAccess.AddRange(SubSiteAccesses);
				data.SelfServiceEmailSuffixes.AddRange(EmailSuffixes);
				return data;
			}
		}

		/// <summary>
		/// Gets the add company company sub site selection.
		/// </summary>
		/// <value>
		/// The add company company sub site selection.
		/// </value>
		public static CompanyDetails AddCompanyCompanySubSiteSelection
		{
			get
			{
				var data = new CompanyDetails
				{
					Id = 1,
					Name = "test",
					PrimaryContact = PrimaryContactDetails,
					CompanyType = CompanyType.Regular,
					ContractStartDate = new DateTime(2016, 05, 01, 00, 00, 00, DateTimeKind.Unspecified),
					ContractEndDate = new DateTime(2020, 12, 01, 00, 00, 00, DateTimeKind.Unspecified),
					ContractAgreements = "Aggreements",
					MaxUsers = 10,
					IsPublisher = true,
					PublisherId = 10,
					IsAllowAccessToPublisherSubscriptionApi = true,
					WhitelistedIpAddressForPublisherSubscriptionApi = "10.0.0.3",
					IsHelpdesk = true,
					HelpdeskEmail = "test@test.com",
					FeedbackText = "test feedback",
					SendUserMailsAfterDays = 10,
					CompanyOptions = CompanyOption,
					LoggedInUserId = 1
				};
				data.CompanySubSiteAccess.AddRange(NullSubSiteAccesses);
				data.SelfServiceEmailSuffixes.AddRange(EmailSuffixes);
				return data;
			}
		}

		/// <summary>
		/// Gets the null sub site accesses.
		/// </summary>
		/// <value>
		/// The null sub site accesses.
		/// </value>
		private static List<CompanySubSiteAccess> NullSubSiteAccesses => null;

		/// <summary>
		/// Gets the add company publisher required.
		/// </summary>
		/// <value>
		/// The add company publisher required.
		/// </value>
		public static CompanyDetails AddCompanyPublisherRequired
		{
			get
			{
				var data = new CompanyDetails
				{
					Id = 1,
					Name = "test",
					PrimaryContact = PrimaryContactDetails,
					CompanyType = CompanyType.Regular,
					ContractStartDate = new DateTime(2016, 05, 01, 00, 00, 00, DateTimeKind.Unspecified),
					ContractEndDate = new DateTime(2020, 12, 01, 00, 00, 00, DateTimeKind.Unspecified),
					ContractAgreements = "Aggreements",
					MaxUsers = 10,
					IsPublisher = true,
					PublisherId = 0,
					IsAllowAccessToPublisherSubscriptionApi = true,
					WhitelistedIpAddressForPublisherSubscriptionApi = "10.0.0.3",
					IsHelpdesk = true,
					HelpdeskEmail = "test@test.com",
					FeedbackText = "test feedback",
					SendUserMailsAfterDays = 10,
					CompanyOptions = CompanyOption,
					LoggedInUserId = 1
				};
				data.CompanySubSiteAccess.AddRange(SubSiteAccesses);
				data.SelfServiceEmailSuffixes.AddRange(EmailSuffixes);
				return data;
			}
		}

		/// <summary>
		/// Gets the add company invalid maximum users count.
		/// </summary>
		/// <value>
		/// The add company invalid maximum users count.
		/// </value>
		public static CompanyDetails AddCompanyInvalidMaxUsersCount
		{
			get
			{
				var data = new CompanyDetails
				{
					Id = 1,
					Name = "test",
					PrimaryContact = PrimaryContactDetails,
					CompanyType = CompanyType.Regular,
					ContractStartDate = new DateTime(2016, 05, 01, 00, 00, 00, DateTimeKind.Unspecified),
					ContractEndDate = new DateTime(2020, 12, 01, 00, 00, 00, DateTimeKind.Unspecified),
					ContractAgreements = "Aggreements",
					MaxUsers = 0,
					IsPublisher = true,
					PublisherId = 10,
					IsAllowAccessToPublisherSubscriptionApi = true,
					WhitelistedIpAddressForPublisherSubscriptionApi = "10.0.0.3",
					IsHelpdesk = true,
					HelpdeskEmail = "test@test.com",
					FeedbackText = "test feedback",
					SendUserMailsAfterDays = 10,
					CompanyOptions = CompanyOption,
					LoggedInUserId = 1
				};
				data.CompanySubSiteAccess.AddRange(SubSiteAccesses);
				data.SelfServiceEmailSuffixes.AddRange(EmailSuffixes);
				return data;
			}
		}

		/// <summary>
		/// Gets the add company detail invalid ip address.
		/// </summary>
		/// <value>
		/// The add company detail invalid ip address.
		/// </value>
		public static CompanyDetails AddCompanyDetailInvalidIpAddress
		{
			get
			{
				var data = new CompanyDetails
				{
					Id = 1,
					Name = "test",
					PrimaryContact = PrimaryContactDetails,
					CompanyType = CompanyType.Regular,
					ContractStartDate = new DateTime(2016, 05, 01, 00, 00, 00, DateTimeKind.Unspecified),
					ContractEndDate = new DateTime(2020, 12, 01, 00, 00, 00, DateTimeKind.Unspecified),
					ContractAgreements = "Aggreements",
					MaxUsers = 10,
					IsPublisher = true,
					PublisherId = 10,
					IsAllowAccessToPublisherSubscriptionApi = true,
					WhitelistedIpAddressForPublisherSubscriptionApi = "test",
					IsHelpdesk = true,
					HelpdeskEmail = "test@test.com",
					FeedbackText = "test feedback",
					SendUserMailsAfterDays = 10,
					CompanyOptions = CompanyOption,
					LoggedInUserId = 1
				};
				data.CompanySubSiteAccess.AddRange(SubSiteAccesses);
				data.SelfServiceEmailSuffixes.AddRange(EmailSuffixes);
				return data;
			}
		}

		/// <summary>
		/// Gets the university company.
		/// </summary>
		/// <value>
		/// The university company.
		/// </value>
		public static Data.Entity.Company UniversityCompany => new Data.Entity.Company
		{
			CompID = 1,
			Name = "test",
			ConPerName = "harshad",
			PriContPerFunction = "Test",
			PhoneNo = "111",
			PriContPerEmailAdd = "harshad@test.com",
			Postcode = "380025",
			City = "Ahmedabad",
			Contract_Start = new DateTime(2016, 05, 01, 00, 00, 00, DateTimeKind.Unspecified),
			Contract_End = new DateTime(2020, 12, 01, 00, 00, 00, DateTimeKind.Unspecified),
			MaxUsers = 10,
			ContractAgreements = "Aggreements",
			IsPublisher = true,
			PublisherID = 10,
			WhitelistedIpAddressForPublisherSubscriptionApi = "10.0.0.3",
			IsHelpdesk = true,
			HelpdeskEmail = "test@test.com",
			FeedbackText = "test feedback",
			SendBlockNotification = true,
			EnableEnhancedInternalKnowHowAccess = true,
			IsDisplayKnowhowOnPhp = true,
			IsSendUserMailsForPilot = true,
			SendUserMailsAfterDays = 10,
			IsExcludeKluwerAccessRightsCheck = true,
			IsAllowAccessToPublisherSubscriptionApi = true,
			IsAllowInternalContent = true,
			AllowSelfService = true,
			EnableHelpDeskChat = true,
			IsReportingtoPublisher = true,
			IsNoAutocorrectKluwerAccessRights = true,
			NotifyInternalNews = true,
			IsUseKluwerEIP = true,
			IsMailtoAdmins = true,
			IsAllowAccountDeactivation = true,
			AllowToLoginViaAutoLoginToken = true,
			AllowInterCompanyDossierSharing = true,
			CompanyType = CompanyType.University
		};

		/// <summary>
		/// Gets the user sso details.
		/// </summary>
		/// <value>
		/// The user sso details.
		/// </value>
		public static CustomerSSODetailDTO UserSsoDetails => new CustomerSSODetailDTO
		{
			CompID = 303,
			SSOID = 43,
			SubscriptionType = "S",
			SSOStatus = true,
			AllowAutoAccCreation = true,
			CheckUserLimit = false,
			PartnerIdPID = "nintec-pf",
			FullSSOURL = null,
			ServerDetailType = "STANDARD",
			Code = "SSO",
			UseAlternativeUserIdentification = true,
			AllowSelfService = false
		};

		/// <summary>
		/// Gets the user basic information email verified false.
		/// </summary>
		/// <value>
		/// The user basic information email verified false.
		/// </value>
		public static AppUserDTO UserBasicInformationEmailVerifiedFalse => new AppUserDTO { UserID = 1, FullName = "Harshad Rathod", Email = "harshad.rathod@gatewaytechnolabs.co.in", CompanyName = "test", CompID = 526, IsEmailVerified = false };

		/// <summary>
		/// Gets the null user sso details.
		/// </summary>
		/// <value>
		/// The null user sso details.
		/// </value>
		public static CustomerSSODetailDTO NullUserSsoDetails => null;

		/// <summary>
		/// Gets the recently viewed companies.
		/// </summary>
		/// <value>
		/// The recently viewed companies.
		/// </value>
		public static ICollection<RecentlyViewedCompany> RecentlyViewedCompanies => new Collection<RecentlyViewedCompany>
		{
			new RecentlyViewedCompany
			{
				UserID = 1,
				CompID = 1
			}
		};

		/// <summary>
		/// Gets the recently viewed companies.
		/// </summary>
		/// <value>
		/// The recently viewed companies.
		/// </value>
		public static ICollection<RecentlyViewedCompany> RecentlyViewedCompaniesMaximum
		{
			get
			{
				var recentlyViewedcompanies = new Collection<RecentlyViewedCompany>();
				var recentlyViewedCompany = new RecentlyViewedCompany { UserID = 1, CompID = 1 };
				recentlyViewedcompanies.Add(recentlyViewedCompany);
				var recentlyViewedCompany1 = new RecentlyViewedCompany { UserID = 1, CompID = 23 };
				recentlyViewedcompanies.Add(recentlyViewedCompany1);
				var recentlyViewedCompany2 = new RecentlyViewedCompany { UserID = 1, CompID = 551 };
				recentlyViewedcompanies.Add(recentlyViewedCompany2);
				var recentlyViewedCompany3 = new RecentlyViewedCompany { UserID = 1, CompID = 83 };
				recentlyViewedcompanies.Add(recentlyViewedCompany3);
				var recentlyViewedCompany4 = new RecentlyViewedCompany { UserID = 1, CompID = 75 };
				recentlyViewedcompanies.Add(recentlyViewedCompany4);
				return recentlyViewedcompanies;
			}
		}

		/// <summary>
		/// Gets the null recently viewed companies.
		/// </summary>
		/// <value>
		/// The null recently viewed companies.
		/// </value>
		public static ICollection<RecentlyViewedCompany> NullRecentlyViewedCompanies
		{
			get { return null; }
		}

		/// <summary>
		/// Gets the recently viewed company.
		/// </summary>
		/// <value>
		/// The recently viewed company.
		/// </value>
		public static RecentlyViewedCompany RecentlyViewedCompany => new RecentlyViewedCompany
		{
			UserID = 1,
			CompID = 1
		};

		/// <summary>
		/// Gets the null recently viewed company.
		/// </summary>
		/// <value>
		/// The null recently viewed company.
		/// </value>
		public static RecentlyViewedCompany NullRecentlyViewedCompany => null;

		/// <summary>
		/// Gets the update company detail for enable Nps feedback campaign.
		/// </summary>
		/// <value>
		/// The update company detail for enable Nps feedback campaign.
		/// </value>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
		public static CompanyDetails UpdateCompanyDetailForEnableNpsFeedbackCampaign
		{
			get
			{
				var data = new CompanyDetails
				{
					Id = 1,
					Name = "test",
					PrimaryContact = PrimaryContactDetails,
					CompanyType = CompanyType.Regular,
					ContractStartDate = new DateTime(2016, 05, 01, 00, 00, 00, DateTimeKind.Unspecified),
					ContractEndDate = new DateTime(2020, 12, 01, 00, 00, 00, DateTimeKind.Unspecified),
					ContractAgreements = "Aggreements",
					MaxUsers = 10,
					IsPublisher = true,
					PublisherId = 10,
					IsAllowAccessToPublisherSubscriptionApi = true,
					WhitelistedIpAddressForPublisherSubscriptionApi = "10.0.0.3",
					IsHelpdesk = true,
					HelpdeskEmail = "test@test.com",
					FeedbackText = "test feedback",
					SendUserMailsAfterDays = 10,
					CompanyOptions = CompanyOptionEnableNpsFeedbackCampaign,
					LoggedInUserId = 1
				};
				data.CompanySubSiteAccess.AddRange(SubSiteAccesses);
				data.SelfServiceEmailSuffixes.AddRange(EmailSuffixes);
				data.CompanyLanguageAccesses.AddRange(CompanyLanguageAccessList);
				return data;
			}
		}

		/// <summary>
		/// Gets the add company detail enable Nps feedback campaign.
		/// </summary>
		/// <value>
		/// The add company detail enable Nps feedback campaign.
		/// </value>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
		public static CompanyDetails AddCompanyDetailEnableNpsFeedbackCampaign
		{
			get
			{
				var data = new CompanyDetails
				{
					Id = 1,
					Name = "test",
					PrimaryContact = PrimaryContactDetails,
					CompanyType = CompanyType.Regular,
					ContractStartDate = new DateTime(2016, 05, 01, 00, 00, 00, DateTimeKind.Unspecified),
					ContractEndDate = new DateTime(2020, 12, 01, 00, 00, 00, DateTimeKind.Unspecified),
					ContractAgreements = "Aggreements",
					MaxUsers = 10,
					IsPublisher = true,
					PublisherId = 10,
					IsAllowAccessToPublisherSubscriptionApi = true,
					WhitelistedIpAddressForPublisherSubscriptionApi = "10.0.0.3",
					IsHelpdesk = true,
					HelpdeskEmail = "test@test.com",
					FeedbackText = "test feedback",
					SendUserMailsAfterDays = 10,
					CompanyOptions = CompanyOptionEnableNpsFeedbackCampaign,
					LoggedInUserId = 1
				};
				data.CompanySubSiteAccess.AddRange(SubSiteAccesses);
				data.SelfServiceEmailSuffixes.AddRange(EmailSuffixes);
				data.CompanyLanguageAccesses.AddRange(CompanyLanguageAccessList);
				return data;
			}
		}

		/// <summary>
		/// Gets the company option enable nps feedback campaign.
		/// </summary>
		/// <value>
		/// The company option enable nps feedback campaign.
		/// </value>
		private static CompanyOption CompanyOptionEnableNpsFeedbackCampaign => new CompanyOption
		{
			SendBlockNotification = true,
			EnableEnhancedInternalKnowhowAccess = true,
			IsDisplayKnowhowOnPhp = true,
			IsSendUserMailsForPilot = true,
			IsExcludeKluwerAccessRightsCheck = true,
			IsAllowInternalContent = false,
			IsAllowSelfService = true,
			EnableHelpdeskChat = true,
			IsAllowReportingToPublisher = true,
			IsNoAutocorrectKluwerAccessRights = true,
			NotifyInternalNews = true,
			IsUseKluwerEip = true,
			IsMailtoAdmins = true,
			IsAllowAccountDeactivation = false,
			AllowToLoginViaAutoLoginToken = false,
			AllowInterCompanyDossierSharing = true,
			EnableNpsFeedbackCampaign = true
		};

		/// <summary>
		/// Gets the get customer segments.
		/// </summary>
		/// <value>
		/// The get customer segments.
		/// </value>
		public static ICollection<CustomerSegmentDTO> GetCustomerSegments
		{
			get
			{
				var customerSegment = new List<CustomerSegmentDTO>
				{
					new CustomerSegmentDTO
					{
						Id = 10,
						CustomerSegmentUnitName = "Public",
						Name = "Central"
					},
					 new CustomerSegmentDTO
					{
						Id = 10,
						CustomerSegmentUnitName = "Tax",
						Name = "Companies"
					}
				};
				return customerSegment.ToList();
			}
		}

		/// <summary>
		/// Gets the update company detail for allow access false.
		/// </summary>
		/// <value>
		/// The update company detail for allow access false.
		/// </value>
		public static CompanyDetails UpdateCompanyDetailForAllowAccessFalse
		{
			get
			{
				var cmpDetails = new CompanyDetails
				{
					Id = 1,
					Name = "test",
					PrimaryContact = PrimaryContactDetails,
					CompanyType = CompanyType.Regular,
					ContractStartDate = new DateTime(2016, 05, 01, 00, 00, 00, DateTimeKind.Unspecified),
					ContractEndDate = new DateTime(2020, 12, 01, 00, 00, 00, DateTimeKind.Unspecified),
					ContractAgreements = "Agreements",
					MaxUsers = 10,
					IsPublisher = true,
					PublisherId = 10,
					IsAllowAccessToPublisherSubscriptionApi = true,
					WhitelistedIpAddressForPublisherSubscriptionApi = "10.0.0.3",
					IsHelpdesk = true,
					HelpdeskEmail = "test@test.com",
					FeedbackText = "test feedback",
					SendUserMailsAfterDays = 10,
					CompanyOptions = CompanyOptionForAllowAccess,
				};
				cmpDetails.CompanySubSiteAccess.AddRange(SubSiteAccesses);
				cmpDetails.SelfServiceEmailSuffixes.AddRange(EmailSuffixes);
				return cmpDetails;
			}

		}

		/// <summary>
		/// Gets the company option for allow access.
		/// </summary>
		/// <value>
		/// The company option for allow access.
		/// </value>
		private static CompanyOption CompanyOptionForAllowAccess => new CompanyOption
		{
			IsAllowInternalContent = false,
			IsAllowAccessToLibraryCatalog = false,
			EnableNpsFeedbackCampaign = false
		};

		/// <summary>
		/// Gets the add company sap identifier.
		/// </summary>
		/// <value>
		/// The add company sap identifier.
		/// </value>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "SapId")]
		public static CompanyDetails CompanyDetailWithoutSapId
		{
			get
			{
				var data = new CompanyDetails
				{
					Id = 907,
					Name = "test",
					PrimaryContact = PrimaryContactDetails,
					CompanyType = CompanyType.Regular,
					ContractStartDate = new DateTime(2016, 05, 01, 00, 00, 00, DateTimeKind.Unspecified),
					ContractEndDate = new DateTime(2020, 12, 01, 00, 00, 00, DateTimeKind.Unspecified),
					ContractAgreements = "Aggreements",
					MaxUsers = 10,
					IsAllowAccessToPublisherSubscriptionApi = false,
					IsHelpdesk = true,
					HelpdeskEmail = "test@test.com",
					FeedbackText = "test feedback",
					SendUserMailsAfterDays = 10,
					CompanyOptions = CompanyOptionDetailForSapIdValidation,
					LoggedInUserId = 1,
					PilotType = null,
					SapId = null
				};
				data.CompanySubSiteAccess.AddRange(SubSiteAccesses);
				return data;
			}
		}


		/// <summary>
		/// Gets the company option.
		/// </summary>
		/// <value>
		/// The company option.
		/// </value>
		private static CompanyOption CompanyOptionDetailForSapIdValidation => new CompanyOption
		{
			SendBlockNotification = true,
			EnableEnhancedInternalKnowhowAccess = true,
			IsDisplayKnowhowOnPhp = true,
			IsSendUserMailsForPilot = false,
			IsExcludeKluwerAccessRightsCheck = true,
			IsAllowInternalContent = false,
			IsAllowSelfService = false,
			EnableHelpdeskChat = true,
			IsAllowReportingToPublisher = true,
			IsNoAutocorrectKluwerAccessRights = true,
			NotifyInternalNews = true,
			IsUseKluwerEip = true,
			IsMailtoAdmins = true,
			IsAllowAccountDeactivation = false,
			AllowToLoginViaAutoLoginToken = false,
			AllowInterCompanyDossierSharing = true,
			IsInternalCompany = false
		};

		/// <summary>
		/// Gets the company details.
		/// </summary>
		/// <value>
		/// The company details.
		/// </value>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "SapId")]
		public static CompanyDetails CompanyDetailWithoutSapIdForUniversityCompany
		{
			get
			{
				var data = new CompanyDetails
				{
					Id = 907,
					Name = "test",
					PrimaryContact = PrimaryContactDetails,
					CompanyType = CompanyType.University,
					ContractStartDate = new DateTime(2016, 05, 01, 00, 00, 00, DateTimeKind.Unspecified),
					ContractEndDate = new DateTime(2020, 12, 01, 00, 00, 00, DateTimeKind.Unspecified),
					ContractAgreements = "Aggreements",
					MaxUsers = 10,
					IsAllowAccessToPublisherSubscriptionApi = false,
					IsHelpdesk = true,
					HelpdeskEmail = "test@test.com",
					FeedbackText = "test feedback",
					SendUserMailsAfterDays = 10,
					CompanyOptions = CompanyOptionDetailForSapIdValidation,
					LoggedInUserId = 1,
					PilotType = null,
					SapId = null
				};
				data.CompanySubSiteAccess.AddRange(SubSiteAccesses);
				return data;
			}
		}

		/// <summary>
		/// Gets the company language accesses.
		/// </summary>
		/// <value>
		/// The company language accesses.
		/// </value>
		public static ICollection<CompanyLanguageAccessDTO> CompanyLanguageAccesses => new List<CompanyLanguageAccessDTO>
		{
			new CompanyLanguageAccessDTO { IsDefault = true, LanguageId = 1, Name = "Dutch (Netherlands)", CultureCode = CultureCode.DutchNetherlands},
			new CompanyLanguageAccessDTO { IsDefault = false, LanguageId = 2, Name = "English (United States)", CultureCode = CultureCode.EnglishUnitedStates}
		};

		/// <summary>
		/// Gets the company language access list.
		/// </summary>
		/// <value>
		/// The company language access list.
		/// </value>
		private static ICollection<Model.BusinessModel.Company.CompanyLanguageAccess> CompanyLanguageAccessList => new List<Model.BusinessModel.Company.CompanyLanguageAccess>
		{
			new Model.BusinessModel.Company.CompanyLanguageAccess { IsDefault = true, LanguageId = 1, Name = "Dutch (Netherlands)", CultureCode = CultureCode.DutchNetherlands},
			new Model.BusinessModel.Company.CompanyLanguageAccess { IsDefault = false, LanguageId = 2, Name = "English (United States)", CultureCode = CultureCode.EnglishUnitedStates}
		};

		#endregion
	}
}
