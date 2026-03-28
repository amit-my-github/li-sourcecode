using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.PersonalHomepage;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.User;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Placeholder = LI.Core.Common.Constants.Placeholder;
using Template = LI.Core.Common.Constants.Template;

namespace LI.BusinessLayer.User
{
	/// <summary>
	/// User preferences manager class
	/// </summary>
	public class UserPreferencesManager : BusinessBase, IUserPreferencesManager
	{
		#region Member variables

		/// <summary>
		/// The user preference unit of work
		/// </summary>
		private readonly IUserPreferenceUnitOfWork _userPreferenceUnitOfWork;

		/// <summary>
		/// The homepage widget position manager
		/// </summary>
		private readonly IHomepageWidgetPositionManager _homepageWidgetPositionManager;

		/// <summary>
		/// The mail manager
		/// </summary>
		private readonly IMailManager _mailManager;

		/// <summary>
		/// The valid document open preference
		/// </summary>
		private static readonly string[] ValidDocumentOpenPreference = new[] { DocumentOpenPreferenceType.LegalIntelligence, DocumentOpenPreferenceType.InView, DocumentOpenPreferenceType.Source };

		#endregion

		#region Constructors & Finalizers

		/// <summary>
		/// Initializes a new instance of the <see cref="UserPreferencesManager" /> class.
		/// </summary>
		/// <param name="subSiteCode">The sub site code.</param>
		/// <param name="userPreferenceUnitOfWork">The user preference unit of work.</param>
		/// <param name="homepageWidgetPositionManager">The homepage widget position manager.</param>
		/// <param name="mailManager">The mail manager.</param>
		public UserPreferencesManager(string subSiteCode, IUserPreferenceUnitOfWork userPreferenceUnitOfWork, IHomepageWidgetPositionManager homepageWidgetPositionManager, IMailManager mailManager)
		{
			_userPreferenceUnitOfWork = userPreferenceUnitOfWork;
			_homepageWidgetPositionManager = homepageWidgetPositionManager;
			_mailManager = mailManager;
			SubSiteCode = subSiteCode;
		}

		#endregion

		#region Methods

		/// <summary>
		/// Called when sub site code changed.
		/// </summary>
		/// <param name="subSiteCode">The sub site code.</param>
		public override void OnSubSiteCodeChange(string subSiteCode)
		{
			base.OnSubSiteCodeChange(subSiteCode);
			_homepageWidgetPositionManager.SubSiteCode = subSiteCode;
			_mailManager.SubSiteCode = subSiteCode;
		}

		/// <summary>
		/// Called when UI culture code changed.
		/// </summary>
		/// <param name="uiCultureCode">The UI culture code.</param>
		public override void OnUiCultureCodeChange(string uiCultureCode)
		{
			base.OnUiCultureCodeChange(uiCultureCode);
			_homepageWidgetPositionManager.UiCultureCode = uiCultureCode;
			_mailManager.UiCultureCode = uiCultureCode;
		}

		/// <summary>
		/// Saves the source page sorting preference.
		/// </summary>
		/// <param name="request">The request.</param>
		public void SaveSourcePageSortingPreference(UserPreferenceRequest request)
		{
			if (request != null)
			{
				_userPreferenceUnitOfWork.UserPreferencesRepository.SaveSourcePageSortingPreference(request.UserId, request.SortingBronnen);
			}
		}

		/// <summary>
		/// Saves the dossier sorting preference.
		/// </summary>
		/// <param name="request">The request.</param>
		public void SaveDossierSortingPreference(UserPreferenceRequest request)
		{
			if (request != null)
			{
				_userPreferenceUnitOfWork.UserPreferencesRepository.SaveDossierPageSortingPreference(request.UserId, request.SortingDossier);
			}
		}

		/// <summary>
		/// Saves the alert sorting preference.
		/// </summary>
		/// <param name="request">The request.</param>
		public void SaveAlertSortingPreference(UserPreferenceRequest request)
		{
			if (request != null)
			{
				_userPreferenceUnitOfWork.UserPreferencesRepository.SaveAlertPageSortingPreference(request.UserId, request.SortingAlert);
			}
		}

