using LI.Core.Common.RegularExpressions;
using LI.Core.Database.Tables;
using LI.Web.Core.Annotations;
using LI.Web.Core.Resources;
using LI.Web.ViewModel;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// User detail view model class
    /// </summary>
    public class UserDetailViewModel
    {
        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the email.
        /// </summary>
        /// <value>
        /// The email.
        /// </value>
        [InputValidation]
        [MaximumLength(AppUser.Email)]
        [RegularExpression(EmailAddressRegex.Email, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.InvalidEmail))]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.EmailAddress))]
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the full name.
        /// </summary>
        /// <value>
        /// The full name.
        /// </value>
        [Mandatory]
        [InputValidation]
        [MaximumLength(AppUser.FullName)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Name))]
        public string FullName { get; set; }

        /// <summary>
        /// Gets or sets the telephone.
        /// </summary>
        /// <value>
        /// The telephone.
        /// </value>
        [MaximumLength(AppUser.Telephone)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.UserDetailPhoneNumber))]
        [RegularExpression(TelephoneRegex.Telephone, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.InvalidPhoneNo))]
        public string Telephone { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is free.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is free; otherwise, <c>false</c>.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminUserDetailIsFree))]
        public bool IsFree { get; set; }

        /// <summary>
        /// Gets or sets the department.
        /// </summary>
        /// <value>
        /// The department.
        /// </value>
        [InputValidation]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Department))]
        [MaximumLength(AppUser.Department)]
        public string Department { get; set; }

        /// <summary>
        /// Gets or sets the start date.
        /// </summary>
        /// <value>
        /// The start date.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.StartDate))]
        public string StartDate { get; set; }

        /// <summary>
        /// Gets or sets the end date.
        /// </summary>
        /// <value>
        /// The end date.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.UserDetailEndDate))]
        public string EndDate { get; set; }

        /// <summary>
        /// Gets or sets the session status.
        /// </summary>
        /// <value>
        /// The session status.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Session))]
        public string SessionStatus { get; set; }


        /// <summary>
        /// Gets or sets a value indicating whether this instance is ignore sso.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is ignore sso; otherwise, <c>false</c>.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminUserDetailIgnoreSso))]
        public bool IsIgnoreSso { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether include in mailings.
        /// </summary>
        /// <value>
        ///   <c>true</c> if include in mailings; otherwise, <c>false</c>.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminUserDetailSendEmails))]
        public bool IncludeInMailings { get; set; }

        /// <summary>
        /// Gets or sets the function area.
        /// </summary>
        /// <value>
        /// The function area.
        /// </value>
        [InputValidation]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Function))]
        [MaximumLength(AppUser.FunctionArea)]
        public string FunctionArea { get; set; }

        /// <summary>
        /// Gets or sets the admin status flag.
        /// </summary>
        /// <value>
        /// The admin status flag.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Session))]
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the display status.
        /// </summary>
        /// <value>
        /// The display status.
        /// </value>
        public string DisplayStatus { get; set; }

        /// <summary>
        /// Gets or sets the type of the company.
        /// </summary>
        /// <value>
        /// The type of the company.
        /// </value>
        public string CompanyType { get; set; }

        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public string CompanyName { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether use alternative user identification.
        /// </summary>
        /// <value>
        /// <c>true</c> if use alternative user identification; otherwise, <c>false</c>.
        /// </value>
        public bool UseAlternativeUserIdentification { get; set; }

        /// <summary>
        /// Gets or sets the alternative user identifier.
        /// </summary>
        /// <value>
        /// The alternative user identifier.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.UserDetailAlternativeUserId))]
        public string AlternativeUserId { get; set; }

        /// <summary>
        /// Gets or sets the user unique identifier.
        /// </summary>
        /// <value>
        /// The user unique identifier.
        /// </value>
        public string UserGuid { get; set; }

        /// <summary>
        /// Gets or sets the highlighted status value.
        /// </summary>
        /// <value>
        /// The highlighted status value.
        /// </value>
        public List<string> HighlightedStatusValue { get; set; }

        /// <summary>
        /// Gets or sets the subscriptiontype.
        /// </summary>
        /// <value>
        /// The subscriptiontype.
        /// </value>
        public string SubscriptionType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether sso exist.
        /// </summary>
        /// <value>
        ///   <c>true</c> if sso exist; otherwise, <c>false</c>.
        /// </value>
        public bool SsoExist { get; set; }

        /// <summary>
        /// Gets or Sets the Message of Light Box.
        /// </summary>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether allow password generation.
        /// </summary>
        /// <value>
        /// <c>true</c> if allow password generation; otherwise, <c>false</c>.
        /// </value>
        public bool AllowPasswordGeneration { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is save new.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is save new; otherwise, <c>false</c>.
        /// </value>
        public bool IsSaveNew { get; set; }

        /// <summary>
        /// Gets or sets the API secret key.
        /// </summary>
        /// <value>
        /// The API secret key.
        /// </value>
        public string ApiSecretKey { get; set; }

        /// <summary>
        /// Gets or sets the use user level password generation.
        /// </summary>
        /// <value>
        /// The use user level password generation.
        /// </value>
        public bool? UseUserLevelPasswordGeneration { get; set; }

        /// <summary>
        /// Gets or sets the is allow user level password generation.
        /// </summary>
        /// <value>
        /// The is allow user level password generation.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminUserDetailIsAllowUserLevelPasswordGeneration))]
        public bool? IsAllowUserLevelPasswordGeneration { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether this instance is enable email address.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is enable email address; otherwise, <c>false</c>.
        /// </value>
        public bool IsEnableEmailAddress { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is allow save and new.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is allow save and new; otherwise, <c>false</c>.
        /// </value>
        public bool IsAllowSaveAndNew { get; set; }

        /// <summary>
        /// Gets or sets the is from all company user list.
        /// </summary>
        /// <value>
        /// The is from all company user list.
        /// </value>
        public bool? IsFromAllCompanyUserList { get; set; }

        /// <summary>
        /// Gets or sets the name of the filter.
        /// </summary>
        /// <value>
        /// The name of the filter.
        /// </value>
        public string FilterName { get; set; }

        /// <summary>
        /// Gets or sets the sso password generation.
        /// </summary>
        /// <value>
        /// The sso password generation.
        /// </value>
        public string SsoPasswordGeneration { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show user identifier.
        /// </summary>
        /// <value>
        /// Returns true if show user identifier otherwise false.
        /// </value>
        public bool ShowUserId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is source access right change report to be send.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is source access right change report send; otherwise, <c>false</c>.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminSendSourceAccessRightsChangeReport))]
        public bool IsSourceAccessRightChangeReportSend { get; set; }

        /// <summary>
        /// Gets or sets the last activity date.
        /// </summary>
        /// <value>
        /// The last activity date.
        /// </value>
        public string LastActivityDate { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is allow API access to deactivated user.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is allow API access to deactivated user; otherwise, <c>false</c>.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminUserDetailAllowApiAccessToDeactivatedUser))]
        public bool IsAllowApiAccessToDeactivatedUser { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is allow deactivate user.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance excludes user from deactivation; otherwise <c>false</c>.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminUserDetailExcludeUserFromDeactivation))]
        public bool IsExcludeUserFromDeactivation { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether allow to login using automatic login token.
        /// </summary>
        /// <value>
        ///   true, if allow to login using automatic login token otherwise, false.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        public bool AllowToLoginViaAutoLoginToken { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether allow to generate automatic login token.
        /// </summary>
        /// <value>
        ///   true, if allow to generate automatic login token otherwise, false.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminUserDetailAllowGenerateAutoLoginTokenApi))]
        public bool AllowToGenerateAutoLoginToken { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether allow to create account via API.
        /// </summary>
        /// <value>
        ///   true, if allow to create account via API otherwise, false.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminUserDetailAllowAutoCreationAccountApi))]
        public bool AllowToCreateAccountViaApi { get; set; }

        /// <summary>
        /// Gets or sets the education affiliation.
        /// </summary>
        /// <value>
        /// The education affiliation.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.UserDetailEducationAffiliationText))]
        public string EducationAffiliation { get; set; }

    }
}