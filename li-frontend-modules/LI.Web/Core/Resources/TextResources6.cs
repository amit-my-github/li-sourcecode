using LI.Resources.Localization;
using System.Diagnostics.CodeAnalysis;

namespace LI.Web.Core.Resources
{
    public static partial class TextResources
    {
        #region Properties

        /// <summary>
        /// Gets the activate.
        /// </summary>
        /// <value>
        /// The activate.
        /// </value>
        public static string Activate => GetResource(TextResourceKeys.Activate);

        /// <summary>
        /// Gets the close.
        /// </summary>
        /// <value>
        /// The close.
        /// </value>
        public static string Close => GetResource(TextResourceKeys.Close);

        /// <summary>
        /// Gets the name of the group email user share.
        /// </summary>
        /// <value>
        /// The name of the group email user share.
        /// </value>
        public static string GroupEmailUserShareName => GetResource(TextResourceKeys.GroupEmailUserShareName);

        /// <summary>
        /// Gets the group email user share copy message.
        /// </summary>
        /// <value>
        /// The group email user share copy message.
        /// </value>
        public static string GroupEmailUserShareCopyMessage => GetResource(TextResourceKeys.GroupEmailUserShareCopyMessage);

        /// <summary>
        /// Gets the group email user share users.
        /// </summary>
        /// <value>
        /// The group email user share users.
        /// </value>
        public static string GroupEmailUserShareUsers => GetResource(TextResourceKeys.GroupEmailUserShareUsers);

        /// <summary>
        /// Gets the select all.
        /// </summary>
        /// <value>
        /// The select all.
        /// </value>
        public static string SelectAll => GetResource(TextResourceKeys.SelectAll);

        /// <summary>
        /// Gets the name of the unblock users share.
        /// </summary>
        /// <value>
        /// The name of the unblock users share.
        /// </value>
        public static string UnblockUsersShareName => GetResource(TextResourceKeys.UnblockUsersShareName);

        /// <summary>
        /// Gets the unblock users share unblock message.
        /// </summary>
        /// <value>
        /// The unblock users share unblock message.
        /// </value>
        public static string UnblockUsersShareConfirmationMessage => GetResource(TextResourceKeys.UnblockUsersShareConfirmationMessage);

        /// <summary>
        /// Gets the unblock.
        /// </summary>
        /// <value>
        /// The unblock.
        /// </value>
        public static string Unblock => GetResource(TextResourceKeys.Unblock);

        /// <summary>
        /// Gets the create password for users share confirmation message.
        /// </summary>
        /// <value>
        /// The create password for users share confirmation message.
        /// </value>
        public static string CreatePasswordShareConfirmationMessage => GetResource(TextResourceKeys.CreatePasswordShareConfirmationMessage);

        /// <summary>
        /// Gets the name of the create password for users share.
        /// </summary>
        /// <value>
        /// The name of the create password for users share.
        /// </value>
        public static string CreatePasswordShareName => GetResource(TextResourceKeys.CreatePasswordShareName);

        /// <summary>
        /// Gets the create.
        /// </summary>
        /// <value>
        /// The create.
        /// </value>
        public static string Create => GetResource(TextResourceKeys.Create);

        /// <summary>
        /// Gets the move.
        /// </summary>
        /// <value>
        /// The move.
        /// </value>
        public static string Move => GetResource(TextResourceKeys.Move);

        /// <summary>
        /// Gets the move user share select option.
        /// </summary>
        /// <value>
        /// The move user share select option.
        /// </value>
        public static string MoveUserShareSelectOption => GetResource(TextResourceKeys.MoveUserShareSelectOption);

        /// <summary>
        /// Gets the administrator user list delete user unique identifier header.
        /// </summary>
        /// <value>
        /// The administrator user list delete user unique identifier header.
        /// </value>
        public static string AdminUserListDeleteUserGuidHeader => GetResource(TextResourceKeys.AdminUserListDeleteUserGuidHeader);

        /// <summary>
        /// Gets the name of the remove users share.
        /// </summary>
        /// <value>
        /// The name of the remove users share.
        /// </value>
        public static string RemoveUsersShareName => GetResource(TextResourceKeys.RemoveUsersShareName);

        /// <summary>
        /// Gets the remove user share confirmation message.
        /// </summary>
        /// <value>
        /// The remove user share confirmation message.
        /// </value>
        public static string RemoveUserShareConfirmationMessage => GetResource(TextResourceKeys.RemoveUserShareConfirmationMessage);

        /// <summary>
        /// Gets the remove user share select admin option.
        /// </summary>
        /// <value>
        /// The remove user share select admin option.
        /// </value>
        public static string RemoveUserShareSelectAdminOption => GetResource(TextResourceKeys.RemoveUserShareSelectAdminOption);

        /// <summary>
        /// Gets the remove user share sso account.
        /// </summary>
        /// <value>
        /// The remove user share sso account.
        /// </value>
        public static string RemoveUserShareSsoAccount => GetResource(TextResourceKeys.RemoveUserShareSsoAccount);

        /// <summary>
        /// Gets the admin remove users change owner.
        /// </summary>
        /// <value>
        /// The admin remove users change owner.
        /// </value>
        public static string AdminRemoveUsersChangeOwner => GetResource(TextResourceKeys.AdminRemoveUsersChangeOwner);

        /// <summary>
        /// Gets the administrator menu publisher sso.
        /// </summary>
        /// <value>
        /// The administrator menu publisher sso.
        /// </value>
        public static string AdministratorMenuPublisherSso => GetResource(TextResourceKeys.AdministratorMenuPublisherSso);

        /// <summary>
        /// Gets the administrator menu HelpCenter.
        /// </summary>
        /// <value>
        /// The administrator menu HelpCenter.
        /// </value>
        public static string AdministratorMenuHelpCenter => GetResource(TextResourceKeys.AdministratorMenuHelpCenter);

        /// <summary>
        /// Gets the administrator menu fallback setting.
        /// </summary>
        /// <value>
        /// The administrator menu fallback setting.
        /// </value>
        public static string AdministratorMenuFallbackSetting => GetResource(TextResourceKeys.AdministratorMenuFallbackSetting);

        /// <summary>
        /// Gets the administrator menu batch job setting.
        /// </summary>
        /// <value>
        /// The administrator menu batch job setting.
        /// </value>
        public static string AdministratorMenuBatchJobSetting => GetResource(TextResourceKeys.AdministratorMenuBatchJobSetting);

        /// <summary>
        /// Gets the admin batch job page title.
        /// </summary>
        /// <value>
        /// The admin batch job page title.
        /// </value>
        public static string AdminBatchJobPageTitle => GetResource(TextResourceKeys.AdminBatchJobPageTitle);

        /// <summary>
        /// Gets the administrator website texts menu.
        /// </summary>
        /// <value>
        /// The administrator website texts menu.
        /// </value>
        public static string AdministratorMenuWebsiteTexts => GetResource(TextResourceKeys.AdministratorMenuWebsiteTexts);

        /// <summary>
        /// Gets the administrator menu email placeholder.
        /// </summary>
        /// <value>
        /// The administrator menu email placeholder.
        /// </value>
        public static string AdministratorMenuEmailPlaceholder => GetResource(TextResourceKeys.AdministratorMenuEmailPlaceholder);

        /// <summary>
        /// Gets the administrator menu email template.
        /// </summary>
        /// <value>
        /// The administrator menu email template.
        /// </value>
        public static string AdministratorMenuEmailTemplate => GetResource(TextResourceKeys.AdministratorMenuEmailTemplate);

        /// <summary>
        /// Gets the report submenu application usage.
        /// </summary>
        /// <value>
        /// The report submenu application usage.
        /// </value>
        public static string ReportSubmenuApplicationUsage => GetResource(TextResourceKeys.ReportSubmenuApplicationUsage);

        /// <summary>
        /// Gets the report submenu source use.
        /// </summary>
        /// <value>
        /// The report submenu source use.
        /// </value>
        public static string ReportSubmenuSourceUse => GetResource(TextResourceKeys.ReportSubmenuSourceUse);

        /// <summary>
        /// Gets the report submenu visit use.
        /// </summary>
        /// <value>
        /// The report submenu visit use.
        /// </value>
        public static string ReportSubmenuVisitUse => GetResource(TextResourceKeys.ReportSubmenuVisitUse);

        /// <summary>
        /// Gets the alerts.
        /// </summary>
        /// <value>
        /// The alerts.
        /// </value>
        public static string Alerts => GetResource(TextResourceKeys.Alerts);

        /// <summary>
        /// Gets the report submenu administration.
        /// </summary>
        /// <value>
        /// The report submenu administration.
        /// </value>
        public static string ReportSubmenuAdministration => GetResource(TextResourceKeys.ReportSubmenuAdministration);

        /// <summary>
        /// Gets the report submenu invoicing.
        /// </summary>
        /// <value>
        /// The report submenu invoicing.
        /// </value>
        public static string ReportSubmenuInvoicing => GetResource(TextResourceKeys.ReportSubmenuInvoicing);

        /// <summary>
        /// Gets the remove users search person placeholder.
        /// </summary>
        /// <value>
        /// The remove users search person placeholder.
        /// </value>
        public static string RemoveUsersSearchPersonPlaceholder => GetResource(TextResourceKeys.RemoveUsersSearchPersonPlaceholder);

        /// <summary>
        /// Gets the valid.
        /// </summary>
        /// <value>
        /// The valid.
        /// </value>
        public static string Valid => GetResource(TextResourceKeys.Valid);

        /// <summary>
        /// Gets the name of the company list header for company name.
        /// </summary>
        /// <value>
        /// The name of the company list header for company name.
        /// </value>
        public static string CompanyListHeaderCompanyName => GetResource(TextResourceKeys.CompanyListHeaderCompanyName);

        /// <summary>
        /// Gets the company list header start date.
        /// </summary>
        /// <value>
        /// The company list header start date.
        /// </value>
        public static string CompanyListHeaderStartDate => GetResource(TextResourceKeys.CompanyListHeaderStartDate);

        /// <summary>
        /// Gets the company list header end date.
        /// </summary>
        /// <value>
        /// The company list header end date.
        /// </value>
        public static string CompanyListHeaderEndDate => GetResource(TextResourceKeys.CompanyListHeaderEndDate);

        /// <summary>
        /// Gets the company list header maximum users.
        /// </summary>
        /// <value>
        /// The company list header maximum users.
        /// </value>
        public static string CompanyListHeaderMaximumUsers => GetResource(TextResourceKeys.CompanyListHeaderMaximumUsers);

        /// <summary>
        /// Gets the company list header current users.
        /// </summary>
        /// <value>
        /// The company list header current users.
        /// </value>
        public static string CompanyListHeaderCurrentUsers => GetResource(TextResourceKeys.CompanyListHeaderCurrentUsers);

        /// <summary>
        /// Gets the company list search company.
        /// </summary>
        /// <value>
        /// The company list search company.
        /// </value>
        public static string CompanyListSearchCompany => GetResource(TextResourceKeys.CompanyListSearchCompany);

        /// <summary>
        /// Gets the company list search company note.
        /// </summary>
        /// <value>
        /// The company list search company note.
        /// </value>
        public static string CompanyListSearchCompanyNote => GetResource(TextResourceKeys.CompanyListSearchCompanyNote);

        /// <summary>
        /// Gets the company list panel recently viewed company.
        /// </summary>
        /// <value>
        /// The company list panel recently viewed company.
        /// </value>
        public static string CompanyListSectionRecentlyViewedCompany => GetResource(TextResourceKeys.CompanyListSectionRecentlyViewedCompany);

        /// <summary>
        /// Gets the company list button add company.
        /// </summary>
        /// <value>
        /// The company list button add company.
        /// </value>
        public static string CompanyListButtonAddCompany => GetResource(TextResourceKeys.CompanyListButtonAddCompany);

        /// <summary>
        /// Gets the university.
        /// </summary>
        /// <value>
        /// The university.
        /// </value>
        public static string University => GetResource(TextResourceKeys.University);

        /// <summary>
        /// Gets the company list sort order start date.
        /// </summary>
        /// <value>
        /// The company list sort order start date.
        /// </value>
        public static string CompanyListSortOrderStartDate => GetResource(TextResourceKeys.CompanyListSortOrderStartDate);

        /// <summary>
        /// Gets the company list sort order end date.
        /// </summary>
        /// <value>
        /// The company list sort order end date.
        /// </value>
        public static string CompanyListSortOrderEndDate => GetResource(TextResourceKeys.CompanyListSortOrderEndDate);

        /// <summary>
        /// Gets the name of the company list sort order company.
        /// </summary>
        /// <value>
        /// The name of the company list sort order company.
        /// </value>
        public static string CompanyListSortOrderCompanyName => GetResource(TextResourceKeys.CompanyListSortOrderCompanyName);

        /// <summary>
        /// Gets the company list no company selected.
        /// </summary>
        /// <value>
        /// The company list no company selected.
        /// </value>
        public static string CompanyListNoCompanySelected => GetResource(TextResourceKeys.CompanyListNoCompanySelected);

        /// <summary>
        /// Gets the company list single company selected.
        /// </summary>
        /// <value>
        /// The company list single company selected.
        /// </value>
        public static string CompanyListSingleCompanySelected => GetResource(TextResourceKeys.CompanyListSingleCompanySelected);

        /// <summary>
        /// Gets the company list multiple company selected.
        /// </summary>
        /// <value>
        /// The company list multiple company selected.
        /// </value>
        public static string CompanyListMultipleCompanySelected => GetResource(TextResourceKeys.CompanyListMultipleCompanySelected);

        /// <summary>
        /// Gets the company list remove selected companies.
        /// </summary>
        /// <value>
        /// The company list remove selected companies.
        /// </value>
        public static string CompanyListRemoveSelectedCompanies => GetResource(TextResourceKeys.CompanyListRemoveSelectedCompanies);

        /// <summary>
        /// Gets the remove company button remove.
        /// </summary>
        /// <value>
        /// The remove company button remove.
        /// </value>
        public static string RemoveCompanyButtonRemove => GetResource(TextResourceKeys.RemoveCompanyButtonRemove);