		/// <summary>
		/// Saves the multi view option preference.
		/// </summary>
		/// <param name="request">The request.</param>
		/// <returns>
		/// Return response status
		/// </returns>
		public string SaveMultiviewOptionPreference(UserPreferenceRequest request)
		{
			var status = ResponseStatus.Failure;
			if (request != null && !string.IsNullOrWhiteSpace(request.MultiviewOptionPreference))
			{
				_userPreferenceUnitOfWork.UserPreferencesRepository.SaveMultiviewOptionPreference(request.UserId, request.MultiviewOptionPreference);
				status = ResponseStatus.Success;
			}
			return status;
		}

		/// <summary>
		/// Saves the user preferences.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		public void SaveUserPreferences(int userId)
		{
			_userPreferenceUnitOfWork.UserPreferencesRepository.SaveUserPreferences(GetDefaultUserPreferences(userId));
		}

		/// <summary>
		/// Gets the default user preferences.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>Return default user preferences by userid.</returns>
		private UserPreference GetDefaultUserPreferences(int userId)
		{
			var userPreferencesData = _userPreferenceUnitOfWork.UserPreferencesRepository.GetDefaultUserPreferences(userId);
			return userPreferencesData;
		}

		/// <summary>
		/// Gets the widgets on PHP list.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns User preference response
		/// </returns>
		public UserPreferenceResponse GetWidgetsOnPhpList(int userId)
		{
			var userPreferenceResponse = new UserPreferenceResponse();
			var userPreferenceData = _userPreferenceUnitOfWork.UserPreferencesRepository.GetUserPreference(userId);
			if (userPreferenceData != null)
			{
				userPreferenceResponse = Mapper.Map<UserPreference, UserPreferenceResponse>(userPreferenceData);
			}
			userPreferenceResponse.IsShowAddKnowhowLinkOnPhp = userPreferenceResponse.IsShowInternalKnowhowWidgetOnPhp && _userPreferenceUnitOfWork.AppUserRepository.IsDisplayKnowhowOnPhp(userId);
			userPreferenceResponse.IsShowLibraryCatalogWidgetOnPhp = userPreferenceResponse.IsShowLibraryCatalogWidgetOnPhp && _userPreferenceUnitOfWork.AppUserRepository.IsDisplayLibraryCatalogOnPhp(userId);
			return userPreferenceResponse;
		}

