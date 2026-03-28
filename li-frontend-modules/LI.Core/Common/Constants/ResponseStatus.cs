namespace LI.Core.Common.Constants
{
	/// <summary>
	/// Response status class
	/// </summary>
	public static class ResponseStatus
	{
		#region Constants

		/// <summary>
		/// The success
		/// </summary>
		public const string Success = "SUCCESS";

		/// <summary>
		/// The invalid
		/// </summary>
		public const string Invalid = "INVALID";

		/// <summary>
		/// The user not found
		/// </summary>
		public const string UserNotFound = "USER_NOT_FOUND";

		/// <summary>
		/// The email already exist
		/// </summary>
		public const string EmailAlreadyExist = "EMAIL_ALREADY_EXIST";

		/// <summary>
		/// The invalid email
		/// </summary>
		public const string InvalidEmail = "INVALID_EMAIL";

		/// <summary>
		/// The user exist
		/// </summary>
		public const string EmailExist = "EMAIL_EXIST";

		/// <summary>
		/// The invalid contract date
		/// </summary>
		public const string InvalidContractDate = "INVALID_CONTRACT_DATE";

		/// <summary>
		/// The sso unknown company
		/// </summary>
		public const string SsoUnknownCompany = "SSO_UNKNOWN_COMPANY";

		/// <summary>
		/// The already registered
		/// </summary>
		public const string AlreadyRegistered = "ALREADY_REGISTERED";

		/// <summary>
		/// The reactivate
		/// </summary>
		public const string Reactivate = "REACTIVATE";

		/// <summary>
		/// The already activated
		/// </summary>
		public const string AlreadyActivated = "ALREADY_ACTIVATED";

		/// <summary>
		/// The confirm
		/// </summary>
		public const string Confirm = "CONFIRM";

		/// <summary>
		/// The logged on status on another pc the sso mandatory fields missing
		/// </summary>
		public const string SsoMandatoryFieldsMissing = "SSO_MANDATORY_FIELD_MISSING";

		/// <summary>
		/// The sso email invalid
		/// </summary>
		public const string SsoEmailInvalid = "SSO_EMAIL_INVALID";

		/// <summary>
		/// The sso maximum user exceeded
		/// </summary>
		public const string SsoMaxUserExceeded = "SSO_MAX_USER_EXCEEDED";

		/// <summary>
		/// The sso automatic account creation not allowed
		/// </summary>
		public const string SsoAutoAccountCreationNotAllowed = "SSO_AUTO_ACCOUNT_CREATION_NOT_ALLOWED";

		/// <summary>
		/// The sso automatic account creation not allowed to user
		/// </summary>
		public const string SsoAutoAccountCreationNotAllowedToUser = "SSO_AUTO_ACCOUNT_CREATION_NOT_ALLOWED_TO_USER";

		/// <summary>
		/// The sso contract date check fail
		/// </summary>
		public const string SsoContractDateCheckFail = "SSO_CONTRACT_DATE_CHECK_FAIL";

		/// <summary>
		/// The sso user exists
		/// </summary>
		public const string SsoUserExists = "SSO_USER_EXISTS";

		/// <summary>
		/// The sso user new account failure
		/// </summary>
		public const string SsoUserNewAccountFailure = "SSO_USER_NEW_ACCOUNT_FAILURE";

		/// <summary>
		/// The redirect
		/// </summary>
		public const string Redirect = "REDIRECT";

		/// <summary>
		/// The invalid username password
		/// </summary>
		public const string InvalidUserNamePassword = "INVALID_USER_NAME_PASSWORD";

		/// <summary>
		/// The account blocked
		/// </summary>
		public const string AccountBlocked = "ACCOUNT_BLOCKED";

		/// <summary>
		/// The user not confirm
		/// </summary>
		public const string UserNotConfirm = "USER_NOT_CONFIRM";

		/// <summary>
		/// The password expired
		/// </summary>
		public const string SsoAccountValidationRequired = "SSO_ACCOUNT_VALIDATION_REQUIRED";

		/// <summary>
		/// The log on before contract
		/// </summary>
		public const string LogOnBeforeContract = "LOGON_BEFORE_CONTRACT";

		/// <summary>
		/// The log on after contract
		/// </summary>
		public const string LogOnAfterContract = "LOGON_AFTER_CONTRACT";

		/// <summary>
		/// The log on before user contract
		/// </summary>
		public const string LogOnBeforeUserContract = "LOGON_BEFORE_USER_CONTRACT";

		/// <summary>
		/// The log on after user contract
		/// </summary>
		public const string LogOnAfterUserContract = "LOGON_AFTER_USER_CONTRACT";

		/// <summary>
		/// The reactivation mail sent
		/// </summary>
		public const string ReactivationMailSent = "REACTIVATION_MAIL_SENT";

		/// <summary>
		/// The account deactivated
		/// </summary>
		public const string AccountDeactivated = "ACCOUNT_DEACTIVATED";

		/// <summary>
		/// The new password sent
		/// </summary>
		public const string NewPasswordSent = "NEW_PASSWORD_SENT";

		/// <summary>
		/// The unblocked
		/// </summary>
		public const string Unblocked = "UNBLOCKED";

		/// <summary>
		/// The valid
		/// </summary>
		public const string Valid = "VALID";

		/// <summary>
		/// The failure
		/// </summary>
		public const string Failure = "FAILURE";

		/// <summary>
		/// The change
		/// </summary>
		public const string Change = "CHANGE";

		/// <summary>
		/// The old password not match
		/// </summary>
		public const string OldPasswordNotMatch = "OLD_PASSWORD_NOT_MATCH";

		/// <summary>
		/// The duplicate document allowed
		/// </summary>
		public const string DuplicateDocumentAllowed = "DUPLICATE_DOCUMENT_ALLOWED";

		/// <summary>
		/// The duplicate dossier name
		/// </summary>
		public const string DuplicateDossierName = "DUPLICATE_DOSSIER_NAME";

		/// <summary>
		/// The duplicate document not allowed
		/// </summary>
		public const string DuplicateDocumentNotAllowed = "DUPLICATE_DOCUMENT_NOT_ALLOWED";

		/// <summary>
		/// The maximum documents reached
		/// </summary>
		public const string MaxDocumentsReached = "MAX_DOCUMENTS_REACHED";

		/// <summary>
		/// The maximum dossiers reached
		/// </summary>
		public const string MaxDossiersReached = "MAX_DOSSIERS_REACHED";

		/// <summary>
		/// The dossier header alert mapping already exist
		/// </summary>
		public const string DossierHeaderAlertMappingAlreadyExist = "DOSSIER_HEADER_ALERT_MAPPING_ALREADY_EXIST";

		/// <summary>
		/// The alert not found
		/// </summary>
		public const string AlertNotFound = "ALERT_NOT_FOUND";

		/// <summary>
		/// The confirm subscribe
		/// </summary>
		public const string ConfirmSubscription = "CONFIRM_SUBSCRIPTION";

		/// <summary>
		/// The confirm unsubscribe
		/// </summary>
		public const string ConfirmUnsubscribe = "CONFIRM_UNSUBSCRIBE";

		/// <summary>
		/// The already un subscribe
		/// </summary>
		public const string AlreadyUnsubscribed = "ALREADY_UNSUBSCRIBED";

		/// <summary>
		/// The RSS maximum limit reached
		/// </summary>
		public const string RssMaximumLimitReached = "RSS_MAXIMUM_LIMIT_REACHED";

		/// <summary>
		/// The RSS feed URL already exist
		/// </summary>
		public const string RssFeedUrlAlreadyExist = "RSS_FEED_URL_ALREADY_EXIST";

		/// <summary>
		/// The RSS feed unavailable
		/// </summary>
		public const string RssFeedUnavailable = "RSS_FEED_UNAVAILABLE";

		/// <summary>
		/// The source already exist
		/// </summary>
		public const string SourceAlreadyExist = "SOURCE_ALREADY_EXIST";

		/// <summary>
		/// The maximum awareness for homepage limit reached
		/// </summary>
		public const string MaxAwarenessForHomepageLimitReached = "MAX_AWARENESS_FOR_HOMEPAGE_LIMIT_REACHED";

		/// <summary>
		/// The document not found
		/// </summary>
		public const string DocumentNotFound = "DOCUMENT_NOT_FOUND";

		/// <summary>
		/// The not found
		/// </summary>
		public const string NotFound = "NOT_FOUND";

		/// <summary>
		/// The maximum limit reached
		/// </summary>
		public const string MaxLimitReached = "MAX_LIMIT_REACHED";

		/// <summary>
		/// The no access
		/// </summary>
		public const string NoAccess = "NO_ACCESS";

		/// <summary>
		/// The in error
		/// </summary>
		public const string InError = "IN_ERROR";

		/// <summary>
		/// The multiple selected items already on personal homepage
		/// </summary>
		public const string MultipleSelectedItemsAlreadyOnPersonalHomepage = "MULTIPLE_SELECTED_ITEMS_ALREADY_ADDED";

		/// <summary>
		/// The multiple add items on home page confirmation
		/// </summary>
		public const string MultipleAddItemsOnHomepageConfirmation = "MULTIPLE_ADD_ITEMS_ON_HOMEPAGE_CONFIRMATION";

		/// <summary>
		/// The sso company
		/// </summary>
		public const string SsoCompany = "SSO_COMPANY";

		/// <summary>
		/// The personal homepage template already exist
		/// </summary>
		public const string PersonalHomepageTemplateAlreadyExist = "PERSONAL_HOMEPAGE_TEMPLATE_ALREADY_EXIST";

		/// <summary>
		/// The already exist
		/// </summary>
		public const string AlreadyExist = "ALREADY_EXIST";

		/// <summary>
		/// The duplicate
		/// </summary>
		public const string Duplicate = "DUPLICATE";

		/// <summary>
		/// The email not exist
		/// </summary>
		public const string EmailNotExist = "EMAIL_NOT_EXIST";

		/// <summary>
		/// The emails are found invalid
		/// </summary>
		public const string NotAllowed = "NOT_ALLOWED";

		/// <summary>
		/// The invitation emails sent successfully
		/// </summary>
		public const string InvitationEmailsSentSuccessfully = "INVITATION_EMAILS_SENT_SUCCESSFULLY";

		/// <summary>
		/// The dossier sharing already confirmed
		/// </summary>
		public const string AlreadyConfirmed = "ALREADY_CONFIRMED";

		/// <summary>
		/// The unconfirmed
		/// </summary>
		public const string Unconfirmed = "UNCONFIRMED";

		/// <summary>
		/// The document exist but note attached
		/// </summary>
		public const string DocumentExistButNoteAttached = "DOCUMENT_EXIST_BUT_NOTE_ATTACHED";

		/// <summary>
		/// The sso email domain invalid
		/// </summary>
		public const string SsoEmailDomainInvalid = "SSO_EMAIL_DOMAIN_INVALID";

		/// <summary>
		/// The invalid date
		/// </summary>
		public const string InvalidDate = "INVALID_DATE";

		/// <summary>
		/// The invalid start date
		/// </summary>
		public const string InvalidStartDate = "INVALID_START_DATE";

		/// <summary>
		/// The invalid End date
		/// </summary>
		public const string InvalidEndDate = "INVALID_END_DATE";

		/// <summary>
		/// The already approved
		/// </summary>
		public const string AlreadyApproved = "ALREADY_APPROVED";

		/// <summary>
		/// The notification email sent error
		/// </summary>
		public const string NotificationEmailSentError = "NOTIFICATION_EMAIL_SENT_ERROR";

		/// <summary>
		/// The private note exist
		/// </summary>
		public const string PrivateNoteExist = "PRIVATE_NOTE_EXIST";

		/// <summary>
		/// The already rejected
		/// </summary>
		public const string AlreadyRejected = "ALREADY_REJECTED";

		/// <summary>
		/// The email suffix already exists
		/// </summary>
		public const string EmailSuffixAlreadyExists = "EMAILSUFFIX_ALREADY_EXIST";

		/// <summary>
		/// The ip already exists
		/// </summary>
		public const string IpAlreadyExists = "IP_ALREADY_EXIST";

		/// <summary>
		/// The company code already exists
		/// </summary>
		public const string CompanyCodeAlreadyExists = "COMPANY_CODE_ALREADY_EXIST";

		/// <summary>
		/// The self service email suffix required
		/// </summary>
		public const string SelfServiceEmailSuffixRequired = "SELF_SERVICE_EMAIL_SUFFIX_REQUIRED";

		/// <summary>
		/// The self service email suffix exist
		/// </summary>
		public const string SelfServiceEmailSuffixExist = "SELF_SERVICE_EMAIL_SUFFIX_EXISTS";

		/// <summary>
		/// The invalid domain address
		/// </summary>
		public const string InvalidDomainAddress = "INVALID_DOMAIN_ADDRESS";

		/// <summary>
		/// The send user mailing required
		/// </summary>
		public const string SendUserMailingRequired = "SEND_USER_MAILING_REQUIRED";

		/// <summary>
		/// The publisher required
		/// </summary>
		public const string PublisherRequired = "PUBLISHER_REQUIRED";

		/// <summary>
		/// The invalid maximum user
		/// </summary>
		public const string InvalidMaxUser = "INVALID_MAX_USER";

		/// <summary>
		/// The select atleast one sub site
		/// </summary>
		public const string SelectAtleastOneSubSite = "SELECT_ATLEAST_ONE_SUBSITE";

		/// <summary>
		/// The helpdesk email required
		/// </summary>
		public const string HelpdeskEmailRequired = "HELPDESK_EMAIL_REQUIRED";

		/// <summary>
		/// The helpdesk feedback text required
		/// </summary>
		public const string HelpdeskFeedbackTextRequired = "HELPDESK_FEEDBACKTEXT_REQUIRED";

		/// <summary>
		/// The invalid ip address
		/// </summary>
		public const string InvalidIpAddress = "INVALID_IPADDRESS";

		/// <summary>
		/// The blank name
		/// </summary>
		public const string BlankName = "BLANK_NAME";

		/// <summary>
		/// The blank email
		/// </summary>
		public const string BlankEmail = "BLANK_EMAIL";

		/// <summary>
		/// The invalid telephone
		/// </summary>
		public const string InvalidTelephone = "INVALID_TELEPHONE";

		/// <summary>
		/// The maximum length
		/// </summary>
		public const string MaxLength = "MAX_LEN";

		/// <summary>
		/// The success import future user
		/// </summary>
		public const string SuccessImportFutureUser = "OK_IMPORT_FUTURE_USER";

		/// <summary>
		/// The success import user
		/// </summary>
		public const string SuccessImportUser = "OK_IMPORT_USER";

		/// <summary>
		/// The user import no data
		/// </summary>
		public const string UserImportNoData = "USER_IMPORT_NO_DATA";

		/// <summary>
		/// The invalid user import no data
		/// </summary>
		public const string InvalidUserImportNoData = "USER_IMPORT_INVALID_DATA";

		/// <summary>
		/// The link expired
		/// </summary>
		public const string LinkExpired = "LINK_EXPIRED";

		/// <summary>
		/// The time out
		/// </summary>
		public const string Timeout = "TIMEOUT";

		/// <summary>
		/// The unauthorized ip address
		/// </summary>
		public const string UnauthorizedIpAddress = "UNAUTHORIZED_IP_ADDRESS";

		/// <summary>
		/// The no access on publication subscription information
		/// </summary>
		public const string NoAccessOnPublicationSubscriptionInformation = "NOACCESS_ON_PUBLICATION_SUBSCRIPTION_INFORMATION";

		/// <summary>
		/// The custom link maximum limit reached
		/// </summary>
		public const string CustomLinkMaximumLimitReached = "CUSTOMLINK_MAXIMUM_LIMIT_REACHED";

		/// <summary>
		/// The maximum knowhow filter reached
		/// </summary>
		public const string MaxKnowhowFilterReached = "MAX_KNOWHOW_FILTERS_REACHED";

		/// <summary>
		/// The invalid license
		/// </summary>
		public const string InvalidLicense = "INVALID_LICENSE";

		/// <summary>
		/// The publisher not found
		/// </summary>
		public const string PublisherNotFound = "PUBLISHER_NOT_FOUND";

		/// <summary>
		/// The invalid reference
		/// </summary>
		public const string InvalidReference = "INVALID_REFERENCE";

		/// <summary>
		/// The batch job not active
		/// </summary>
		public const string BatchJobNotActive = "BATCH_JOB_NOT_ACTIVE";

		/// <summary>
		/// The deactivated knowhow customer not found
		/// </summary>
		public const string DeactivatedKnowhowCustomerNotFound = "DEACTIVATED_KNOWHOW_CUSTOMER_NOT_FOUND";

		/// <summary>
		/// The publisher already exist
		/// </summary>
		public const string PublisherAlreadyExist = "PUBLISHER_ALREADY_EXISTS";

		/// <summary>
		/// The no mismatch found
		/// </summary>
		public const string NoMismatchFound = "NO_MISSMATCH_FOUND";

		/// <summary>
		/// The sap identifier required.
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "SapId")]
		public const string SapIdRequired = "SAP_ID_REQUIRED";

		/// <summary>
		/// The not allowed to login via automatic login token
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
		public const string NotAllowedToLoginViaAutoLoginToken = "NOT_ALLOWED_TO_LOGIN_VIA_AUTO_LOGIN_TOKEN";

		/// <summary>
		/// The not allowed to generate automatic login token
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
		public const string NotAllowedToGenerateAutoLoginToken = "NOT_ALLOWED_TO_GENERATE_AUTO_LOGIN_TOKEN";

		/// <summary>
		/// The not allowed to create new user for automatic login
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
		public const string NotAllowedToCreateNewUserForAutoLogin = "NOT_ALLOWED_TO_CREATE_NEW_USER_FOR_AUTO_LOGIN";

		/// <summary>
		/// The invalid mode
		/// </summary>
		public const string InvalidMode = "INVALID_MODE";

		/// <summary>
		/// The no data found
		/// </summary>
		public const string NoDataFound = "NO_DATA_FOUND";

		/// <summary>
		/// The failed to send email
		/// </summary>
		public const string FailedToSendEmail = "FAILED_TO_SEND_EMAIL";

		/// <summary>
		/// The invalid company identifier
		/// </summary>
		public const string InvalidCompanyId = "INVALID_COMPANY_IDENTIFIER";

		/// <summary>
		/// The invalid users
		/// </summary>
		public const string InvalidUsers = "INVALID_USERS";

		/// <summary>
		/// The document not found or no access
		/// </summary>
		public const string DocumentNotFoundOrNoAccess = "DOCUMENT_NOT_FOUND_OR_NO_ACCESS";

		/// <summary>
		/// The reactivation mail sent
		/// </summary>
		public const string EmailVerificationMailSent = "EMAIL_VERIFICATION_MAIL_SENT";

		/// <summary>
		/// The email not verified
		/// </summary>
		public const string EmailNotVerified = "EMAIL_NOT_VERIFIED";

		/// <summary>
		/// The no access code found in data base
		/// </summary>
		public const string NoAccessCodeFoundInDatabase = "NO_ACCESS_CODE_FOUND_DB";

		/// <summary>
		/// The invalid source identifier
		/// </summary>
		public const string InvalidSourceId = "INVALID_SOURCE_ID";

		/// <summary>
		/// The fail
		/// </summary>
		public const string Fail = "FAIL";

		/// <summary>
		/// The invalid ocr file
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Ocr")]
		public const string InvalidOcrFile = "INVALIDOCRFILE";

		/// <summary>
		/// The URL code already exists
		/// </summary>
		public const string UrlCodeAlreadyExists = "URL_CODE_ALREADY_EXIST";

		/// <summary>
		/// The alumni type already exists
		/// </summary>
		public const string AlumniTypeAlreadyExists = "ALUMNI_TYPE_ALREADY_EXIST";

		/// <summary>
		/// The failed to upload file
		/// </summary>
		public const string FailedToUploadFile = "FAILED_TO_UPLOAD_FILE";

		/// <summary>
		/// The request pending
		/// </summary>
		public const string RequestPending = "REQUEST_PENDING";

		/// <summary>
		/// The request verified
		/// </summary>
		public const string RequestVerified = "REQUEST_VERIFIED";

		/// <summary>
		/// The request verified and scheduled
		/// </summary>
		public const string RequestVerifiedAndScheduled = "REQUEST_VERIFIED_AND_SCHEDULED";

		/// <summary>
		/// The link already used
		/// </summary>
		public const string LinkAlreadyUsed = "LINK_ALREADY_USED";

		/// <summary>
		/// The sso automatic create not allowed to alumni company user
		/// </summary>
		public const string SsoAutoCreateNotAllowedToAlumniCompanyUser = "SSO_AUTO_CREATE_NOT_ALLOWED_TO_ALUMNI_COMPANY_USER";

		/// <summary>
		/// The invalid presentation type
		/// </summary>
		public const string InvalidPresentationType = "INVALID_PRESENTATION_TYPE";

		#endregion
	}
}