        /// <summary>
        /// Gets the name of the remove company header.
        /// </summary>
        /// <value>
        /// The name of the remove company header.
        /// </value>
        public static string RemoveCompanyHeaderName => GetResource(TextResourceKeys.RemoveCompanyHeaderName);

        /// <summary>
        /// Gets the user detail panel.
        /// </summary>
        /// <value>
        /// The user detail panel.
        /// </value>
        public static string UserDetailPanelUserDetail => GetResource(TextResourceKeys.UserDetailPanelUserDetail);

        /// <summary>
        /// Gets the user detail - user phone number.
        /// </summary>
        /// <value>
        /// The user phone number.
        /// </value>
        public static string UserDetailPhoneNumber => GetResource(TextResourceKeys.UserDetailPhoneNumber);

        /// <summary>
        /// Gets the user detail contract panel.
        /// </summary>
        /// <value>
        /// The user detail contract panel.
        /// </value>
        public static string UserDetailContractPanel => GetResource(TextResourceKeys.UserDetailContractPanel);

        /// <summary>
        /// Gets the user detail - contract end date.
        /// </summary>
        /// <value>
        /// The contract end date.
        /// </value>
        public static string UserDetailEndDate => GetResource(TextResourceKeys.UserDetailEndDate);

        /// <summary>
        /// Gets the user detail - administrator panel.
        /// </summary>
        /// <value>
        /// The user administrator panel.
        /// </value>
        public static string UserDetailAdministratorPanel => GetResource(TextResourceKeys.UserDetailAdministratorPanel);

        /// <summary>
        /// Gets the user detail account status panel.
        /// </summary>
        /// <value>
        /// The user detail account status panel.
        /// </value>
        public static string UserDetailAccountStatusPanel => GetResource(TextResourceKeys.UserDetailAccountStatusPanel);

        /// <summary>
        /// Gets the session.
        /// </summary>
        /// <value>
        /// The session.
        /// </value>
        public static string Session => GetResource(TextResourceKeys.Session);

        /// <summary>
        /// Gets the user detail - last login.
        /// </summary>
        /// <value>
        /// The user detail last login.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        public static string UserDetailLastActivity => GetResource(TextResourceKeys.UserDetailLastActivity);

        /// <summary>
        /// Gets the password.
        /// </summary>
        /// <value>
        /// The password.
        /// </value>
        public static string Password => GetResource(TextResourceKeys.Password);
        
        /// <summary>
        /// Gets the user detail lift.
        /// </summary>
        /// <value>
        /// The user detail lift.
        /// </value>
        public static string UserDetailLift => GetResource(TextResourceKeys.UserDetailLift);

        /// <summary>
        /// Gets the user detail - change password.
        /// </summary>
        /// <value>
        /// The user detail change password.
        /// </value>
        public static string UserDetailChangePassword => GetResource(TextResourceKeys.UserDetailChangePassword);

        /// <summary>
        /// Gets the user detail save and new.
        /// </summary>
        /// <value>
        /// The user detail save and new.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1711:IdentifiersShouldNotHaveIncorrectSuffix")]
        public static string UserDetailSaveNew => GetResource(TextResourceKeys.UserDetailSaveNew);

        /// <summary>
        /// Gets the blocked.
        /// </summary>
        /// <value>
        /// The blocked.
        /// </value>
        public static string Blocked => GetResource(TextResourceKeys.Blocked);

        /// <summary>
        /// Gets the user detail user status released.
        /// </summary>
        /// <value>
        /// The user status released.
        /// </value>
        public static string AdminUserDetailStatusReleased => GetResource(TextResourceKeys.AdminUserDetailStatusReleased);

        /// <summary>
        /// Gets the unconfirmed.
        /// </summary>
        /// <value>
        /// The unconfirmed.
        /// </value>
        public static string Unconfirmed => GetResource(TextResourceKeys.Unconfirmed);

        /// <summary>
        /// Gets the logged in.
        /// </summary>
        /// <value>
        /// The logged in.
        /// </value>
        public static string LoggedIn => GetResource(TextResourceKeys.LoggedIn);

        /// <summary>
        /// Gets the user detail user session status not logged-in.
        /// </summary>
        /// <value>
        /// The user session status not logged-in.
        /// </value>
        public static string AdminUserDetailSessionStatusNotLoggedIn => GetResource(TextResourceKeys.AdminUserDetailSessionStatusNotLoggedIn);

        /// <summary>
        /// Gets the user detail status yet not activated.
        /// </summary>
        /// <value>
        /// The user status yet not activated.
        /// </value>
        public static string AdminUserDetailStatusNotYetActivated => GetResource(TextResourceKeys.AdminUserDetailStatusNotYetActivated);

        /// <summary>
        /// Gets the user detail send email text
        /// </summary>
        /// <value>
        /// The user details send email text.
        /// </value>
        public static string AdminUserDetailSendEmails => GetResource(TextResourceKeys.AdminUserDetailSendEmails);

        /// <summary>
        /// Gets the user detail is free text
        /// </summary>
        /// <value>
        /// The user detail is free text.
        /// </value>
        public static string AdminUserDetailIsFree => GetResource(TextResourceKeys.AdminUserDetailIsFree);

        /// <summary>
        /// Gets the user detail ignore status.
        /// </summary>
        /// <value>
        /// The user ignore status.
        /// </value>
        public static string AdminUserDetailIgnoreSso => GetResource(TextResourceKeys.AdminUserDetailIgnoreSso);

        /// <summary>
        /// Gets the name of the user detail kluwer user.
        /// </summary>
        /// <value>
        /// The name of the user detail kluwer user.
        /// </value>
        public static string AdminUserDetailKluwerUserName => GetResource(TextResourceKeys.AdminUserDetailKluwerUserName);

        /// <summary>
        /// Gets the user detail alternative user identifier.
        /// </summary>
        /// <value>
        /// The user detail alternative user identifier.
        /// </value>
        public static string UserDetailAlternativeUserId => GetResource(TextResourceKeys.UserDetailAlternativeUserId);

        /// <summary>
        /// Gets the name of the admin user detail new user.
        /// </summary>
        /// <value>
        /// The name of the admin user detail new user.
        /// </value>
        public static string AdminUserDetailNewUserName => GetResource(TextResourceKeys.AdminUserDetailNewUserName);

        /// <summary>
        /// Gets the admin user detail password generation success header.
        /// </summary>
        /// <value>
        /// The admin user detail password generation success header.
        /// </value>
        public static string AdminUserDetailPasswordGenerationSuccessHeader => GetResource(TextResourceKeys.AdminUserDetailPasswordGenerationSuccessHeader);

        /// <summary>
        /// Gets the admin user detail API secret key header.
        /// </summary>
        /// <value>
        /// The admin user detail API secret key header.
        /// </value>
        public static string AdminUserDetailApiSecretKeyHeader => GetResource(TextResourceKeys.AdminUserDetailApiSecretKeyHeader);

        /// <summary>
        /// Gets the admin user detail API secret key success header.
        /// </summary>
        /// <value>
        /// The admin user detail API secret key success header.
        /// </value>
        public static string AdminUserDetailApiSecretKeySuccessHeader => GetResource(TextResourceKeys.AdminUserDetailApiSecretKeySuccessHeader);

        /// <summary>
        /// Gets the admin user detail API secret key.
        /// </summary>
        /// <value>
        /// The admin user detail API secret key.
        /// </value>
        public static string AdminUserDetailApiSecretKey => GetResource(TextResourceKeys.AdminUserDetailApiSecretKey);

        /// <summary>
        /// Gets the admin user detail is allow user level password generation.
        /// </summary>
        /// <value>
        /// The admin user detail is allow user level password generation.
        /// </value>
        public static string AdminUserDetailIsAllowUserLevelPasswordGeneration => GetResource(TextResourceKeys.AdminUserDetailIsAllowUserLevelPasswordGeneration);

        /// <summary>
        /// Gets the admin send source access rights change report.
        /// </summary>
        /// <value>
        /// The admin send source access rights change report.
        /// </value>
        public static string AdminSendSourceAccessRightsChangeReport => GetResource(TextResourceKeys.AdminSendSourceAccessRightsChangeReport);

        /// <summary>
        /// Gets the admin reports invoice overview factory method.
        /// </summary>
        /// <value>
        /// The admin reports invoice overview factory method.
        /// </value>
        public static string AdminReportsInvoiceOverviewFactoryMethod => GetResource(TextResourceKeys.AdminReportsInvoiceOverviewFactoryMethod);

        /// <summary>
        /// Gets the company setting address.
        /// </summary>
        /// <value>
        /// The company setting address.
        /// </value>
        public static string CompanySettingAddress => GetResource(TextResourceKeys.CompanySettingAddress);

        /// <summary>
        /// Gets the company setting place.
        /// </summary>
        /// <value>
        /// The company setting place.
        /// </value>
        public static string CompanySettingPlace => GetResource(TextResourceKeys.CompanySettingPlace);

        /// <summary>
        /// Gets the email address.
        /// </summary>
        /// <value>
        /// The email address.
        /// </value>
        public static string EmailAddress => GetResource(TextResourceKeys.EmailAddress);

        /// <summary>
        /// Gets the company setting available helpdesk.
        /// </summary>
        /// <value>
        /// The company setting available helpdesk.
        /// </value>
        public static string CompanySettingAvailableHelpdesk => GetResource(TextResourceKeys.CompanySettingAvailableHelpdesk);

        /// <summary>
        /// Gets the company setting feedback Page.
        /// </summary>
        /// <value>
        /// The company setting feedback Page.
        /// </value>
        public static string CompanySettingFeedbackPageText => GetResource(TextResourceKeys.CompanySettingFeedbackPageText);

        /// <summary>
        /// Gets the company setting site configuration.
        /// </summary>
        /// <value>
        /// The company setting site configuration.
        /// </value>
        public static string CompanySettingSiteConfiguration => GetResource(TextResourceKeys.CompanySettingSiteConfiguration);

        /// <summary>
        /// Gets the company setting help desk.
        /// </summary>
        /// <value>
        /// The company setting help desk.
        /// </value>
        public static string CompanySettingHelpdesk => GetResource(TextResourceKeys.CompanySettingHelpdesk);

        /// <summary>
        /// Gets the company setting top header text.
        /// </summary>
        /// <value>
        /// The company setting top header text.
        /// </value>
        public static string CompanySettingHeaderCompany => GetResource(TextResourceKeys.CompanySettingHeaderCompany);

        /// <summary>
        /// Gets the company logo text.
        /// </summary>
        /// <value>
        /// The company logo text.
        /// </value>
        public static string CompanyLogoText => GetResource(TextResourceKeys.CompanyLogoText);

        /// <summary>
        /// Gets the job code.
        /// </summary>
        /// <value>
        /// The job code.
        /// </value>
        public static string JobCode => GetResource(TextResourceKeys.JobCode);

        /// <summary>
        /// Gets the last updated on.
        /// </summary>
        /// <value>
        /// The last updated on.
        /// </value>
        public static string LastUpdatedOn => GetResource(TextResourceKeys.LastUpdatedOn);

        /// <summary>
        /// Gets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public static string BatchJobStatus => GetResource(TextResourceKeys.BatchJobStatus);

        /// <summary>
        /// Gets the description.
        /// </summary>
        /// <value>
        /// The description.
        /// </value>
        public static string Description => GetResource(TextResourceKeys.Description);

        /// <summary>
        /// Gets the content.
        /// </summary>
        /// <value>
        /// The content.
        /// </value>
        public static string Content => GetResource(TextResourceKeys.Content);

        /// <summary>
        /// Gets the save text.
        /// </summary>
        /// <value>
        /// The save text.
        /// </value>
        public static string SaveText => GetResource(TextResourceKeys.SaveText);

        /// <summary>
        /// Gets the back.
        /// </summary>
        /// <value>
        /// The back.
        /// </value>
        public static string Back => GetResource(TextResourceKeys.Back);

        /// <summary>
        /// Gets the admin website content page title.
        /// </summary>
        /// <value>
        /// The admin website content page title.
        /// </value>
        public static string AdminWebsiteContentPageTitle => GetResource(TextResourceKeys.AdminWebsiteContentPageTitle);

        /// <summary>
        /// Gets the admin website content Delete.
        /// </summary>
        /// <value>
        /// The admin website content Delete.
        /// </value>
        public static string AdminWebsiteContentDelete => GetResource(TextResourceKeys.AdminWebsiteContentDelete);

        /// <summary>
        /// Gets the admin website content Delete Text.
        /// </summary>
        /// <value>
        /// The admin website content Delete Text.
        /// </value>
        public static string AdminWebsiteContentDeleteText => GetResource(TextResourceKeys.AdminWebsiteContentDeleteText);

        /// <summary>
        /// Gets the admin website content text submenu overview.
        /// </summary>
        /// <value>
        /// The admin website content text submenu overview.
        /// </value>
        public static string AdminWebsiteContentTextSubmenuOverview => GetResource(TextResourceKeys.AdminWebsiteContentTextSubmenuOverview);

        /// <summary>
        /// Gets the admin website content text list add new website text.
        /// </summary>
        /// <value>
        /// The admin website content text list add new website text.
        /// </value>
        public static string AdminWebsiteContentTextListAddNewWebsiteText => GetResource(TextResourceKeys.AdminWebsiteContentTextListAddNewWebsiteText);

        /// <summary>
        /// Gets the action.
        /// </summary>
        /// <value>
        /// The action.
        /// </value>
        public static string Action => GetResource(TextResourceKeys.Action);
        