		/// <summary>
		/// Gets the user profile.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns detail of user by given user identifier.
		/// </returns>
		public UserProfileResponse GetUserProfile(int userId)
		{
			if (userId > 0)
			{
				var userProfileResponse = new UserProfileResponse();
				_userPreferenceUnitOfWork.AppUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
				var userDetailData = _userPreferenceUnitOfWork.AppUserRepository.UserDetails(userId);
				if (userDetailData.HasData())
				{
					var row = userDetailData.Tables[0].Rows[0];
					userProfileResponse.FullName = row.Field<string>("FullName");
					userProfileResponse.Telephone = row.Field<string>("Telephone");
					userProfileResponse.CompanyName = row.Field<string>("CompanyName");
					userProfileResponse.CompanyType = row.Field<string>("CompanyType");
					userProfileResponse.AffiliationType = row.Field<string>("AffiliationType");
					userProfileResponse.Email = row.Field<string>("Email");
					userProfileResponse.UniversityEmployeeType = row.Field<string>("UniversityEmployeeType");
					userProfileResponse.NotifyInternalNews = row.Field<bool>("NotifyInternalNews");
					userProfileResponse.DisplayKnowhowOnPhp = row.Field<bool>("IsDisplayKnowhowOnPhp");
				}
				var userPreferences = _userPreferenceUnitOfWork.UserPreferencesRepository.GetUserPreference(userId) ?? _userPreferenceUnitOfWork.UserPreferencesRepository.GetDefaultUserPreferences(userId);
				userProfileResponse.UserPreferenceResponse = new UserPreferenceResponse
				{
					SendCombineAlertEmail = userPreferences.SendCombineAlertEmail ?? false,
					IsShowPhpSuggestion = userPreferences.IsShowPhpSuggestion ?? true,
					IsShowThreeColumnsOnPhp = userPreferences.IsShowThreeColumnsOnPhp,
					IsShowInternalKnowhowWidgetOnPhp = userPreferences.IsShowInternalKnowhowWidgetOnPhp,
					IsShowSourceWidgetOnPhp = userPreferences.IsShowSourceWidgetOnPhp,
					IsShowAlertWidgetOnPhp = userPreferences.IsShowAlertWidgetOnPhp,
					IsShowDossierWidgetOnPhp = userPreferences.IsShowDossierWidgetOnPhp,
					IsShowLastSearchWidgetOnPhp = userPreferences.IsShowLastSearchWidgetOnPhp,
					IsShowCustomFilterWidgetOnPhp = userPreferences.IsShowCustomFilterWidgetOnPhp,
					IsShowRssFeedWidgetOnPhp = userPreferences.IsShowRssFeedWidgetOnPhp,
					IsShowResultNumber = userPreferences.IsShowResultNumber,
					IsShowCustomLinkWidgetOnPhp = userPreferences.IsShowCustomLinkWidgetOnPhp,
					SendInternalNewsEmailForNewsCategory = userPreferences.SendInternalNewsEmailForNewsCategory,
					SendInternalNewsEmailForContentCategory = userPreferences.SendInternalNewsEmailForContentCategory,
					SendInternalNewsEmailForWebsiteCategory = userPreferences.SendInternalNewsEmailForWebsiteCategory,
					SendInternalNewsEmailForReleaseCategory = userPreferences.SendInternalNewsEmailForReleaseCategory,
					DefaultLanguage = userPreferences.DefaultLanguage,
					IsShowLibraryCatalogWidgetOnPhp = userPreferences.IsShowLibraryCatalogWidgetOnPhp,
					IsShowLastVisitedDocumentsOnPhp = userPreferences.IsShowLastVisitedDocumentsOnPhp,
					WettenDocumentOpenPreference = userPreferences.WettenDocumentOpenPreference,
					RechtspraakDocumentOpenPreference = userPreferences.RechtspraakDocumentOpenPreference
				};
				return userProfileResponse;
			}
			return null;
		}

		/// <summary>
		/// Updates the user preference data.
		/// </summary>
		/// <param name="request">The request.</param>
		/// <returns>Returns the status of update operation.</returns>
		public UpdateUserProfileResponse Update(UpdateUserProfileRequest request)
		{
			if (request != null)
			{
				var response = new UpdateUserProfileResponse();
				if (!string.IsNullOrWhiteSpace(request.Email) && request.IsEmailUpdated && !IsValidEmailDomain(request.UserId, request.Email))
				{
					response.Status = ResponseStatus.SsoEmailDomainInvalid;
					return response;
				}
				var status = UpdateEmail(request.Email, request.IsEmailUpdated, request.UserId);
				if (string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
				{
					if (request.IsEmailUpdated)
					{
						var globalPlaceholder = request.EmailTemplateData?.GlobalPlaceholders;
						SendMail(request.Email, request.Url, globalPlaceholder);
						response.Status = ResponseStatus.Change;
					}
					_userPreferenceUnitOfWork.AppUserRepository.UpdateNameAndTelephone(request.UserId, request.FullName, request.Telephone);
					SaveUserPreferences(request.UserPreferenceRequest);
					if (string.IsNullOrWhiteSpace(response.Status))
					{
						response.Status = ResponseStatus.Success;
					}
				}
				else
				{
					response.Status = ResponseStatus.EmailAlreadyExist;
				}
				return response;
			}
			return new UpdateUserProfileResponse { Status = ResponseStatus.Failure };
		}


		/// <summary>
		/// Updates the user email.
		/// </summary>
		/// <param name="emailVerificationData">The email verification data.</param>
		/// <returns>
		/// Return user status
		/// </returns>
		public string UpdateUserEmail(EmailVerificationRequest emailVerificationData)
		{
			if (emailVerificationData != null && emailVerificationData.UserId > 0)
			{
				if (!IsValidEmailDomain(emailVerificationData.UserId, emailVerificationData.Email))
				{
					return ResponseStatus.SsoEmailDomainInvalid;
				}
				var status = UpdateEmail(emailVerificationData.Email, true, emailVerificationData.UserId);
				if (string.Equals(status, ResponseStatus.EmailAlreadyExist, StringComparison.OrdinalIgnoreCase))
				{
					return status;
				}
				var globalPlaceholder = emailVerificationData.EmailTemplateData?.GlobalPlaceholders;
				SendMail(emailVerificationData.Email, emailVerificationData.Url, globalPlaceholder);
			}
			return ResponseStatus.Success;
		}

		/// <summary>
		/// Sets the wetten document open preference.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		public void SetWettenDocumentOpenPreference(int userId)
		{
			if (userId > 0)
			{
				_userPreferenceUnitOfWork.UserPreferencesRepository.SetWettenDocumentOpenPreference(userId);
			}
		}

		/// <summary>
		/// Updates the wetten document open preference.
		/// </summary>
		/// <param name="documentOpenPreferenceRequest">The document open preference request.</param>
		/// <returns>
		/// Returns status of update operation
		/// </returns>
		public string UpdateWettenDocumentOpenPreference(DocumentOpenPreferenceRequest documentOpenPreferenceRequest)
		{
			var status = ResponseStatus.Invalid;
			if (documentOpenPreferenceRequest != null && documentOpenPreferenceRequest.UserId > 0 && !string.IsNullOrWhiteSpace(documentOpenPreferenceRequest.Preference))
			{
				var isValidDocumentOpenPreference = IsValidDocumentOpenPreference(documentOpenPreferenceRequest.Preference);
				if (isValidDocumentOpenPreference)
				{
					_userPreferenceUnitOfWork.UserPreferencesRepository.UpdateWettenDocumentOpenPreference(documentOpenPreferenceRequest.UserId, documentOpenPreferenceRequest.Preference);
					status = ResponseStatus.Success;
				}
			}
			return status;
		}

		/// <summary>
		/// Sets the field for unsubscribing nps email.   
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns response status.
		/// </returns>
		public string SetNpsEmailUnsubscribed(int userId)
		{
			var status = ResponseStatus.Failure;
			var companyId = _userPreferenceUnitOfWork.AppUserRepository.GetCompanyIdByUserId(userId) ?? 0;
			var isValidUser = _userPreferenceUnitOfWork.AppUserRepository.IsValidUser(userId, companyId);
			if (isValidUser)
			{
				_userPreferenceUnitOfWork.UserPreferencesRepository.SetNpsEmailUnsubscribed(userId);
				status = ResponseStatus.Success;
			}
			return status;
		}

		/// <summary>
		/// Determines whether is valid email domain.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <param name="email">The email.</param>
		/// <returns>Returns the status whether email domain is valid or not.</returns>
		private bool IsValidEmailDomain(int userId, string email)
		{
			var companyId = _userPreferenceUnitOfWork.AppUserRepository.GetCompanyId(userId) ?? 0;
			var companySsoDetails = _userPreferenceUnitOfWork.CustomerSsoDetailsRepository.GetCustomerSsoDetails(companyId);
			if (companySsoDetails?.UseAlternativeUserIdentification != null && companySsoDetails.UseAlternativeUserIdentification.Value && companySsoDetails.ValidateEmailDomain.HasValue && companySsoDetails.ValidateEmailDomain.Value)
			{
				var emailDomain = new System.Net.Mail.MailAddress(email).Host.Trim();
				var companyEmailSuffixes = _userPreferenceUnitOfWork.CustomerEmailSuffixRepository.GetCustomerEmailSuffixes(companyId);
				if (companyEmailSuffixes == null || !companyEmailSuffixes.Any(x => string.Equals(x.EmailSuffix, emailDomain, StringComparison.OrdinalIgnoreCase)))
				{
					return false;
				}
			}
			return true;
		}

		/// <summary>
		/// Updates the email.
		/// </summary>
		/// <param name="email">The email.</param>
		/// <param name="isEmailUpdated">The is email updated.</param>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns the status after updating the email address.
		/// </returns>
		private string UpdateEmail(string email, bool isEmailUpdated, int userId)
		{
			if (!string.IsNullOrWhiteSpace(email) && isEmailUpdated)
			{
				if (_userPreferenceUnitOfWork.AppUserRepository.IsEmailAlreadyExist(userId, email))
				{
					return ResponseStatus.EmailAlreadyExist;
				}
				_userPreferenceUnitOfWork.AppUserRepository.UpdateEmail(userId, email);
			}
			return ResponseStatus.Success;
		}

		/// <summary>
		/// Sends the mail.
		/// </summary>
		/// <param name="userEmail">The user email.</param>
		/// <param name="emailVerificationUrl">The email verification URL.</param>
		/// <param name="globalPlaceholders">The global placeholders.</param>
		private void SendMail(string userEmail, string emailVerificationUrl, Dictionary<string, string> globalPlaceholders)
		{
			_mailManager.TemplateKey = Template.SsoEmailVerificationAlternateUserId;
			_mailManager.TemplatePlaceholders = new Dictionary<string, string> { { Placeholder.EmailVerificationLink, emailVerificationUrl } };
			_mailManager.GlobalPlaceholders = globalPlaceholders;
			_mailManager.SetTemplate();
			var mailData = new MailData
			{
				FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
				FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode),
				IsHtmlBody = true,
				ToEmail = userEmail
			};
			_mailManager.SendMail(mailData);
		}