        /// <summary>
        /// Gets the URL.
        /// </summary>
        /// <value>
        /// The URL.
        /// </value>
        [SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public static string Url => GetResource(TextResourceKeys.Url);
        
        /// <summary>
        /// Gets the admin publisher sso title.
        /// </summary>
        /// <value>
        /// The admin publisher sso title.
        /// </value>
        public static string AdminPublisherSsoTitle => GetResource(TextResourceKeys.AdminPublisherSsoTitle);

        /// <summary>
        /// Gets the admin publisher sso header URL prefix.
        /// </summary>
        /// <value>
        /// The admin publisher sso header URL prefix.
        /// </value>
        [SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public static string AdminPublisherSsoHeaderUrlPrefix => GetResource(TextResourceKeys.AdminPublisherSsoHeaderUrlPrefix);

        /// <summary>
        /// Gets the admin publisher sso header protocol.
        /// </summary>
        /// <value>
        /// The admin publisher sso header protocol.
        /// </value>
        public static string AdminPublisherSsoHeaderProtocol => GetResource(TextResourceKeys.AdminPublisherSsoHeaderProtocol);

        /// <summary>
        /// Gets the admin publisher sso form title.
        /// </summary>
        /// <value>
        /// The admin publisher sso form title.
        /// </value>
        public static string AdminPublisherSsoFormTitle => GetResource(TextResourceKeys.AdminPublisherSsoFormTitle);

        /// <summary>
        /// Gets the inactive.
        /// </summary>
        /// <value>
        /// The inactive.
        /// </value>
        public static string Inactive => GetResource(TextResourceKeys.Inactive);

        /// <summary>
        /// Gets the delete publisher sso title.
        /// </summary>
        /// <value>
        /// The delete publisher sso title.
        /// </value>
        public static string DeletePublisherSsoTitle => GetResource(TextResourceKeys.DeletePublisherSsoTitle);

        /// <summary>
        /// Gets the admin publisher sso session request URL.
        /// </summary>
        /// <value>
        /// The admin publisher sso session request URL.
        /// </value>
        [SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public static string AdminPublisherSsoSessionRequestUrl => GetResource(TextResourceKeys.AdminPublisherSsoSessionRequestUrl);

        /// <summary>
        /// Gets the name of the admin publisher sso SOAP function.
        /// </summary>
        /// <value>
        /// The name of the admin publisher sso SOAP function.
        /// </value>
        public static string AdminPublisherSsoSoapFunctionName => GetResource(TextResourceKeys.AdminPublisherSsoSoapFunctionName);

        /// <summary>
        /// Gets the admin publisher sso SOAP function value.
        /// </summary>
        /// <value>
        /// The admin publisher sso SOAP function value.
        /// </value>
        public static string AdminPublisherSsoSoapFunctionValue => GetResource(TextResourceKeys.AdminPublisherSsoSoapFunctionValue);

        /// <summary>
        /// Gets the admin publisher sso SOAP function parameters.
        /// </summary>
        /// <value>
        /// The admin publisher sso SOAP function parameters.
        /// </value>
        public static string AdminPublisherSsoSoapFunctionParameters => GetResource(TextResourceKeys.AdminPublisherSsoSoapFunctionParameters);

        /// <summary>
        /// Gets the admin publisher ss SOAP proxy class file path.
        /// </summary>
        /// <value>
        /// The admin publisher ss SOAP proxy class file path.
        /// </value>
        public static string AdminPublisherSsoSoapProxyClassFilePath => GetResource(TextResourceKeys.AdminPublisherSsoSoapProxyClassFilePath);

        /// <summary>
        /// Gets the type of the admin publisher sso SOAP proxy class.
        /// </summary>
        /// <value>
        /// The type of the admin publisher sso SOAP proxy class.
        /// </value>
        public static string AdminPublisherSsoSoapProxyClassType => GetResource(TextResourceKeys.AdminPublisherSsoSoapProxyClassType);

        /// <summary>
        /// Gets the admin publisher sso session request identifier.
        /// </summary>
        /// <value>
        /// The admin publisher sso session request identifier.
        /// </value>
        public static string AdminPublisherSsoSessionRequestId => GetResource(TextResourceKeys.AdminPublisherSsoSessionRequestId);

        /// <summary>
        /// Gets the admin publisher sso extra URL parameter.
        /// </summary>
        /// <value>
        /// The admin publisher sso extra URL parameter.
        /// </value>
        [SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public static string AdminPublisherSsoExtraUrlParameter => GetResource(TextResourceKeys.AdminPublisherSsoExtraUrlParameter);

        /// <summary>
        /// Gets the admin publisher sso agent configuration file path.
        /// </summary>
        /// <value>
        /// The admin publisher sso agent configuration file path.
        /// </value>
        public static string AdminPublisherSsoAgentConfigFilePath => GetResource(TextResourceKeys.AdminPublisherSsoAgentConfigFilePath);

        /// <summary>
        /// Gets the admin publisher sso use mtom.
        /// </summary>
        /// <value>
        /// The admin publisher sso use mtom.
        /// </value>
        public static string AdminPublisherSsoUseMtom => GetResource(TextResourceKeys.AdminPublisherSsoUseMtom);

        /// <summary>
        /// Gets the admin publisher sso saml field definition.
        /// </summary>
        /// <value>
        /// The admin publisher sso saml field definition.
        /// </value>
        public static string AdminPublisherSsoSamlFieldDefinition => GetResource(TextResourceKeys.AdminPublisherSsoSamlFieldDefinition);

        /// <summary>
        /// Gets the name of the admin publisher sso saml parameter.
        /// </summary>
        /// <value>
        /// The name of the admin publisher sso saml parameter.
        /// </value>
        public static string AdminPublisherSsoSamlParameterName => GetResource(TextResourceKeys.AdminPublisherSsoSamlParameterName);

        /// <summary>
        /// Gets the admin publisher sso saml parameter value.
        /// </summary>
        /// <value>
        /// The admin publisher sso saml parameter value.
        /// </value>
        public static string AdminPublisherSsoSamlParameterValue => GetResource(TextResourceKeys.AdminPublisherSsoSamlParameterValue);

        /// <summary>
        /// Gets the admin publisher sso saml URL parameter.
        /// </summary>
        /// <value>
        /// The admin publisher sso saml URL parameter.
        /// </value>
        [SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public static string AdminPublisherSsoSamlUrlParameter => GetResource(TextResourceKeys.AdminPublisherSsoSamlUrlParameter);

        /// <summary>
        /// Gets the admin publisher sso placeholder text.
        /// </summary>
        /// <value>
        /// The admin publisher sso placeholder text.
        /// </value>
        public static string AdminPublisherSsoPlaceholderText => GetResource(TextResourceKeys.AdminPublisherSsoPlaceholderText);

        /// <summary>
        /// Gets the add.
        /// </summary>
        /// <value>
        /// The add.
        /// </value>
        public static string Add => GetResource(TextResourceKeys.Add);

        /// <summary>
        /// Gets the update button tooltip.
        /// </summary>
        /// <value>
        /// The update button tooltip.
        /// </value>
        public static string UpdateButtonTooltip => GetResource(TextResourceKeys.UpdateButtonTooltip);

        /// <summary>
        /// Gets the admin external dossier approval email domain.
        /// </summary>
        /// <value>
        /// The admin external dossier approval email domain.
        /// </value>
        public static string AdminExternalDossierApprovalEmailDomain => GetResource(TextResourceKeys.AdminExternalDossierApprovalEmailDomain);

        /// <summary>
        /// Gets the admin external dossier approval email domain.
        /// </summary>
        /// <value>
        /// The admin external dossier approval email domain.
        /// </value>
        public static string AdminExternalDossierApprovalEmailDomainName => GetResource(TextResourceKeys.AdminExternalDossierApprovalEmailDomainName);

        /// <summary>
        /// Gets the change approval status external dossier header.
        /// </summary>
        /// <value>
        /// The change approval status external dossier header.
        /// </value>
        public static string ChangeApprovalStatusExternalDossierHeader => GetResource(TextResourceKeys.ChangeApprovalStatusExternalDossierHeader);

        /// <summary>
        /// Gets the change.
        /// </summary>
        /// <value>
        /// The change.
        /// </value>
        public static string Change => GetResource(TextResourceKeys.Change);

        /// <summary>
        /// Gets the user role assignment breadcrumb.
        /// </summary>
        /// <value>
        /// The user role assignment breadcrumb.
        /// </value>
        public static string UserRoleAssignmentBreadcrumb => GetResource(TextResourceKeys.UserRoleAssignmentBreadcrumb);

        /// <summary>
        /// Gets the administrator news menu setting.
        /// </summary>
        /// <value>
        /// The administrator news menu setting.
        /// </value>
        public static string AdministratorNewsMenuSetting => GetResource(TextResourceKeys.AdministratorNewsMenuSetting);

        /// <summary>
        /// Gets the admin company news text submenu overview.
        /// </summary>
        /// <value>
        /// The admin company news text submenu overview.
        /// </value>
        public static string AdminCompanyNewsTextSubmenuOverview => GetResource(TextResourceKeys.AdminCompanyNewsTextSubmenuOverview);

        /// <summary>
        /// Gets the admin news text submenu overview.
        /// </summary>
        /// <value>
        /// The admin news text submenu overview.
        /// </value>
        public static string AdminNewsTextSubmenuOverview => GetResource(TextResourceKeys.AdminNewsTextSubmenuOverview);

        /// <summary>
        /// Gets the admin news text list add news text.
        /// </summary>
        /// <value>
        /// The admin news text list add news text.
        /// </value>
        public static string AdminNewsTextListAddNewsText => GetResource(TextResourceKeys.AdminNewsTextListAddNewsText);

        /// <summary>
        /// Gets the admin news page title.
        /// </summary>
        /// <value>
        /// The admin news page title.
        /// </value>
        public static string AdminNewsPageTitle => GetResource(TextResourceKeys.AdminNewsPageTitle);

        /// <summary>
        /// Gets the news.
        /// </summary>
        /// <value>
        /// The news.
        /// </value>
        public static string News => GetResource(TextResourceKeys.News);

        /// <summary>
        /// Gets the admin news date added.
        /// </summary>
        /// <value>
        /// The admin news date added.
        /// </value>
        public static string AdminNewsDateAdded => GetResource(TextResourceKeys.AdminNewsDateAdded);

        /// <summary>
        /// Gets the admin news created by.
        /// </summary>
        /// <value>
        /// The admin news created by.
        /// </value>
        public static string AdminNewsCreatedBy => GetResource(TextResourceKeys.AdminNewsCreatedBy);

        /// <summary>
        /// Gets the admin news status.
        /// </summary>
        /// <value>
        /// The admin news status.
        /// </value>
        public static string AdminNewsStatus => GetResource(TextResourceKeys.AdminNewsStatus);

        /// <summary>
        /// Gets the admin news delete text.
        /// </summary>
        /// <value>
        /// The admin news delete text.
        /// </value>
        public static string AdminNewsDeleteText => GetResource(TextResourceKeys.AdminNewsDeleteText);

        /// <summary>
        /// Gets the content of the admin news.
        /// </summary>
        /// <value>
        /// The content of the admin news.
        /// </value>
        public static string AdminNewsContent => GetResource(TextResourceKeys.AdminNewsContent);

        /// <summary>
        /// Gets the admin news expiry days.
        /// </summary>
        /// <value>
        /// The admin news expiry days.
        /// </value>
        public static string AdminNewsExpiryDays => GetResource(TextResourceKeys.AdminNewsExpiryDays);

        /// <summary>
        /// Gets the admin news expiry days disable.
        /// </summary>
        /// <value>
        /// The admin news expiry days disable.
        /// </value>
        public static string AdminNewsExpiryDaysDisable => GetResource(TextResourceKeys.AdminNewsExpiryDaysDisable);

        /// <summary>
        /// Gets the admin news expiry days one day.
        /// </summary>
        /// <value>
        /// The admin news expiry days one day.
        /// </value>
        public static string AdminNewsExpiryDaysOneDay => GetResource(TextResourceKeys.AdminNewsExpiryDaysOneDay);

        /// <summary>
        /// Gets the admin news expiry days one month.
        /// </summary>
        /// <value>
        /// The admin news expiry days one month.
        /// </value>
        public static string AdminNewsExpiryDaysOneMonth => GetResource(TextResourceKeys.AdminNewsExpiryDaysOneMonth);

        /// <summary>
        /// Gets the admin news is enable.
        /// </summary>
        /// <value>
        /// The admin news is enable.
        /// </value>
        public static string AdminNewsIsEnable => GetResource(TextResourceKeys.AdminNewsIsEnable);

        /// <summary>
        /// Gets the admin news disable.
        /// </summary>
        /// <value>
        /// The admin news disable.
        /// </value>
        public static string AdminNewsDisable => GetResource(TextResourceKeys.AdminNewsDisable);

        /// <summary>
        /// Gets the admin news created date.
        /// </summary>
        /// <value>
        /// The admin news created date.
        /// </value>
        public static string AdminNewsCreatedDate => GetResource(TextResourceKeys.AdminNewsCreatedDate);

        /// <summary>
        /// Gets the admin news item.
        /// </summary>
        /// <value>
        /// The admin news item.
        /// </value>
        public static string AdminNewsItem => GetResource(TextResourceKeys.AdminNewsItem);

        /// <summary>
        /// Gets the admin news company type all companies.
        /// </summary>
        /// <value>
        /// The admin news company type all companies.
        /// </value>
        public static string AdminNewsCompanyTypeAllCompanies => GetResource(TextResourceKeys.AdminNewsCompanyTypeAllCompanies);

        /// <summary>
        /// Gets the admin news company type all government companies.
        /// </summary>
        /// <value>
        /// The admin news company type all government companies.
        /// </value>
        public static string AdminNewsCompanyTypeAllGovernmentCompanies => GetResource(TextResourceKeys.AdminNewsCompanyTypeAllGovernmentCompanies);

        /// <summary>
        /// Gets the admin news company type all universities.
        /// </summary>
        /// <value>
        /// The admin news company type all universities.
        /// </value>
        public static string AdminNewsCompanyTypeAllUniversities => GetResource(TextResourceKeys.AdminNewsCompanyTypeAllUniversities);

        /// <summary>
        /// Gets the admin news archive.
        /// </summary>
        /// <value>
        /// The admin news archive.
        /// </value>
        public static string AdminNewsArchive => GetResource(TextResourceKeys.AdminNewsArchive);

        /// <summary>
        /// Gets the type of the admin news customer.
        /// </summary>
        /// <value>
        /// The type of the admin news customer.
        /// </value>
        public static string AdminNewsCustomerType => GetResource(TextResourceKeys.AdminNewsCustomerType);

        /// <summary>
        /// Gets the enabled.
        /// </summary>
        /// <value>
        /// The enabled.
        /// </value>
        public static string Enabled => GetResource(TextResourceKeys.Enabled);

        /// <summary>
        /// Gets the admin news status expired.
        /// </summary>
        /// <value>
        /// The admin news status expired.
        /// </value>
        public static string AdminNewsStatusExpired => GetResource(TextResourceKeys.AdminNewsStatusExpired);

        /// <summary>
        /// Gets the admin news send email.
        /// </summary>
        /// <value>
        /// The admin news send email.
        /// </value>
        public static string AdminNewsSendEmail => GetResource(TextResourceKeys.AdminNewsSendEmail);

        /// <summary>
        /// Gets the admin news status not expired.
        /// </summary>
        /// <value>
        /// The admin news status not expired.
        /// </value>
        public static string AdminNewsStatusNotExpired => GetResource(TextResourceKeys.AdminNewsStatusNotExpired);

        /// <summary>
        /// Gets the website.
        /// </summary>
        /// <value>
        /// The website.
        /// </value>
        public static string Website => GetResource(TextResourceKeys.Website);

        /// <summary>
        /// Gets the type of the admin application usage application.
        /// </summary>
        /// <value>
        /// The type of the admin application usage application.
        /// </value>
        public static string AdminApplicationUsageApplicationType => GetResource(TextResourceKeys.AdminApplicationUsageApplicationType);

        /// <summary>
        /// Gets the admin application usage report period.
        /// </summary>
        /// <value>
        /// The admin application usage report period.
        /// </value>
        public static string AdminApplicationUsageReportPeriod => GetResource(TextResourceKeys.AdminApplicationUsageReportPeriod);

        /// <summary>
        /// Gets the department.
        /// </summary>
        /// <value>
        /// The department.
        /// </value>
        public static string Department => GetResource(TextResourceKeys.Department);

        /// <summary>
        /// Gets the function.
        /// </summary>
        /// <value>
        /// The function.
        /// </value>
        public static string Function => GetResource(TextResourceKeys.Function);

        /// <summary>
        /// Gets the admin application usage end date.
        /// </summary>
        /// <value>
        /// The admin application usage end date.
        /// </value>
        public static string AdminApplicationUsageEndDate => GetResource(TextResourceKeys.AdminApplicationUsageEndDate);

        /// <summary>
        /// Gets the type of the admin application usage report.
        /// </summary>
        /// <value>
        /// The type of the admin application usage report.
        /// </value>
        public static string AdminApplicationUsageReportType => GetResource(TextResourceKeys.AdminApplicationUsageReportType);

        /// <summary>
        /// Gets the admin report all application.
        /// </summary>
        /// <value>
        /// The admin report all application.
        /// </value>
        public static string AdminReportAllApplication => GetResource(TextResourceKeys.AdminReportAllApplication);

        /// <summary>
        /// Gets the admin report total per year.
        /// </summary>
        /// <value>
        /// The admin report total per year.
        /// </value>
        public static string AdminReportTotalPerYear => GetResource(TextResourceKeys.AdminReportTotalPerYear);

        /// <summary>
        /// Gets the admin report total per quarter.
        /// </summary>
        /// <value>
        /// The admin report total per quarter.
        /// </value>
        public static string AdminReportTotalPerQuarter => GetResource(TextResourceKeys.AdminReportTotalPerQuarter);

        /// <summary>
        /// Gets the admin report total per month.
        /// </summary>
        /// <value>
        /// The admin report total per month.
        /// </value>
        public static string AdminReportTotalPerMonth => GetResource(TextResourceKeys.AdminReportTotalPerMonth);

        /// <summary>
        /// Gets the admin report total per week.
        /// </summary>
        /// <value>
        /// The admin report total per week.
        /// </value>
        public static string AdminReportTotalPerWeek => GetResource(TextResourceKeys.AdminReportTotalPerWeek);

        /// <summary>
        /// Gets the admin application usage header.
        /// </summary>
        /// <value>
        /// The admin application usage header.
        /// </value>
        public static string AdminApplicationUsageHeader => GetResource(TextResourceKeys.AdminApplicationUsageHeader);

        /// <summary>
        /// Gets the admin application usage all function.
        /// </summary>
        /// <value>
        /// The admin application usage all function.
        /// </value>
        public static string AdminApplicationUsageAllFunction => GetResource(TextResourceKeys.AdminApplicationUsageAllFunction);

        /// <summary>
        /// Gets the admin user visit all function.
        /// </summary>
        /// <value>
        /// The admin user visit all function.
        /// </value>
        public static string AdminUserVisitAllFunction => GetResource(TextResourceKeys.AdminUserVisitAllFunction);

        /// <summary>
        /// Gets the admin application usage all department.
        /// </summary>
        /// <value>
        /// The admin application usage all department.
        /// </value>
        public static string AdminApplicationUsageAllDepartment => GetResource(TextResourceKeys.AdminApplicationUsageAllDepartment);

        /// <summary>
        /// Gets the select all sites.
        /// </summary>
        /// <value>
        /// The select all sites.
        /// </value>
        public static string SelectAllSites => GetResource(TextResourceKeys.SelectAllSites);

        /// <summary>
        /// Gets the show.
        /// </summary>
        /// <value>
        /// The show.
        /// </value>
        public static string Show => GetResource(TextResourceKeys.Show);

        /// <summary>
        /// Gets the admin application usage report all government companies.
        /// </summary>
        /// <value>
        /// The admin application usage report all government companies.
        /// </value>
        public static string AdminApplicationUsageReportAllGovernmentCompanies => GetResource(TextResourceKeys.AdminApplicationUsageReportAllGovernmentCompanies);

        /// <summary>
        /// Gets the admin user visit report all government companies.
        /// </summary>
        /// <value>
        /// The admin user visit report all government companies.
        /// </value>
        public static string AdminUserVisitReportAllGovernmentCompanies => GetResource(TextResourceKeys.AdminUserVisitReportAllGovernmentCompanies);

        /// <summary>
        /// Gets the type of the admin application usage report search type text search.
        /// </summary>
        /// <value>
        /// The type of the admin application usage report search type text search.
        /// </value>
        public static string AdminApplicationUsageReportSearchTypeTextSearchType => GetResource(TextResourceKeys.AdminApplicationUsageReportSearchTypeTextSearchType);

        /// <summary>
        /// Gets the file upload title text.
        /// </summary>
        /// <value>
        /// The file upload title text.
        /// </value>
        public static string AdministratorMenuUploadFile => GetResource(TextResourceKeys.AdministratorMenuUploadFile);

        /// <summary>
        /// Gets the file upload document title text.
        /// </summary>
        /// <value>
        /// The file upload document title text.
        /// </value>
        public static string UploadFileTitle => GetResource(TextResourceKeys.UploadFileTitle);

        /// <summary>
        /// Gets the file upload select document label text.
        /// </summary>
        /// <value>
        /// The file upload select document label text.
        /// </value>
        public static string UploadFileLabel => GetResource(TextResourceKeys.UploadFileLabel);

        /// <summary>
        /// Gets the admin source usage select all sites.
        /// </summary>
        /// <value>
        /// The admin source usage select all sites.
        /// </value>
        public static string AdminSourceUsageSelectAllSites => GetResource(TextResourceKeys.AdminSourceUsageSelectAllSites);

        /// <summary>
        /// Gets the type of the admin source usage application.
        /// </summary>
        /// <value>
        /// The type of the admin source usage application.
        /// </value>
        public static string AdminSourceUsageApplicationType => GetResource(TextResourceKeys.AdminSourceUsageApplicationType);

        /// <summary>
        /// Gets the admin source usage company.
        /// </summary>
        /// <value>
        /// The admin source usage company.
        /// </value>
        public static string AdminSourceUsageCompany => GetResource(TextResourceKeys.AdminSourceUsageCompany);

        /// <summary>
        /// Gets the admin source usage report period.
        /// </summary>
        /// <value>
        /// The admin source usage report period.
        /// </value>
        public static string AdminSourceUsageReportPeriod => GetResource(TextResourceKeys.AdminSourceUsageReportPeriod);

        /// <summary>
        /// Gets the admin source usage end date.
        /// </summary>
        /// <value>
        /// The admin source usage end date.
        /// </value>
        public static string AdminSourceUsageEndDate => GetResource(TextResourceKeys.AdminSourceUsageEndDate);

        /// <summary>
        /// Gets the admin user visit header.
        /// </summary>
        /// <value>
        /// The admin user visit header.
        /// </value>
        public static string AdminUserVisitHeader => GetResource(TextResourceKeys.AdminUserVisitHeader);

        /// <summary>
        /// Gets the admin report timeout message.
        /// </summary>
        /// <value>
        /// The admin report timeout message.
        /// </value>
        public static string AdminReportTimeoutMessage => GetResource(TextResourceKeys.AdminReportTimeoutMessage);

        /// <summary>
        /// Gets the content viewer show toc.
        /// </summary>
        /// <value>
        /// The content viewer show toc.
        /// </value>
        public static string ContentViewerShowToc => GetResource(TextResourceKeys.ContentViewerShowToc);

        /// <summary>
        /// Gets the content viewer hide toc.
        /// </summary>
        /// <value>
        /// The content viewer hide toc.
        /// </value>
        public static string ContentViewerHideToc => GetResource(TextResourceKeys.ContentViewerHideToc);

        /// <summary>
        /// Gets the content viewer show meta.
        /// </summary>
        /// <value>
        /// The content viewer show meta.
        /// </value>
        public static string ContentViewerShowMeta => GetResource(TextResourceKeys.ContentViewerShowMeta);

        /// <summary>
        /// Gets the content viewer hide meta.
        /// </summary>
        /// <value>
        /// The content viewer hide meta.
        /// </value>
        public static string ContentViewerHideMeta => GetResource(TextResourceKeys.ContentViewerHideMeta);

        /// <summary>
        /// Gets the content viewer suggestion.
        /// </summary>
        /// <value>
        /// The content viewer suggestion.
        /// </value>
        public static string ContentViewerSuggestion => GetResource(TextResourceKeys.ContentViewerSuggestion);

        /// <summary>
        /// Gets the news select category.
        /// </summary>
        /// <value>
        /// The news select category.
        /// </value>
        public static string NewsSelectCategory => GetResource(TextResourceKeys.NewsSelectCategory);

        /// <summary>
        /// Gets all.
        /// </summary>
        /// <value>
        /// All.
        /// </value>
        public static string All => GetResource(TextResourceKeys.All);

        /// <summary>
        /// Gets the type of the content.
        /// </summary>
        /// <value>
        /// The type of the content.
        /// </value>
        public static string ContentType => GetResource(TextResourceKeys.ContentType);

        /// <summary>
        /// Gets the content of the news category.
        /// </summary>
        /// <value>
        /// The content of the news category.
        /// </value>
        public static string NewsCategoryContent => GetResource(TextResourceKeys.NewsCategoryContent);

        /// <summary>
        /// Gets the news category website.
        /// </summary>
        /// <value>
        /// The news category website.
        /// </value>
        public static string NewsCategoryWebsite => GetResource(TextResourceKeys.NewsCategoryWebsite);

        /// <summary>
        /// Gets the news category feature updates.
        /// </summary>
        /// <value>
        /// The news category feature updates.
        /// </value>
        public static string NewsCategoryFeatureUpdates => GetResource(TextResourceKeys.NewsCategoryFeatureUpdates);

        /// <summary>
        /// Gets the browser.
        /// </summary>
        /// <value>
        /// The browser.
        /// </value>
        public static string Browser => GetResource(TextResourceKeys.Browser);

        /// <summary>
        /// Gets the version.
        /// </summary>
        /// <value>
        /// The version.
        /// </value>
        public static string Version => GetResource(TextResourceKeys.Version);

        /// <summary>
        /// Gets the major version.
        /// </summary>
        /// <value>
        /// The major version.
        /// </value>
        public static string MajorVersion => GetResource(TextResourceKeys.MajorVersion);

        /// <summary>
        /// Gets the user agent.
        /// </summary>
        /// <value>
        /// The user agent.
        /// </value>
        public static string UserAgent => GetResource(TextResourceKeys.UserAgent);

        /// <summary>
        /// Gets the ip address.
        /// </summary>
        /// <value>
        /// The ip address.
        /// </value>
        public static string IpAddress => GetResource(TextResourceKeys.IpAddress);

        /// <summary>
        /// Gets the x forwarded for address.
        /// </summary>
        /// <value>
        /// The x forwarded for address.
        /// </value>
        public static string XForwardedForAddress => GetResource(TextResourceKeys.XForwardedForAddress);

        /// <summary>
        /// Gets the sso login.
        /// </summary>
        /// <value>
        /// The sso login.
        /// </value>
        public static string SsoLogOn => GetResource(TextResourceKeys.SsoLogOn);

        /// <summary>
        /// Gets the automatic log on document open URL with invalid token.
        /// </summary>
        /// <value>
        /// The automatic log on document open URL with invalid token.
        /// </value>
        [SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public static string AutoLogOnDocumentOpenUrlWithInvalidToken => GetResource(TextResourceKeys.AutoLogOnDocumentOpenUrlWithInvalidToken);

        /// <summary>
        /// Gets the automatic log on document open URL expired.
        /// </summary>
        /// <value>
        /// The automatic log on document open URL expired.
        /// </value>
        [SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public static string AutoLogOnDocumentOpenUrlExpired => GetResource(TextResourceKeys.AutoLogOnDocumentOpenUrlExpired);

        /// <summary>
        /// Gets the added on.
        /// </summary>
        /// <value>
        /// The added on.
        /// </value>
        public static string AddedOn => GetResource(TextResourceKeys.AddedOn);

        /// <summary>
        /// Gets the PDF content viewer show hide toc.
        /// </summary>
        /// <value>
        /// The PDF content viewer show hide toc.
        /// </value>
        public static string PdfContentViewerShowHideToc => GetResource(TextResourceKeys.PdfContentViewerShowHideToc);
        
        /// <summary>
        /// Gets the previous page.
        /// </summary>
        /// <value>
        /// The previous page.
        /// </value>
        public static string PreviousPage => GetResource(TextResourceKeys.PreviousPage);

        /// <summary>
        /// Gets the next page.
        /// </summary>
        /// <value>
        /// The next page.
        /// </value>
        public static string NextPage => GetResource(TextResourceKeys.NextPage);

        /// <summary>
        /// Gets the type of the internal content.
        /// </summary>
        /// <value>
        /// The type of the internal content.
        /// </value>
        public static string InternalContentType => GetResource(TextResourceKeys.InternalContentType);

        /// <summary>
        /// Gets the internal content subtype.
        /// </summary>
        /// <value>
        /// The internal content subtype.
        /// </value>
        public static string InternalContentSubtype => GetResource(TextResourceKeys.InternalContentSubtype);

        /// <summary>
        /// Gets the personal homepage.
        /// </summary>
        /// <value>
        /// The personal homepage.
        /// </value>
        public static string PersonalHomepage => GetResource(TextResourceKeys.PersonalHomepage);

        /// <summary>
        /// Gets the book reading lock release message.
        /// </summary>
        /// <value>
        /// The book reading lock release message.
        /// </value>
        public static string BookReadingLockReleaseMessage => GetResource(TextResourceKeys.BookReadingLockReleaseMessage);

        /// <summary>
        /// Gets the book reading lock user message.
        /// </summary>
        /// <value>
        /// The book reading lock user message.
        /// </value>
        public static string BookReadingLockUserMessage => GetResource(TextResourceKeys.BookReadingLockUserMessage);

        /// <summary>
        /// Gets the book reading lock users message.
        /// </summary>
        /// <value>
        /// The book reading lock users message.
        /// </value>
        public static string BookReadingLockUsersMessage => GetResource(TextResourceKeys.BookReadingLockUsersMessage);

        /// <summary>
        /// Gets the book reading lock lock header.
        /// </summary>
        /// <value>
        /// The book reading lock lock header.
        /// </value>
        public static string BookReadingLockLockHeader => GetResource(TextResourceKeys.BookReadingLockLockHeader);

        /// <summary>
        /// Gets the book reading lock release header.
        /// </summary>
        /// <value>
        /// The book reading lock release header.
        /// </value>
        public static string BookReadingLockReleaseHeader => GetResource(TextResourceKeys.BookReadingLockReleaseHeader);

        /// <summary>
        /// Gets the book reading lock release.
        /// </summary>
        /// <value>
        /// The book reading lock release.
        /// </value>
        public static string BookReadingLockRelease => GetResource(TextResourceKeys.BookReadingLockRelease);

        /// <summary>
        /// Gets the maximum document print warning message.
        /// </summary>
        /// <value>
        /// The maximum document print warning message.
        /// </value>
        public static string MaxDocumentPrintWarningMessage => GetResource(TextResourceKeys.MaxDocumentPrintWarningMessage);

        /// <summary>
        /// Gets the maximum document export warning message.
        /// </summary>
        /// <value>
        /// The maximum document export warning message.
        /// </value>
        public static string MaxDocumentExportWarningMessage => GetResource(TextResourceKeys.MaxDocumentExportWarningMessage);

        /// <summary>
        /// Gets the content viewer book reading no license message.
        /// </summary>
        /// <value>
        /// The content viewer book reading no license message.
        /// </value>
        public static string ContentViewerBookReadingNoLicenseMessage => GetResource(TextResourceKeys.ContentViewerBookReadingNoLicenseMessage);

        /// <summary>
        /// Gets the content viewer book no license header.
        /// </summary>
        /// <value>
        /// The content viewer book no license header.
        /// </value>
        public static string ContentViewerBookNoLicenseHeader => GetResource(TextResourceKeys.ContentViewerBookNoLicenseHeader);

        /// <summary>
        /// Gets the generate password button submit.
        /// </summary>
        /// <value>
        /// The generate password button submit.
        /// </value>
        public static string GeneratePasswordButtonSubmit => GetResource(TextResourceKeys.GeneratePasswordButtonSubmit);

        /// <summary>
        /// Gets the generate password submit breadcrumb.
        /// </summary>
        /// <value>
        /// The generate password submit breadcrumb.
        /// </value>
        public static string GeneratePasswordSubmitBreadcrumb => GetResource(TextResourceKeys.GeneratePasswordSubmitBreadcrumb);

        /// <summary>
        /// Gets the company's content de-active message.
        /// </summary>
        /// <value>
        /// The generate when company expire.
        /// </value>
        public static string AdminCompanyEditKnowhowStatusDeactivateMessage => GetResource(TextResourceKeys.AdminCompanyEditKnowhowStatusDeactivateMessage);

        /// <summary>
        /// Gets the company's content de-active message.
        /// </summary>
        /// <value>
        /// The generate when company de-active to active.
        /// </value>
        public static string AdminCompanyEditKnowhowStatusActiveMessage => GetResource(TextResourceKeys.AdminCompanyEditKnowhowStatusActiveMessage);

        /// <summary>
        /// Gets the content viewer book terminate header.
        /// </summary>
        /// <value>
        /// The content viewer book terminate header.
        /// </value>
        public static string ContentViewerBookTerminateHeader => GetResource(TextResourceKeys.ContentViewerBookTerminateHeader);

        /// <summary>
        /// Gets the content viewer book terminate message.
        /// </summary>
        /// <value>
        /// The content viewer book terminate message.
        /// </value>
        public static string ContentViewerBookTerminateMessage => GetResource(TextResourceKeys.ContentViewerBookTerminateMessage);

        /// <summary>
        /// Gets the solr search parse error message.
        /// </summary>
        /// <value>
        /// The solr search parse error message.
        /// </value>
        public static string SolrSearchParseErrorMessage => GetResource(TextResourceKeys.SolrSearchParseErrorMessage);

        /// <summary>
        /// Gets the content viewer book empty highlight text.
        /// </summary>
        /// <value>
        /// The content viewer book empty highlight text.
        /// </value>
        public static string ContentViewerBookEmptyHighlightText => GetResource(TextResourceKeys.ContentViewerBookEmptyHighlightText);

        /// <summary>
        /// Gets the content viewer book no previous highlight text.
        /// </summary>
        /// <value>
        /// The content viewer book no previous highlight text.
        /// </value>
        public static string ContentViewerBookNoPreviousHighlightText => GetResource(TextResourceKeys.ContentViewerBookNoPreviousHighlightText);

        /// <summary>
        /// Gets the content viewer book no next highlight text.
        /// </summary>
        /// <value>
        /// The content viewer book no next highlight text.
        /// </value>
        public static string ContentViewerBookNoNextHighlightText => GetResource(TextResourceKeys.ContentViewerBookNoNextHighlightText);

        /// <summary>
        /// Gets the content viewer book previous highlight.
        /// </summary>
        /// <value>
        /// The content viewer book previous highlight.
        /// </value>
        public static string ContentViewerBookPreviousHighlight => GetResource(TextResourceKeys.ContentViewerBookPreviousHighlight);

        /// <summary>
        /// Gets the content viewer book next highlight.
        /// </summary>
        /// <value>
        /// The content viewer book next highlight.
        /// </value>
        public static string ContentViewerBookNextHighlight => GetResource(TextResourceKeys.ContentViewerBookNextHighlight);

        /// <summary>
        /// Gets the source access change report.
        /// </summary>
        /// <value>
        /// The source access change report.
        /// </value>
        public static string SourceAccessChangeReport => GetResource(TextResourceKeys.SourceAccessChangeReport);

        /// <summary>
        /// Gets the source access change.
        /// </summary>
        /// <value>
        /// The source access change.
        /// </value>
        public static string SourceAccessChange => GetResource(TextResourceKeys.SourceAccessChange);

        /// <summary>
        /// Gets the source access change report period.
        /// </summary>
        /// <value>
        /// The source access change report period.
        /// </value>
        public static string SourceAccessChangeReportPeriod => GetResource(TextResourceKeys.SourceAccessChangeReportPeriod);

        /// <summary>
        /// Gets the source access change report date.
        /// </summary>
        /// <value>
        /// The source access change report date.
        /// </value>
        public static string SourceAccessChangeReportDate => GetResource(TextResourceKeys.SourceAccessChangeReportDate);

        /// <summary>
        /// Gets the source access change report publisher.
        /// </summary>
        /// <value>
        /// The source access change report publisher.
        /// </value>
        public static string SourceAccessChangeReportPublisher => GetResource(TextResourceKeys.SourceAccessChangeReportPublisher);

        /// <summary>
        /// Gets the source access change report title.
        /// </summary>
        /// <value>
        /// The source access change report title.
        /// </value>
        public static string SourceAccessChangeReportTitle => GetResource(TextResourceKeys.SourceAccessChangeReportTitle);

        /// <summary>
        /// Gets the type of the source access change report change.
        /// </summary>
        /// <value>
        /// The type of the source access change report change.
        /// </value>
        public static string SourceAccessChangeReportChangeType => GetResource(TextResourceKeys.SourceAccessChangeReportChangeType);

        /// <summary>
        /// Gets the government registration.
        /// </summary>
        /// <value>
        /// The government registration.
        /// </value>
        public static string GovernmentRegistration => GetResource(TextResourceKeys.GovernmentRegistration);

        /// <summary>
        /// Gets the already registered.
        /// </summary>
        /// <value>
        /// The already registered.
        /// </value>
        public static string AlreadyRegistered => GetResource(TextResourceKeys.AlreadyRegistered);

        /// <summary>
        /// Gets the enter captcha code.
        /// </summary>
        /// <value>
        /// The enter captcha code.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Captcha")]
        public static string EnterCaptchaCode => GetResource(TextResourceKeys.EnterCaptchaCode);

        /// <summary>
        /// Gets the lost password email address.
        /// </summary>
        /// <value>
        /// The lost password email address.
        /// </value>
        public static string LostPasswordEmailAddress => GetResource(TextResourceKeys.LostPasswordEmailAddress);

        /// <summary>
        /// Gets the reset password button submit.
        /// </summary>
        /// <value>
        /// The reset password button submit.
        /// </value>
        public static string ResetPasswordButtonSubmit => GetResource(TextResourceKeys.ResetPasswordButtonSubmit);

        /// <summary>
        /// Gets the go to log on.
        /// </summary>
        /// <value>
        /// The go to log on.
        /// </value>
        public static string GoToLogOn => GetResource(TextResourceKeys.GoToLogOn);

        /// <summary>
        /// Gets to home.
        /// </summary>
        /// <value>
        /// To home.
        /// </value>
        public static string ToHome => GetResource(TextResourceKeys.ToHome);

        /// <summary>
        /// Gets to login.
        /// </summary>
        /// <value>
        /// To login.
        /// </value>
        public static string ToLogOn => GetResource(TextResourceKeys.ToLogOn);

        /// <summary>
        /// Gets the name of the content viewer default bookmark.
        /// </summary>
        /// <value>
        /// The name of the content viewer default bookmark.
        /// </value>
        public static string ContentViewerDefaultBookmarkName => GetResource(TextResourceKeys.ContentViewerDefaultBookmarkName);

        /// <summary>
        /// Gets the show bookmarks.
        /// </summary>
        /// <value>
        /// The show bookmarks.
        /// </value>
        public static string ShowBookmarks => GetResource(TextResourceKeys.ShowBookmarks);

        /// <summary>
        /// Gets the bookmark header.
        /// </summary>
        /// <value>
        /// The bookmark header.
        /// </value>
        public static string BookmarkHeader => GetResource(TextResourceKeys.BookmarkHeader);

        /// <summary>
        /// Gets the bookmark not found.
        /// </summary>
        /// <value>
        /// The bookmark not found.
        /// </value>
        public static string BookmarkNotFound => GetResource(TextResourceKeys.BookmarkNotFound);

        /// <summary>
        /// Gets the bookmark add.
        /// </summary>
        /// <value>
        /// The bookmark add.
        /// </value>
        public static string BookmarkAdd => GetResource(TextResourceKeys.BookmarkAdd);

        /// <summary>
        /// Gets the bookmark edit.
        /// </summary>
        /// <value>
        /// The bookmark edit.
        /// </value>
        public static string BookmarkEdit => GetResource(TextResourceKeys.BookmarkEdit);

        /// <summary>
        /// Gets the bookmark save.
        /// </summary>
        /// <value>
        /// The bookmark save.
        /// </value>
        public static string BookmarkSave => GetResource(TextResourceKeys.BookmarkSave);

        /// <summary>
        /// Gets the name of the bookmark.
        /// </summary>
        /// <value>
        /// The name of the bookmark.
        /// </value>
        public static string BookmarkName => GetResource(TextResourceKeys.BookmarkName);

        /// <summary>
        /// Gets the bookmark message.
        /// </summary>
        /// <value>
        /// The bookmark message.
        /// </value>
        public static string BookmarkMessage => GetResource(TextResourceKeys.BookmarkMessage);

        /// <summary>
        /// Gets the content viewer bookmark.
        /// </summary>
        /// <value>
        /// The content viewer bookmark.
        /// </value>
        public static string ContentViewerBookmark => GetResource(TextResourceKeys.ContentViewerBookmark);

        /// <summary>
        /// Gets the content viewer toggle bookmark.
        /// </summary>
        /// <value>
        /// The content viewer toggle bookmark.
        /// </value>
        public static string ContentViewerToggleBookmark => GetResource(TextResourceKeys.ContentViewerToggleBookmark);

        /// <summary>
        /// Gets the remove dossier from homepage header.
        /// </summary>
        /// <value>
        /// The remove dossier from homepage header.
        /// </value>
        public static string RemoveDossierFromHomepageHeader => GetResource(TextResourceKeys.RemoveDossierFromHomepageHeader);

        /// <summary>
        /// Gets the remove custom filter from homepage header.
        /// </summary>
        /// <value>
        /// The remove custom filter from homepage header.
        /// </value>
        public static string RemoveCustomFilterFromHomepageHeader => GetResource(TextResourceKeys.RemoveCustomFilterFromHomepageHeader);

        /// <summary>
        /// Gets the remove source from homepage header.
        /// </summary>
        /// <value>
        /// The remove source from homepage header.
        /// </value>
        public static string RemoveSourceFromHomepageHeader => GetResource(TextResourceKeys.RemoveSourceFromHomepageHeader);

        /// <summary>
        /// Gets the remove.
        /// </summary>
        /// <value>
        /// The remove.
        /// </value>
        public static string Remove => GetResource(TextResourceKeys.Remove);

        /// <summary>
        /// Gets the remove from homepage tool tip.
        /// </summary>
        /// <value>
        /// The remove from homepage tool tip.
        /// </value>
        public static string RemoveFromHomepageToolTip => GetResource(TextResourceKeys.RemoveFromHomepageToolTip);

        /// <summary>
        /// Gets the website tour category general.
        /// </summary>
        /// <value>
        /// The website tour category general.
        /// </value>
        public static string WebsiteTourCategoryGeneral => GetResource(TextResourceKeys.WebsiteTourCategoryGeneral);

        /// <summary>
        /// Gets the website tour category search.
        /// </summary>
        /// <value>
        /// The website tour category search.
        /// </value>
        public static string WebsiteTourCategorySearch => GetResource(TextResourceKeys.WebsiteTourCategorySearch);

        /// <summary>
        /// Gets the website tour category dossiers.
        /// </summary>
        /// <value>
        /// The website tour category dossiers.
        /// </value>
        public static string WebsiteTourCategoryDossiers => GetResource(TextResourceKeys.WebsiteTourCategoryDossiers);

        /// <summary>
        /// Gets the website tour category alerts.
        /// </summary>
        /// <value>
        /// The website tour category alerts.
        /// </value>
        public static string WebsiteTourCategoryAlerts => GetResource(TextResourceKeys.WebsiteTourCategoryAlerts);

        /// <summary>
        /// Gets the website tour category sources.
        /// </summary>
        /// <value>
        /// The website tour category sources.
        /// </value>
        public static string WebsiteTourCategorySources => GetResource(TextResourceKeys.WebsiteTourCategorySources);

        /// <summary>
        /// Gets the website tour.
        /// </summary>
        /// <value>
        /// The website tour.
        /// </value>
        public static string WebsiteTour => GetResource(TextResourceKeys.WebsiteTour);

        /// <summary>
        /// Gets the website tour start date.
        /// </summary>
        /// <value>
        /// The website tour start date.
        /// </value>
        public static string WebsiteTourStartDate => GetResource(TextResourceKeys.WebsiteTourStartDate);

        /// <summary>
        /// Gets the website tour blank date message.
        /// </summary>
        /// <value>
        /// The website tour blank date message.
        /// </value>
        public static string WebsiteTourBlankDateMessage => GetResource(TextResourceKeys.WebsiteTourBlankDateMessage);

        /// <summary>
        /// Gets the website tour require title message.
        /// </summary>
        /// <value>
        /// The website tour require title message.
        /// </value>
        public static string WebsiteTourRequireTitleMessage => GetResource(TextResourceKeys.WebsiteTourRequireTitleMessage);

        /// <summary>
        /// Gets the main page tour step1.
        /// </summary>
        /// <value>
        /// The main page tour step1.
        /// </value>
        public static string WebsiteTourMainPageStep1 => GetResource(TextResourceKeys.WebsiteTourMainPageStep1);

        /// <summary>
        /// Gets the main page tour step2.
        /// </summary>
        /// <value>
        /// The main page tour step2.
        /// </value>
        public static string WebsiteTourMainPageStep2 => GetResource(TextResourceKeys.WebsiteTourMainPageStep2);

        /// <summary>
        /// Gets the main page tour step3.
        /// </summary>
        /// <value>
        /// The main page tour step3.
        /// </value>
        public static string WebsiteTourMainPageStep3 => GetResource(TextResourceKeys.WebsiteTourMainPageStep3);

        /// <summary>
        /// Gets the main page tour step4.
        /// </summary>
        /// <value>
        /// The main page tour step4.
        /// </value>
        public static string WebsiteTourMainPageStep4 => GetResource(TextResourceKeys.WebsiteTourMainPageStep4);

        /// <summary>
        /// Gets the main page tour step5.
        /// </summary>
        /// <value>
        /// The main page tour step5.
        /// </value>
        public static string WebsiteTourMainPageStep5 => GetResource(TextResourceKeys.WebsiteTourMainPageStep5);

        /// <summary>
        /// Gets the main page tour step6.
        /// </summary>
        /// <value>
        /// The main page tour step6.
        /// </value>
        public static string WebsiteTourMainPageStep6 => GetResource(TextResourceKeys.WebsiteTourMainPageStep6);

        /// <summary>
        /// Gets the main page tour step7.
        /// </summary>
        /// <value>
        /// The main page tour step7.
        /// </value>
        public static string WebsiteTourMainPageStep7 => GetResource(TextResourceKeys.WebsiteTourMainPageStep7);

        /// <summary>
        /// Gets the website tour main page step7 mobile.
        /// </summary>
        /// <value>
        /// The website tour main page step7 mobile.
        /// </value>
        public static string WebsiteTourMainPageStep7Mobile => GetResource(TextResourceKeys.WebsiteTourMainPageStep7Mobile);

        /// <summary>
        /// Gets the main page tour step8.
        /// </summary>
        /// <value>
        /// The main page tour step8.
        /// </value>
        public static string WebsiteTourMainPageStep8 => GetResource(TextResourceKeys.WebsiteTourMainPageStep8);

        /// <summary>
        /// Gets the main page tour step9.
        /// </summary>
        /// <value>
        /// The main page tour step9.
        /// </value>
        public static string WebsiteTourMainPageStep9 => GetResource(TextResourceKeys.WebsiteTourMainPageStep9);

        /// <summary>
        /// Gets the main page tour step10.
        /// </summary>
        /// <value>
        /// The main page tour step10.
        /// </value>
        public static string WebsiteTourMainPageStep10 => GetResource(TextResourceKeys.WebsiteTourMainPageStep10);

        /// <summary>
        /// Gets the tour label cancel.
        /// </summary>
        /// <value>
        /// The tour label cancel.
        /// </value>
        public static string TourLabelCancel => GetResource(TextResourceKeys.TourLabelCancel);

        /// <summary>
        /// Gets the tour label next.
        /// </summary>
        /// <value>
        /// The tour label next.
        /// </value>
        public static string TourLabelNext => GetResource(TextResourceKeys.TourLabelNext);

        /// <summary>
        /// Gets the tour label close tour.
        /// </summary>
        /// <value>
        /// The tour label close tour.
        /// </value>
        public static string TourLabelCloseTour => GetResource(TextResourceKeys.TourLabelCloseTour);

        /// <summary>
        /// Gets the tour label stop.
        /// </summary>
        /// <value>
        /// The tour label stop.
        /// </value>
        public static string TourLabelStop => GetResource(TextResourceKeys.TourLabelStop);

        /// <summary>
        /// Gets the tour label start.
        /// </summary>
        /// <value>
        /// The tour label start.
        /// </value>
        public static string TourLabelStart => GetResource(TextResourceKeys.TourLabelStart);

        /// <summary>
        /// Gets the tour label no.
        /// </summary>
        /// <value>
        /// The tour label no.
        /// </value>
        public static string TourLabelNo => GetResource(TextResourceKeys.TourLabelNo);

        /// <summary>
        /// Gets the tour label continue.
        /// </summary>
        /// <value>
        /// The tour label continue.
        /// </value>
        public static string TourLabelContinue => GetResource(TextResourceKeys.TourLabelContinue);

        /// <summary>
        /// Gets the tour label remind me.
        /// </summary>
        /// <value>
        /// The tour label remind me.
        /// </value>
        public static string TourLabelRemindMe => GetResource(TextResourceKeys.TourLabelRemindMe);

        /// <summary>
        /// Gets the website tour alerts step1.
        /// </summary>
        /// <value>
        /// The website tour alerts step1.
        /// </value>
        public static string WebsiteTourAlertsStep1 => GetResource(TextResourceKeys.WebsiteTourAlertsStep1);

        /// <summary>
        /// Gets the website tour alerts step2.
        /// </summary>
        /// <value>
        /// The website tour alerts step2.
        /// </value>
        public static string WebsiteTourAlertsStep2 => GetResource(TextResourceKeys.WebsiteTourAlertsStep2);

        /// <summary>
        /// Gets the website tour alerts step3.
        /// </summary>
        /// <value>
        /// The website tour alerts step3.
        /// </value>
        public static string WebsiteTourAlertsStep3 => GetResource(TextResourceKeys.WebsiteTourAlertsStep3);

        /// <summary>
        /// Gets the website tour alerts step4.
        /// </summary>
        /// <value>
        /// The website tour alerts step4.
        /// </value>
        public static string WebsiteTourAlertsStep4 => GetResource(TextResourceKeys.WebsiteTourAlertsStep4);

        /// <summary>
        /// Gets the website tour alerts step5.
        /// </summary>
        /// <value>
        /// The website tour alerts step5.
        /// </value>
        public static string WebsiteTourAlertsStep5 => GetResource(TextResourceKeys.WebsiteTourAlertsStep5);

        /// <summary>
        /// Gets the website tour alerts step6.
        /// </summary>
        /// <value>
        /// The website tour alerts step6.
        /// </value>
        public static string WebsiteTourAlertsStep6 => GetResource(TextResourceKeys.WebsiteTourAlertsStep6);

        /// <summary>
        /// Gets the website tour alerts step7.
        /// </summary>
        /// <value>
        /// The website tour alerts step7.
        /// </value>
        public static string WebsiteTourAlertsStep7 => GetResource(TextResourceKeys.WebsiteTourAlertsStep7);

        /// <summary>
        /// Gets the website tour alerts step8.
        /// </summary>
        /// <value>
        /// The website tour alerts step8.
        /// </value>
        public static string WebsiteTourAlertsStep8 => GetResource(TextResourceKeys.WebsiteTourAlertsStep8);

        /// <summary>
        /// Gets the website tour alerts step9.
        /// </summary>
        /// <value>
        /// The website tour alerts step9.
        /// </value>
        public static string WebsiteTourAlertsStep9 => GetResource(TextResourceKeys.WebsiteTourAlertsStep9);

        /// <summary>
        /// Gets the website tour alerts step10.
        /// </summary>
        /// <value>
        /// The website tour alerts step10.
        /// </value>
        public static string WebsiteTourAlertsStep10 => GetResource(TextResourceKeys.WebsiteTourAlertsStep10);

        /// <summary>
        /// Gets the website tour alerts step11.
        /// </summary>
        /// <value>
        /// The website tour alerts step11.
        /// </value>
        public static string WebsiteTourAlertsStep11 => GetResource(TextResourceKeys.WebsiteTourAlertsStep11);

        /// <summary>
        /// Gets the website tour alerts step12.
        /// </summary>
        /// <value>
        /// The website tour alerts step12.
        /// </value>
        public static string WebsiteTourAlertsStep12 => GetResource(TextResourceKeys.WebsiteTourAlertsStep12);

        /// <summary>
        /// Gets the website tour alerts step13.
        /// </summary>
        /// <value>
        /// The website tour alerts step13.
        /// </value>
        public static string WebsiteTourAlertsStep13 => GetResource(TextResourceKeys.WebsiteTourAlertsStep13);

        /// <summary>
        /// Gets the website tour alerts step14.
        /// </summary>
        /// <value>
        /// The website tour alerts step14.
        /// </value>
        public static string WebsiteTourAlertsStep14 => GetResource(TextResourceKeys.WebsiteTourAlertsStep14);

        /// <summary>
        /// Gets the website tour alerts step15.
        /// </summary>
        /// <value>
        /// The website tour alerts step15.
        /// </value>
        public static string WebsiteTourAlertsStep15 => GetResource(TextResourceKeys.WebsiteTourAlertsStep15);

        /// <summary>
        /// Gets the website tour alerts step16.
        /// </summary>
        /// <value>
        /// The website tour alerts step16.
        /// </value>
        public static string WebsiteTourAlertsStep16 => GetResource(TextResourceKeys.WebsiteTourAlertsStep16);

        /// <summary>
        /// Gets the website tour alerts step17.
        /// </summary>
        /// <value>
        /// The website tour alerts step17.
        /// </value>
        public static string WebsiteTourAlertsStep17 => GetResource(TextResourceKeys.WebsiteTourAlertsStep17);

        /// <summary>
        /// Gets the website tour alerts step18.
        /// </summary>
        /// <value>
        /// The website tour alerts step18.
        /// </value>
        public static string WebsiteTourAlertsStep18 => GetResource(TextResourceKeys.WebsiteTourAlertsStep18);

        /// <summary>
        /// Gets the website tour search step1.
        /// </summary>
        /// <value>
        /// The website tour search step1.
        /// </value>
        public static string WebsiteTourSearchStep1 => GetResource(TextResourceKeys.WebsiteTourSearchStep1);

        /// <summary>
        /// Gets the website tour search step2.
        /// </summary>
        /// <value>
        /// The website tour search step2.
        /// </value>
        public static string WebsiteTourSearchStep2 => GetResource(TextResourceKeys.WebsiteTourSearchStep2);

        /// <summary>
        /// Gets the website tour search step3.
        /// </summary>
        /// <value>
        /// The website tour search step3.
        /// </value>
        public static string WebsiteTourSearchStep3 => GetResource(TextResourceKeys.WebsiteTourSearchStep3);

        /// <summary>
        /// Gets the website tour search step4.
        /// </summary>
        /// <value>
        /// The website tour search step4.
        /// </value>
        public static string WebsiteTourSearchStep4 => GetResource(TextResourceKeys.WebsiteTourSearchStep4);

        /// <summary>
        /// Gets the website tour search step17.
        /// </summary>
        /// <value>
        /// The website tour search step17.
        /// </value>
        public static string WebsiteTourSearchStep17 => GetResource(TextResourceKeys.WebsiteTourSearchStep17);

        /// <summary>
        /// Gets the website tour search step6.
        /// </summary>
        /// <value>
        /// The website tour search step6.
        /// </value>
        public static string WebsiteTourSearchStep6 => GetResource(TextResourceKeys.WebsiteTourSearchStep6);

        /// <summary>
        /// Gets the website tour search step7.
        /// </summary>
        /// <value>
        /// The website tour search step7.
        /// </value>
        public static string WebsiteTourSearchStep7 => GetResource(TextResourceKeys.WebsiteTourSearchStep7);

        /// <summary>
        /// Gets the website tour search step8.
        /// </summary>
        /// <value>
        /// The website tour search step8.
        /// </value>
        public static string WebsiteTourSearchStep8 => GetResource(TextResourceKeys.WebsiteTourSearchStep8);

        /// <summary>
        /// Gets the website tour search step9.
        /// </summary>
        /// <value>
        /// The website tour search step9.
        /// </value>
        public static string WebsiteTourSearchStep9 => GetResource(TextResourceKeys.WebsiteTourSearchStep9);

        /// <summary>
        /// Gets the website tour search step10.
        /// </summary>
        /// <value>
        /// The website tour search step10.
        /// </value>
        public static string WebsiteTourSearchStep10 => GetResource(TextResourceKeys.WebsiteTourSearchStep10);

        /// <summary>
        /// Gets the website tour search step11.
        /// </summary>
        /// <value>
        /// The website tour search step11.
        /// </value>
        public static string WebsiteTourSearchStep11 => GetResource(TextResourceKeys.WebsiteTourSearchStep11);

        /// <summary>
        /// Gets the website tour search step12.
        /// </summary>
        /// <value>
        /// The website tour search step12.
        /// </value>
        public static string WebsiteTourSearchStep12 => GetResource(TextResourceKeys.WebsiteTourSearchStep12);

        /// <summary>
        /// Gets the website tour search step13.
        /// </summary>
        /// <value>
        /// The website tour search step13.
        /// </value>
        public static string WebsiteTourSearchStep13 => GetResource(TextResourceKeys.WebsiteTourSearchStep13);

        /// <summary>
        /// Gets the website tour search step14.
        /// </summary>
        /// <value>
        /// The website tour search step14.
        /// </value>
        public static string WebsiteTourSearchStep14 => GetResource(TextResourceKeys.WebsiteTourSearchStep14);

        /// <summary>
        /// Gets the website tour search step15.
        /// </summary>
        /// <value>
        /// The website tour search step15.
        /// </value>
        public static string WebsiteTourSearchStep15 => GetResource(TextResourceKeys.WebsiteTourSearchStep15);

        /// <summary>
        /// Gets the website tour search step16.
        /// </summary>
        /// <value>
        /// The website tour search step16.
        /// </value>
        public static string WebsiteTourSearchStep16 => GetResource(TextResourceKeys.WebsiteTourSearchStep16);

        /// <summary>
        /// Gets the website tour tours overview step1.
        /// </summary>
        /// <value>
        /// The website tour tours overview step1.
        /// </value>
        public static string WebsiteTourToursOverviewStep1 => GetResource(TextResourceKeys.WebsiteTourToursOverviewStep1);

        /// <summary>
        /// Gets the website tour tours overview step2.
        /// </summary>
        /// <value>
        /// The website tour tours overview step2.
        /// </value>
        public static string WebsiteTourToursOverviewStep2 => GetResource(TextResourceKeys.WebsiteTourToursOverviewStep2);

        /// <summary>
        /// Gets the website tour tours overview step2 mobile.
        /// </summary>
        /// <value>
        /// The website tour tours overview step2 mobile.
        /// </value>
        public static string WebsiteTourToursOverviewStep2Mobile => GetResource(TextResourceKeys.WebsiteTourToursOverviewStep2Mobile);

        /// <summary>
        /// Gets the website tour tours overview step3.
        /// </summary>
        /// <value>
        /// The website tour tours overview step3.
        /// </value>
        public static string WebsiteTourToursOverviewStep3 => GetResource(TextResourceKeys.WebsiteTourToursOverviewStep3);

        /// <summary>
        /// Gets the website tour tours overview step4.
        /// </summary>
        /// <value>
        /// The website tour tours overview step4.
        /// </value>
        public static string WebsiteTourToursOverviewStep4 => GetResource(TextResourceKeys.WebsiteTourToursOverviewStep4);

        /// <summary>
        /// Gets the website tour dossiers step1.
        /// </summary>
        /// <value>
        /// The website tour dossiers step1.
        /// </value>
        public static string WebsiteTourDossiersStep1 => GetResource(TextResourceKeys.WebsiteTourDossiersStep1);

        /// <summary>
        /// Gets the website tour dossiers step2.
        /// </summary>
        /// <value>
        /// The website tour dossiers step2.
        /// </value>
        public static string WebsiteTourDossiersStep2 => GetResource(TextResourceKeys.WebsiteTourDossiersStep2);

        /// <summary>
        /// Gets the website tour dossiers step3.
        /// </summary>
        /// <value>
        /// The website tour dossiers step3.
        /// </value>
        public static string WebsiteTourDossiersStep3 => GetResource(TextResourceKeys.WebsiteTourDossiersStep3);

        /// <summary>
        /// Gets the website tour dossiers step4.
        /// </summary>
        /// <value>
        /// The website tour dossiers step4.
        /// </value>
        public static string WebsiteTourDossiersStep4 => GetResource(TextResourceKeys.WebsiteTourDossiersStep4);

        /// <summary>
        /// Gets the website tour dossiers step5.
        /// </summary>
        /// <value>
        /// The website tour dossiers step5.
        /// </value>
        public static string WebsiteTourDossiersStep5 => GetResource(TextResourceKeys.WebsiteTourDossiersStep5);

        /// <summary>
        /// Gets the website tour dossiers step6.
        /// </summary>
        /// <value>
        /// The website tour dossiers step6.
        /// </value>
        public static string WebsiteTourDossiersStep6 => GetResource(TextResourceKeys.WebsiteTourDossiersStep6);

        /// <summary>
        /// Gets the website tour dossiers step7.
        /// </summary>
        /// <value>
        /// The website tour dossiers step7.
        /// </value>
        public static string WebsiteTourDossiersStep7 => GetResource(TextResourceKeys.WebsiteTourDossiersStep7);

        /// <summary>
        /// Gets the website tour dossiers step8.
        /// </summary>
        /// <value>
        /// The website tour dossiers step8.
        /// </value>
        public static string WebsiteTourDossiersStep8 => GetResource(TextResourceKeys.WebsiteTourDossiersStep8);

        /// <summary>
        /// Gets the website tour personal homepage step1.
        /// </summary>
        /// <value>
        /// The website tour personal homepage step1.
        /// </value>

        public static string WebsiteTourPersonalHomepageStep1 => GetResource(TextResourceKeys.WebsiteTourPersonalHomepageStep1);

        /// <summary>
        /// Gets the website tour personal homepage step2.
        /// </summary>
        /// <value>
        /// The website tour personal homepage step2.
        /// </value>
        public static string WebsiteTourPersonalHomepageStep2 => GetResource(TextResourceKeys.WebsiteTourPersonalHomepageStep2);

        /// <summary>
        /// Gets the website tour personal homepage step3.
        /// </summary>
        /// <value>
        /// The website tour personal homepage step3.
        /// </value>
        public static string WebsiteTourPersonalHomepageStep3 => GetResource(TextResourceKeys.WebsiteTourPersonalHomepageStep3);

        /// <summary>
        /// Gets the website tour personal homepage step4.
        /// </summary>
        /// <value>
        /// The website tour personal homepage step4.
        /// </value>
        public static string WebsiteTourPersonalHomepageStep4 => GetResource(TextResourceKeys.WebsiteTourPersonalHomepageStep4);

        /// <summary>
        /// Gets the website tour personal homepage step5.
        /// </summary>
        /// <value>
        /// The website tour personal homepage step5.
        /// </value>
        public static string WebsiteTourPersonalHomepageStep5 => GetResource(TextResourceKeys.WebsiteTourPersonalHomepageStep5);

        /// <summary>
        /// Gets the website tour personal homepage step6.
        /// </summary>
        /// <value>
        /// The website tour personal homepage step6.
        /// </value>
        public static string WebsiteTourPersonalHomepageStep6 => GetResource(TextResourceKeys.WebsiteTourPersonalHomepageStep6);

        /// <summary>
        /// Gets the website tour personal homepage step7.
        /// </summary>
        /// <value>
        /// The website tour personal homepage step7.
        /// </value>
        public static string WebsiteTourPersonalHomepageStep7 => GetResource(TextResourceKeys.WebsiteTourPersonalHomepageStep7);

        /// <summary>
        /// Gets the website tour personal homepage step8.
        /// </summary>
        /// <value>
        /// The website tour personal homepage step8.
        /// </value>
        public static string WebsiteTourPersonalHomepageStep8 => GetResource(TextResourceKeys.WebsiteTourPersonalHomepageStep8);

        /// <summary>
        /// Gets the website tour personal homepage step9.
        /// </summary>
        /// <value>
        /// The website tour personal homepage step9.
        /// </value>
        public static string WebsiteTourPersonalHomepageStep9 => GetResource(TextResourceKeys.WebsiteTourPersonalHomepageStep9);

        /// <summary>
        /// Gets the website tour personal homepage step10.
        /// </summary>
        /// <value>
        /// The website tour personal homepage step10.
        /// </value>
        public static string WebsiteTourPersonalHomepageStep10 => GetResource(TextResourceKeys.WebsiteTourPersonalHomepageStep10);

        /// <summary>
        /// Gets the website tour personal homepage step11.
        /// </summary>
        /// <value>
        /// The website tour personal homepage step11.
        /// </value>
        public static string WebsiteTourPersonalHomepageStep11 => GetResource(TextResourceKeys.WebsiteTourPersonalHomepageStep11);

        /// <summary>
        /// Gets the website tour personal homepage step12.
        /// </summary>
        /// <value>
        /// The website tour personal homepage step12.
        /// </value>
        public static string WebsiteTourPersonalHomepageStep12 => GetResource(TextResourceKeys.WebsiteTourPersonalHomepageStep12);

        /// <summary>
        /// Gets the website tour personal homepage step13.
        /// </summary>
        /// <value>
        /// The website tour personal homepage step13.
        /// </value>
        public static string WebsiteTourPersonalHomepageStep13 => GetResource(TextResourceKeys.WebsiteTourPersonalHomepageStep13);

        /// <summary>
        /// Gets the website tour personal homepage step14.
        /// </summary>
        /// <value>
        /// The website tour personal homepage step14.
        /// </value>
        public static string WebsiteTourPersonalHomepageStep14 => GetResource(TextResourceKeys.WebsiteTourPersonalHomepageStep14);

        /// <summary>
        /// Gets the website tour personal homepage step15.
        /// </summary>
        /// <value>
        /// The website tour personal homepage step15.
        /// </value>
        public static string WebsiteTourPersonalHomepageStep15 => GetResource(TextResourceKeys.WebsiteTourPersonalHomepageStep15);

        /// <summary>
        /// Gets the website tour personal homepage step16.
        /// </summary>
        /// <value>
        /// The website tour personal homepage step16.
        /// </value>
        public static string WebsiteTourPersonalHomepageStep16 => GetResource(TextResourceKeys.WebsiteTourPersonalHomepageStep16);

        /// <summary>
        /// Gets the website tour source step1.
        /// </summary>
        /// <value>
        /// The website tour source step1.
        /// </value>
        public static string WebsiteTourSourceStep1 => GetResource(TextResourceKeys.WebsiteTourSourceStep1);

        /// <summary>
        /// Gets the website tour source step2.
        /// </summary>
        /// <value>
        /// The website tour source step2.
        /// </value>
        public static string WebsiteTourSourceStep2 => GetResource(TextResourceKeys.WebsiteTourSourceStep2);

        /// <summary>
        /// Gets the website tour source step3.
        /// </summary>
        /// <value>
        /// The website tour source step3.
        /// </value>
        public static string WebsiteTourSourceStep3 => GetResource(TextResourceKeys.WebsiteTourSourceStep3);

        /// <summary>
        /// Gets the website tour source step4.
        /// </summary>
        /// <value>
        /// The website tour source step4.
        /// </value>
        public static string WebsiteTourSourceStep4 => GetResource(TextResourceKeys.WebsiteTourSourceStep4);

        /// <summary>
        /// Gets the website tour source step5.
        /// </summary>
        /// <value>
        /// The website tour source step5.
        /// </value>
        public static string WebsiteTourSourceStep5 => GetResource(TextResourceKeys.WebsiteTourSourceStep5);

        /// <summary>
        /// Gets the website tour source step6.
        /// </summary>
        /// <value>
        /// The website tour source step6.
        /// </value>
        public static string WebsiteTourSourceStep6 => GetResource(TextResourceKeys.WebsiteTourSourceStep6);

        /// <summary>
        /// Gets the website tour source step7.
        /// </summary>
        /// <value>
        /// The website tour source step7.
        /// </value>
        public static string WebsiteTourSourceStep7 => GetResource(TextResourceKeys.WebsiteTourSourceStep7);

        /// <summary>
        /// Gets the website tour source step8.
        /// </summary>
        /// <value>
        /// The website tour source step8.
        /// </value>
        public static string WebsiteTourSourceStep8 => GetResource(TextResourceKeys.WebsiteTourSourceStep8);

        /// <summary>
        /// Gets the website tour source step9.
        /// </summary>
        /// <value>
        /// The website tour source step9.
        /// </value>
        public static string WebsiteTourSourceStep9 => GetResource(TextResourceKeys.WebsiteTourSourceStep9);

        /// <summary>
        /// Gets the website tour source step10.
        /// </summary>
        /// <value>
        /// The website tour source step10.
        /// </value>
        public static string WebsiteTourSourceStep10 => GetResource(TextResourceKeys.WebsiteTourSourceStep10);

        /// <summary>
        /// Gets the website tour source step11.
        /// </summary>
        /// <value>
        /// The website tour source step11.
        /// </value>
        public static string WebsiteTourSourceStep11 => GetResource(TextResourceKeys.WebsiteTourSourceStep11);

        /// <summary>
        /// Gets the website tour source step12.
        /// </summary>
        /// <value>
        /// The website tour source step12.
        /// </value>
        public static string WebsiteTourSourceStep12 => GetResource(TextResourceKeys.WebsiteTourSourceStep12);

        /// <summary>
        /// Gets the website tour source step13.
        /// </summary>
        /// <value>
        /// The website tour source step13.
        /// </value>
        public static string WebsiteTourSourceStep13 => GetResource(TextResourceKeys.WebsiteTourSourceStep13);

        /// <summary>
        /// Gets the website tour sorting.
        /// </summary>
        /// <value>
        /// The website tour sorting.
        /// </value>
        public static string WebsiteTourSorting => GetResource(TextResourceKeys.WebsiteTourSorting);

        /// <summary>
        /// Gets the website tour sorting message.
        /// </summary>
        /// <value>
        /// The website tour sorting message.
        /// </value>
        public static string WebsiteTourSortingMessage => GetResource(TextResourceKeys.WebsiteTourSortingMessage);

        /// <summary>
        /// Gets the website tour advanced search step1.
        /// </summary>
        /// <value>
        /// The website tour advanced search step1.
        /// </value>
        public static string WebsiteTourAdvancedSearchStep1 => GetResource(TextResourceKeys.WebsiteTourAdvancedSearchStep1);

        /// <summary>
        /// Gets the website tour advanced search step2.
        /// </summary>
        /// <value>
        /// The website tour advanced search step2.
        /// </value>
        public static string WebsiteTourAdvancedSearchStep2 => GetResource(TextResourceKeys.WebsiteTourAdvancedSearchStep2);

        /// <summary>
        /// Gets the website tour advanced search step3.
        /// </summary>
        /// <value>
        /// The website tour advanced search step3.
        /// </value>
        public static string WebsiteTourAdvancedSearchStep3 => GetResource(TextResourceKeys.WebsiteTourAdvancedSearchStep3);

        /// <summary>
        /// Gets the website tour advanced search step4.
        /// </summary>
        /// <value>
        /// The website tour advanced search step4.
        /// </value>
        public static string WebsiteTourAdvancedSearchStep4 => GetResource(TextResourceKeys.WebsiteTourAdvancedSearchStep4);

        /// <summary>
        /// Gets the website tour advanced search step5.
        /// </summary>
        /// <value>
        /// The website tour advanced search step5.
        /// </value>
        public static string WebsiteTourAdvancedSearchStep5 => GetResource(TextResourceKeys.WebsiteTourAdvancedSearchStep5);

        /// <summary>
        /// Gets the website tour advanced search step6.
        /// </summary>
        /// <value>
        /// The website tour advanced search step6.
        /// </value>
        public static string WebsiteTourAdvancedSearchStep6 => GetResource(TextResourceKeys.WebsiteTourAdvancedSearchStep6);

        /// <summary>
        /// Gets the website tour advanced search step7.
        /// </summary>
        /// <value>
        /// The website tour advanced search step7.
        /// </value>
        public static string WebsiteTourAdvancedSearchStep7 => GetResource(TextResourceKeys.WebsiteTourAdvancedSearchStep7);

        /// <summary>
        /// Gets the website tour advanced search step8.
        /// </summary>
        /// <value>
        /// The website tour advanced search step8.
        /// </value>
        public static string WebsiteTourAdvancedSearchStep8 => GetResource(TextResourceKeys.WebsiteTourAdvancedSearchStep8);

        /// <summary>
        /// Gets the website tour advanced search step9.
        /// </summary>
        /// <value>
        /// The website tour advanced search step9.
        /// </value>
        public static string WebsiteTourAdvancedSearchStep9 => GetResource(TextResourceKeys.WebsiteTourAdvancedSearchStep9);

        /// <summary>
        /// Gets the website tour advanced search step10.
        /// </summary>
        /// <value>
        /// The website tour advanced search step10.
        /// </value>
        public static string WebsiteTourAdvancedSearchStep10 => GetResource(TextResourceKeys.WebsiteTourAdvancedSearchStep10);

        /// <summary>
        /// Gets the website tour advanced search step11.
        /// </summary>
        /// <value>
        /// The website tour advanced search step11.
        /// </value>
        public static string WebsiteTourAdvancedSearchStep11 => GetResource(TextResourceKeys.WebsiteTourAdvancedSearchStep11);

        /// <summary>
        /// Gets the website tour advanced search step12.
        /// </summary>
        /// <value>
        /// The website tour advanced search step12.
        /// </value>
        public static string WebsiteTourAdvancedSearchStep12 => GetResource(TextResourceKeys.WebsiteTourAdvancedSearchStep12);

        /// <summary>
        /// Gets the website tour advanced search step13.
        /// </summary>
        /// <value>
        /// The website tour advanced search step13.
        /// </value>
        public static string WebsiteTourAdvancedSearchStep13 => GetResource(TextResourceKeys.WebsiteTourAdvancedSearchStep13);

        /// <summary>
        /// Gets the website tour advanced search step14.
        /// </summary>
        /// <value>
        /// The website tour advanced search step14.
        /// </value>
        public static string WebsiteTourAdvancedSearchStep14 => GetResource(TextResourceKeys.WebsiteTourAdvancedSearchStep14);

        /// <summary>
        /// Gets the website tour advanced search step15.
        /// </summary>
        /// <value>
        /// The website tour advanced search step15.
        /// </value>
        public static string WebsiteTourAdvancedSearchStep15 => GetResource(TextResourceKeys.WebsiteTourAdvancedSearchStep15);

        /// <summary>
        /// Gets the website tour advanced search step16.
        /// </summary>
        /// <value>
        /// The website tour advanced search step16.
        /// </value>
        public static string WebsiteTourAdvancedSearchStep16 => GetResource(TextResourceKeys.WebsiteTourAdvancedSearchStep16);

        /// <summary>
        /// Gets the website tour advanced search step17.
        /// </summary>
        /// <value>
        /// The website tour advanced search step17.
        /// </value>
        public static string WebsiteTourAdvancedSearchStep17 => GetResource(TextResourceKeys.WebsiteTourAdvancedSearchStep17);

        /// <summary>
        /// Gets the search number.
        /// </summary>
        /// <value>
        /// The search number.
        /// </value>
        public static string SearchNumbers => GetResource(TextResourceKeys.SearchNumbers);

        /// <summary>
        /// Gets the website tour newsletters step1.
        /// </summary>
        /// <value>
        /// The website tour newsletters step1.
        /// </value>
        public static string WebsiteTourNewslettersStep1 => GetResource(TextResourceKeys.WebsiteTourNewslettersStep1);

        /// <summary>
        /// Gets the website tour newsletters step2.
        /// </summary>
        /// <value>
        /// The website tour newsletters step2.
        /// </value>
        public static string WebsiteTourNewslettersStep2 => GetResource(TextResourceKeys.WebsiteTourNewslettersStep2);

        /// <summary>
        /// Gets the website tour newsletters step3.
        /// </summary>
        /// <value>
        /// The website tour newsletters step3.
        /// </value>
        public static string WebsiteTourNewslettersStep3 => GetResource(TextResourceKeys.WebsiteTourNewslettersStep3);

        /// <summary>
        /// Gets the website tour newsletters step4.
        /// </summary>
        /// <value>
        /// The website tour newsletters step4.
        /// </value>
        public static string WebsiteTourNewslettersStep4 => GetResource(TextResourceKeys.WebsiteTourNewslettersStep4);

        /// <summary>
        /// Gets the website tour newsletters step5.
        /// </summary>
        /// <value>
        /// The website tour newsletters step5.
        /// </value>
        public static string WebsiteTourNewslettersStep5 => GetResource(TextResourceKeys.WebsiteTourNewslettersStep5);

        /// <summary>
        /// Gets the website tour newsletters step6.
        /// </summary>
        /// <value>
        /// The website tour newsletters step6.
        /// </value>
        public static string WebsiteTourNewslettersStep6 => GetResource(TextResourceKeys.WebsiteTourNewslettersStep6);

        /// <summary>
        /// Gets the website tour newsletters step7.
        /// </summary>
        /// <value>
        /// The website tour newsletters step7.
        /// </value>
        public static string WebsiteTourNewslettersStep7 => GetResource(TextResourceKeys.WebsiteTourNewslettersStep7);

        /// <summary>
        /// Gets the website tour newsletters step8.
        /// </summary>
        /// <value>
        /// The website tour newsletters step8.
        /// </value>
        public static string WebsiteTourNewslettersStep8 => GetResource(TextResourceKeys.WebsiteTourNewslettersStep8);

        /// <summary>
        /// Gets the website tour newsletters step9.
        /// </summary>
        /// <value>
        /// The website tour newsletters step9.
        /// </value>
        public static string WebsiteTourNewslettersStep9 => GetResource(TextResourceKeys.WebsiteTourNewslettersStep9);

        /// <summary>
        /// Gets the website tour newsletters step10.
        /// </summary>
        /// <value>
        /// The website tour newsletters step10.
        /// </value>
        public static string WebsiteTourNewslettersStep10 => GetResource(TextResourceKeys.WebsiteTourNewslettersStep10);

        /// <summary>
        /// Gets the website tour newsletters step11.
        /// </summary>
        /// <value>
        /// The website tour newsletters step11.
        /// </value>
        public static string WebsiteTourNewslettersStep11 => GetResource(TextResourceKeys.WebsiteTourNewslettersStep11);

        /// <summary>
        /// Gets the website tour newsletters step12.
        /// </summary>
        /// <value>
        /// The website tour newsletters step12.
        /// </value>
        public static string WebsiteTourNewslettersStep12 => GetResource(TextResourceKeys.WebsiteTourNewslettersStep12);

        /// <summary>
        /// Gets the website tour newsletters step13.
        /// </summary>
        /// <value>
        /// The website tour newsletters step13.
        /// </value>
        public static string WebsiteTourNewslettersStep13 => GetResource(TextResourceKeys.WebsiteTourNewslettersStep13);

        /// <summary>
        /// Gets the website tour newsletters step14.
        /// </summary>
        /// <value>
        /// The website tour newsletters step14.
        /// </value>
        public static string WebsiteTourNewslettersStep14 => GetResource(TextResourceKeys.WebsiteTourNewslettersStep14);

        /// <summary>
        /// Gets the website tour newsletters step15.
        /// </summary>
        /// <value>
        /// The website tour newsletters step15.
        /// </value>
        public static string WebsiteTourNewslettersStep15 => GetResource(TextResourceKeys.WebsiteTourNewslettersStep15);

        /// <summary>
        /// Gets the website tour newsletters step16.
        /// </summary>
        /// <value>
        /// The website tour newsletters step16.
        /// </value>
        public static string WebsiteTourNewslettersStep16 => GetResource(TextResourceKeys.WebsiteTourNewslettersStep16);

        /// <summary>
        /// Gets the website tour newsletters step17.
        /// </summary>
        /// <value>
        /// The website tour newsletters step17.
        /// </value>
        public static string WebsiteTourNewslettersStep17 => GetResource(TextResourceKeys.WebsiteTourNewslettersStep17);

        /// <summary>
        /// Gets the website tour newsletters step18.
        /// </summary>
        /// <value>
        /// The website tour newsletters step18.
        /// </value>
        public static string WebsiteTourNewslettersStep18 => GetResource(TextResourceKeys.WebsiteTourNewslettersStep18);

        /// <summary>
        /// Gets the website tour newsletters step19.
        /// </summary>
        /// <value>
        /// The website tour newsletters step19.
        /// </value>
        public static string WebsiteTourNewslettersStep19 => GetResource(TextResourceKeys.WebsiteTourNewslettersStep19);

        /// <summary>
        /// Gets the website tour newsletters step20.
        /// </summary>
        /// <value>
        /// The website tour newsletters step20.
        /// </value>
        public static string WebsiteTourNewslettersStep20 => GetResource(TextResourceKeys.WebsiteTourNewslettersStep20);

        /// <summary>
        /// Gets the website tour newsletters step21.
        /// </summary>
        /// <value>
        /// The website tour newsletters step21.
        /// </value>
        public static string WebsiteTourNewslettersStep21 => GetResource(TextResourceKeys.WebsiteTourNewslettersStep21);

        /// <summary>
        /// Gets the website tour newsletters step22.
        /// </summary>
        /// <value>
        /// The website tour newsletters step22.
        /// </value>
        public static string WebsiteTourNewslettersStep22 => GetResource(TextResourceKeys.WebsiteTourNewslettersStep22);

        /// <summary>
        /// Gets the website tour newsletters step23.
        /// </summary>
        /// <value>
        /// The website tour newsletters step23.
        /// </value>
        public static string WebsiteTourNewslettersStep23 => GetResource(TextResourceKeys.WebsiteTourNewslettersStep23);

        /// <summary>
        /// Gets the website tour newsletters step24.
        /// </summary>
        /// <value>
        /// The website tour newsletters step24.
        /// </value>
        public static string WebsiteTourNewslettersStep24 => GetResource(TextResourceKeys.WebsiteTourNewslettersStep24);

        /// <summary>
        /// Gets the website tour newsletters step25.
        /// </summary>
        /// <value>
        /// The website tour newsletters step25.
        /// </value>
        public static string WebsiteTourNewslettersStep25 => GetResource(TextResourceKeys.WebsiteTourNewslettersStep25);

        /// <summary>
        /// Gets the website tour newsletters step26.
        /// </summary>
        /// <value>
        /// The website tour newsletters step26.
        /// </value>
        public static string WebsiteTourNewslettersStep26 => GetResource(TextResourceKeys.WebsiteTourNewslettersStep26);

        /// <summary>
        /// Gets the website tour newsletters step27.
        /// </summary>
        /// <value>
        /// The website tour newsletters step27.
        /// </value>
        public static string WebsiteTourNewslettersStep27 => GetResource(TextResourceKeys.WebsiteTourNewslettersStep27);

        /// <summary>
        /// Gets the website tour newsletters step28.
        /// </summary>
        /// <value>
        /// The website tour newsletters step28.
        /// </value>
        public static string WebsiteTourNewslettersStep28 => GetResource(TextResourceKeys.WebsiteTourNewslettersStep28);

        #endregion
    }
}