		/// <summary>
		/// Saves the user preferences.
		/// </summary>
		/// <param name="request">The request.</param>
		private void SaveUserPreferences(UserPreferenceRequest request)
		{
			var userPreferences = _userPreferenceUnitOfWork.UserPreferencesRepository.GetUserPreference(request.UserId);
			if (userPreferences != null)
			{
				var userPreferenceRequestData = Mapper.Map<UserPreferenceRequest, UserPreference>(request);
				userPreferenceRequestData.DefaultLanguage = !string.IsNullOrWhiteSpace(request.DefaultLanguage) ? request.DefaultLanguage : userPreferences.DefaultLanguage;
				_userPreferenceUnitOfWork.UserPreferencesRepository.Update(userPreferenceRequestData);
				if (userPreferences.IsShowThreeColumnsOnPhp == request.IsShowThreeColumnsOnPhp)
				{
					_homepageWidgetPositionManager.AdjustWidgetPosition(userPreferences, request);
				}
				else
				{
					_homepageWidgetPositionManager.DeleteAllWidgetPositionByUserId(request.UserId);
				}
				if (!request.IsShowPhpSuggestion)
				{
					RemoveUnpinnedHomepageSuggestion(request.UserId);
				}
			}
		}

		/// <summary>
		/// Removes the unpinned homepage suggestion.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		private void RemoveUnpinnedHomepageSuggestion(int userId)
		{
			_userPreferenceUnitOfWork.HomepageAwarenessRepository.RemoveUnpinnedHomepageAwarenessSuggestion(userId);
			_userPreferenceUnitOfWork.HomepageDossierRepository.RemoveUnpinnedHomepageDossierSuggestion(userId);
			_userPreferenceUnitOfWork.HomepageBronnenRepository.RemoveUnpinnedHomepageBronnenSuggestion(userId);
		}

		/// <summary>
		/// Determines whether is valid document open preference the specified document open preference.
		/// </summary>
		/// <param name="documentOpenPreference">The document open preference.</param>
		/// <returns>
		///   <c>true</c> if is valid document open preference the specified document open preference; otherwise, <c>false</c>.
		/// </returns>
		private static bool IsValidDocumentOpenPreference(string documentOpenPreference)
		{
			return ValidDocumentOpenPreference.Contains(documentOpenPreference);
		}

		#endregion
	}
}