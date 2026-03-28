using LI.Resources.Localization;
using System.Diagnostics.CodeAnalysis;

namespace LI.Web.Core.Resources
{
    public static partial class TextResources
    {
        #region Properties

        /// <summary>
        /// Gets the access denied.
        /// </summary>
        /// <value>
        /// The access denied.
        /// </value>
        public static string AccessDenied => GetResource(TextResourceKeys.AccessDenied);

        /// <summary>
        /// Gets the home sso invalid employee error detail main.
        /// </summary>
        /// <value>
        /// The home sso invalid employee error detail main.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        public static string HomeSsoInvalidEmployeeErrorMain => GetResource(TextResourceKeys.HomeSsoInvalidEmployeeErrorMain);

        /// <summary>
        /// Gets the home sso invalid employee error detail sub.
        /// </summary>
        /// <value>
        /// The home sso invalid employee error detail sub.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        public static string HomeSsoInvalidEmployeeErrorSub => GetResource(TextResourceKeys.HomeSsoInvalidEmployeeErrorSub);

        /// <summary>
        /// Gets the home account deactivated.
        /// </summary>
        /// <value>
        /// The home account deactivated.
        /// </value>
        public static string HomeAccountDeactivated => GetResource(TextResourceKeys.HomeAccountDeactivated);

        /// <summary>
        /// Gets the sso account validation warning.
        /// </summary>
        /// <value>
        /// The sso account validation warning.
        /// </value>
        public static string SsoAccountValidationWarning => GetResource(TextResourceKeys.SsoAccountValidationWarning);

        /// <summary>
        /// Gets the sso account validation required message.
        /// </summary>
        /// <value>
        /// The sso account validation required message.
        /// </value>
        public static string SsoAccountValidationRequiredMessage => GetResource(TextResourceKeys.SsoAccountValidationRequiredMessage);

        /// <summary>
        /// Gets the sso account validation required sub message.
        /// </summary>
        /// <value>
        /// The sso account validation required sub message.
        /// </value>
        public static string SsoAccountValidationRequiredSubMessage => GetResource(TextResourceKeys.SsoAccountValidationRequiredSubMessage);

        /// <summary>
        /// Gets the home browser compatibility warning message.
        /// </summary>
        /// <value>
        /// The home browser compatibility warning message.
        /// </value>
        public static string HomeBrowserCompatibilityWarningMessage => GetResource(TextResourceKeys.HomeBrowserCompatibilityWarningMessage);

        /// <summary>
        /// Gets the sso account validation mail sent.
        /// </summary>
        /// <value>
        /// The sso account validation mail sent.
        /// </value>
        public static string SsoAccountValidationMailSent => GetResource(TextResourceKeys.SsoAccountValidationMailSent);

        /// <summary>
        /// Gets the homepage maximum limit for dossier reached message.
        /// </summary>
        /// <value>
        /// The homepage maximum limit for dossier reached message.
        /// </value>
        public static string HomepageMaximumLimitForDossierReachedMessage => GetResource(TextResourceKeys.HomepageMaximumLimitForDossierReachedMessage);

        /// <summary>
        /// Gets the personal homepage maximum limit for awareness reached message.
        /// </summary>
        /// <value>
        /// The personal homepage maximum limit for awareness reached message.
        /// </value>
        public static string PersonalHomepageMaximumLimitForAwarenessReachedMessage => GetResource(TextResourceKeys.PersonalHomepageMaximumLimitForAwarenessReachedMessage);

        /// <summary>
        /// Gets the homepage no dossier found message.
        /// </summary>
        /// <value>
        /// The homepage no dossier found message.
        /// </value>
        public static string HomepageNoDossierFoundMessage => GetResource(TextResourceKeys.HomepageNoDossierFoundMessage);

        /// <summary>
        /// Gets the homepage no alert found message.
        /// </summary>
        /// <value>
        /// The homepage no alert found message.
        /// </value>
        public static string HomepageNoAlertFoundMessage => GetResource(TextResourceKeys.HomepageNoAlertFoundMessage);

        /// <summary>
        /// Gets the homepage maximum limit for pinned dossier reached message.
        /// </summary>
        /// <value>
        /// The homepage maximum limit for pinned dossier reached message.
        /// </value>
        public static string HomepageMaximumLimitForPinnedDossierReachedMessage => GetResource(TextResourceKeys.HomepageMaximumLimitForPinnedDossierReachedMessage);

        /// <summary>
        /// Gets the homepage maximum limit for pinned awareness reached message.
        /// </summary>
        /// <value>
        /// The homepage maximum limit for pinned awareness reached message.
        /// </value>
        public static string HomepageMaximumLimitForPinnedAwarenessReachedMessage => GetResource(TextResourceKeys.HomepageMaximumLimitForPinnedAwarenessReachedMessage);

        /// <summary>
        /// Gets the homepage maximum limit for pinned source reached message.
        /// </summary>
        /// <value>
        /// The homepage maximum limit for pinned source reached message.
        /// </value>
        public static string HomepageMaximumLimitForPinnedSourceReachedMessage => GetResource(TextResourceKeys.HomepageMaximumLimitForPinnedSourceReachedMessage);

        /// <summary>
        /// Gets the homepage pinned successfully added message.
        /// </summary>
        /// <value>
        /// The homepage pinned successfully added message.
        /// </value>
        public static string HomepagePinnedSuccessfullyAddedMessage => GetResource(TextResourceKeys.HomepagePinnedSuccessfullyAddedMessage);

        /// <summary>
        /// Gets the homepage unpinned successfully added message.
        /// </summary>
        /// <value>
        /// The homepage unpinned successfully added message.
        /// </value>
        public static string HomepageUnpinnedSuccessfullyAddedMessage => GetResource(TextResourceKeys.HomepageUnpinnedSuccessfullyAddedMessage);

        /// <summary>
        /// Gets the homepage maximum limit for source reached message.
        /// </summary>
        /// <value>
        /// The homepage maximum limit for source reached message.
        /// </value>
        public static string HomepageMaximumLimitForSourceReachedMessage => GetResource(TextResourceKeys.HomepageMaximumLimitForSourceReachedMessage);

        /// <summary>
        /// Gets the homepage maximum limit reached message.
        /// </summary>
        /// <value>
        /// The homepage maximum limit reached message.
        /// </value>
        public static string HomepageMaximumLimitReachedMessage => GetResource(TextResourceKeys.HomepageMaximumLimitReachedMessage);

        /// <summary>
        /// Gets the homepage maximum limit reached sub message.
        /// </summary>
        /// <value>
        /// The homepage maximum limit reached sub message.
        /// </value>
        public static string HomepageMaximumLimitReachedSubMessage => GetResource(TextResourceKeys.HomepageMaximumLimitReachedSubMessage);

        /// <summary>
        /// Gets the homepage maximum pinned limit reached sub message.
        /// </summary>
        /// <value>
        /// The homepage maximum pinned limit reached sub message.
        /// </value>
        public static string HomepageMaximumPinnedLimitReachedSubMessage => GetResource(TextResourceKeys.HomepageMaximumPinnedLimitReachedSubMessage);

        /// <summary>
        /// Gets the homepage source already added message.
        /// </summary>
        /// <value>
        /// The homepage source already added message.
        /// </value>
        public static string HomepageSourceAlreadyAddedMessage => GetResource(TextResourceKeys.HomepageSourceAlreadyAddedMessage);

        /// <summary>
        /// Gets the homepage no source found message.
        /// </summary>
        /// <value>
        /// The homepage no source found message.
        /// </value>
        public static string HomepageNoSourceFoundMessage => GetResource(TextResourceKeys.HomepageNoSourceFoundMessage);

        /// <summary>
        /// Gets the homepage source success message.
        /// </summary>
        /// <value>
        /// The homepage source success message.
        /// </value>
        public static string HomepageSourceSuccessMessage => GetResource(TextResourceKeys.HomepageSourceSuccessMessage);

        /// <summary>
        /// Gets the homepage template apply template success message.
        /// </summary>
        /// <value>
        /// The homepage template apply template success message.
        /// </value>
        public static string HomepageTemplateApplyTemplateSuccessMessage => GetResource(TextResourceKeys.HomepageTemplateApplyTemplateSuccessMessage);

        /// <summary>
        /// Gets the homepage template dossier already added.
        /// </summary>
        /// <value>
        /// The homepage template dossier already added.
        /// </value>
        public static string HomepageTemplateDossierAlreadyAdded => GetResource(TextResourceKeys.HomepageTemplateDossierAlreadyAdded);

        /// <summary>
        /// Gets the homepage template no template found.
        /// </summary>
        /// <value>
        /// The homepage template no template found.
        /// </value>
        public static string HomepageTemplateNoTemplateFound => GetResource(TextResourceKeys.HomepageTemplateNoTemplateFound);

        /// <summary>
        /// Gets the homepage template template name already exist.
        /// </summary>
        /// <value>
        /// The homepage template template name already exist.
        /// </value>
        public static string HomepageTemplateTemplateNameAlreadyExist => GetResource(TextResourceKeys.HomepageTemplateTemplateNameAlreadyExist);

        /// <summary>
        /// Gets the homepage template template already applied.
        /// </summary>
        /// <value>
        /// The homepage template template already applied.
        /// </value>
        public static string HomepageTemplateTemplateAlreadyApplied => GetResource(TextResourceKeys.HomepageTemplateTemplateAlreadyApplied);

        /// <summary>
        /// Gets the homepage template company template already exist.
        /// </summary>
        /// <value>
        /// The homepage template company template already exist.
        /// </value>
        public static string HomepageTemplateCompanyTemplateAlreadyExist => GetResource(TextResourceKeys.HomepageTemplateCompanyTemplateAlreadyExist);

        /// <summary>
        /// Gets the home log on link forgot password.
        /// </summary>
        /// <value>
        /// The home log on link forgot password.
        /// </value>
        public static string HomeLogOnLinkForgotPassword => GetResource(TextResourceKeys.HomeLogOnLinkForgotPassword);

        /// <summary>
        /// Gets the home log on button log on.
        /// </summary>
        /// <value>
        /// The home log on button log on.
        /// </value>
        public static string HomeLogOnButtonLogOn => GetResource(TextResourceKeys.HomeLogOnButtonLogOn);

        /// <summary>
        /// Gets the add RSS feed header.
        /// </summary>
        /// <value>
        /// The add RSS feed header.
        /// </value>
        public static string AddRssFeedHeader => GetResource(TextResourceKeys.AddRssFeedHeader);

        /// <summary>
        /// Gets the label to add RSS feed fill RSS feed URL.
        /// </summary>
        /// <value>
        /// The label to add RSS feed fill RSS feed URL.
        /// </value>
        [SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public static string AddRssFeedFillRssFeedUrl => GetResource(TextResourceKeys.AddRssFeedFillRssFeedUrl);

        /// <summary>
        /// Gets the label of add RSS feed maximum feed.
        /// </summary>
        /// <value>
        /// The label of add RSS feed maximum feed.
        /// </value>
        public static string AddRssFeedLabelMaxFeed => GetResource(TextResourceKeys.AddRssFeedLabelMaxFeed);

        /// <summary>
        /// Gets the add RSS feed label feed URL.
        /// </summary>
        /// <value>
        /// The add RSS feed label feed URL.
        /// </value>
        [SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public static string AddRssFeedLabelFeedUrl => GetResource(TextResourceKeys.AddRssFeedLabelFeedUrl);

        /// <summary>
        /// Gets the add custom link header.
        /// </summary>
        /// <value>
        /// The add custom link header.
        /// </value>
        public static string AddCustomLinkHeader => GetResource(TextResourceKeys.AddCustomLinkHeader);

        /// <summary>
        /// Gets the add custom link URL label.
        /// </summary>
        /// <value>
        /// The add custom link URL label.
        /// </value>
        [SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public static string AddCustomLinkUrlLabel => GetResource(TextResourceKeys.AddCustomLinkUrlLabel);

        /// <summary>
        /// Gets the custom link maximum limit reached message.
        /// </summary>
        /// <value>
        /// The custom link maximum limit reached message.
        /// </value>
        public static string CustomLinkMaximumLimitReachedMessage => GetResource(TextResourceKeys.CustomLinkMaximumLimitReachedMessage);

        /// <summary>
        /// Gets the custom link URL invalid message.
        /// </summary>
        /// <value>
        /// The custom link URL invalid message.
        /// </value>
        [SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public static string CustomLinkUrlInvalidMessage => GetResource(TextResourceKeys.CustomLinkUrlInvalidMessage);

        /// <summary>
        /// Gets the header of Add Awareness on Personal Home Page pop up.
        /// </summary>
        /// <value>
        /// The header of Add Awareness on Personal Home Page pop up.
        /// </value>
        public static string AddAwarenessOnPersonalHomepageHeader => GetResource(TextResourceKeys.AddAwarenessOnPersonalHomepageHeader);

        /// <summary>
        /// Gets the add dossier on personal homepage header.
        /// </summary>
        /// <value>
        /// The add dossier on personal homepage header.
        /// </value>
        public static string AddDossierOnPersonalHomepageHeader => GetResource(TextResourceKeys.AddDossierOnPersonalHomepageHeader);

        /// <summary>
        /// Gets the add source on personal homepage header.
        /// </summary>
        /// <value>
        /// The add source on personal homepage header.
        /// </value>
        public static string AddSourceOnPersonalHomepageHeader => GetResource(TextResourceKeys.AddSourceOnPersonalHomepageHeader);

        /// <summary>
        /// Gets the jurisdiction filter.
        /// </summary>
        /// <value>
        /// The jurisdiction filter.
        /// </value>
        public static string JurisdictionFilter => GetResource(TextResourceKeys.JurisdictionFilter);

        /// <summary>
        /// Gets the publisher filter.
        /// </summary>
        /// <value>
        /// The publisher filter.
        /// </value>
        public static string PublisherFilter => GetResource(TextResourceKeys.PublisherFilter);

        /// <summary>
        /// Gets the source type filter.
        /// </summary>
        /// <value>
        /// The source type filter.
        /// </value>
        public static string SourceTypeFilter => GetResource(TextResourceKeys.SourceTypeFilter);

        /// <summary>
        /// Gets the reference filter.
        /// </summary>
        /// <value>
        /// The reference filter.
        /// </value>
        public static string ReferenceFilter => GetResource(TextResourceKeys.ReferenceFilter);

        /// <summary>
        /// Gets the personal home page custom filter.
        /// </summary>
        /// <value>
        /// The personal home page custom filter.
        /// </value>
        public static string PersonalHomepageCustomFilter => GetResource(TextResourceKeys.PersonalHomepageCustomFilter);

        /// <summary>
        /// Gets the homepage user setting button text.
        /// </summary>
        /// <value>
        /// The homepage user setting button text.
        /// </value>
        public static string HomepageUserSettingButtonText => GetResource(TextResourceKeys.HomepageUserSettingButtonText);

        /// <summary>
        /// Gets the personal home page RSS feed.
        /// </summary>
        /// <value>
        /// The personal home page RSS feed.
        /// </value>
        public static string PersonalHomepageRssFeed => GetResource(TextResourceKeys.PersonalHomepageRssFeed);

        /// <summary>
        /// Gets the personal homepage custom link.
        /// </summary>
        /// <value>
        /// The personal homepage custom link.
        /// </value>
        public static string PersonalHomepageCustomLink => GetResource(TextResourceKeys.PersonalHomepageCustomLink);

        /// <summary>
        /// Gets the personal homepage show menu button.
        /// </summary>
        /// <value>
        /// The personal homepage show menu button.
        /// </value>
        public static string PersonalHomepageShowMenuButton => GetResource(TextResourceKeys.PersonalHomepageShowMenuButton);

        /// <summary>
        /// Gets the personal homepage show configuration button.
        /// </summary>
        /// <value>
        /// The personal homepage show configuration button.
        /// </value>
        public static string PersonalHomepageShowConfigButton => GetResource(TextResourceKeys.PersonalHomepageShowConfigButton);

        /// <summary>
        /// Gets the personal homepage no news found message.
        /// </summary>
        /// <value>
        /// The personal homepage no news found message.
        /// </value>
        public static string PersonalHomepageNoNewsFoundMessage => GetResource(TextResourceKeys.PersonalHomepageNoNewsFoundMessage);

        /// <summary>
        /// Gets the personal homepage maximum limit for custom filter reached message.
        /// </summary>
        /// <value>
        /// The personal homepage maximum limit for custom filter reached message.
        /// </value>
        public static string PersonalHomepageMaximumLimitForCustomFilterReachedMessage => GetResource(TextResourceKeys.PersonalHomepageMaximumLimitForCustomFilterReachedMessage);

        /// <summary>
        /// Gets the add custom filter on personal homepage header.
        /// </summary>
        /// <value>
        /// The add custom filter on personal homepage header.
        /// </value>
        public static string AddCustomFilterOnPersonalHomepageHeader => GetResource(TextResourceKeys.AddCustomFilterOnPersonalHomepageHeader);

        /// <summary>
        /// Gets the homepage no custom filter found.
        /// </summary>
        /// <value>
        /// The homepage no custom filter found.
        /// </value>
        public static string HomepageNoCustomFilterFound => GetResource(TextResourceKeys.HomepageNoCustomFilterFound);

        /// <summary>
        /// Gets the homepage maximum limit for pinned custom filter reached message.
        /// </summary>
        /// <value>
        /// The homepage maximum limit for pinned custom filter reached message.
        /// </value>
        public static string HomepageMaximumLimitForPinnedCustomFilterReachedMessage => GetResource(TextResourceKeys.HomepageMaximumLimitForPinnedCustomFilterReachedMessage);

        /// <summary>
        /// Gets the personal home page last visited.
        /// </summary>
        /// <value>
        /// The personal home page last visited.
        /// </value>
        public static string PersonalHomepageLastVisited => GetResource(TextResourceKeys.PersonalHomepageLastVisited);

        /// <summary>
        /// Gets the personal home page create alert.
        /// </summary>
        /// <value>
        /// The personal home page create alert.
        /// </value>
        public static string PersonalHomepageCreateAlert => GetResource(TextResourceKeys.PersonalHomepageCreateAlert);

        /// <summary>
        /// Gets the personal home page create alert.
        /// </summary>
        /// <value>
        /// The personal home page create alert.
        /// </value>
        public static string PersonalHomepageEdit => GetResource(TextResourceKeys.PersonalHomepageEdit);

        /// <summary>
        /// Gets the configure widget header.
        /// </summary>
        /// <value>
        /// The configure widget header.
        /// </value>
        public static string ConfigureWidgetHeader => GetResource(TextResourceKeys.ConfigureWidgetHeader);

        /// <summary>
        /// Gets the move up.
        /// </summary>
        /// <value>
        /// The move up.
        /// </value>
        public static string MoveUp => GetResource(TextResourceKeys.MoveUp);

        /// <summary>
        /// Gets the move down.
        /// </summary>
        /// <value>
        /// The move down.
        /// </value>
        public static string MoveDown => GetResource(TextResourceKeys.MoveDown);

        /// <summary>
        /// Gets the move left.
        /// </summary>
        /// <value>
        /// The move left.
        /// </value>
        public static string MoveLeft => GetResource(TextResourceKeys.MoveLeft);

        /// <summary>
        /// Gets the move right.
        /// </summary>
        /// <value>
        /// The move right.
        /// </value>
        public static string MoveRight => GetResource(TextResourceKeys.MoveRight);

        /// <summary>
        /// Gets the custom links.
        /// </summary>
        /// <value>
        /// The custom links.
        /// </value>
        public static string CustomLinks => GetResource(TextResourceKeys.CustomLinks);

        /// <summary>
        /// Gets the configure widget help text.
        /// </summary>
        /// <value>
        /// The configure widget help text.
        /// </value>
        public static string ConfigureWidgetHelpText => GetResource(TextResourceKeys.ConfigureWidgetHelpText);

        /// <summary>
        /// Gets the personal home page new.
        /// </summary>
        /// <value>
        /// The personal home page new.
        /// </value>
        public static string PersonalHomepageNewSinceLastSearch => GetResource(TextResourceKeys.PersonalHomepageNewSinceLastSearch);

        /// <summary>
        /// Gets the homepage alert save success.
        /// </summary>
        /// <value>
        /// The homepage alert save success.
        /// </value>
        public static string PersonalHomepageAlertSaveSuccess => GetResource(TextResourceKeys.PersonalHomepageAlertSaveSuccess);

        /// <summary>
        /// Gets the try now.
        /// </summary>
        /// <value>
        /// The try now.
        /// </value>
        public static string TryNow => GetResource(TextResourceKeys.TryNow);

        /// <summary>
        /// Gets the no account.
        /// </summary>
        /// <value>
        /// The no account.
        /// </value>
        public static string NoAccount => GetResource(TextResourceKeys.NoAccount);

        /// <summary>
        /// Gets the student log on.
        /// </summary>
        /// <value>
        /// The student log on.
        /// </value>
        public static string StudentLogOn => GetResource(TextResourceKeys.StudentLogOn);

        /// <summary>
        /// Gets the logging problem.
        /// </summary>
        /// <value>
        /// The logging problem.
        /// </value>
        public static string LoggingProblem => GetResource(TextResourceKeys.LoggingProblem);


        /// <summary>
        /// Gets the log me automatically.
        /// </summary>
        /// <value>
        /// The log me automatically.
        /// </value>
        public static string LogMeAutomatically => GetResource(TextResourceKeys.LogMeAutomatically);

        /// <summary>
        /// Gets the universities users.
        /// </summary>
        /// <value>
        /// The universities users.
        /// </value>
        public static string UniversitiesUsers => GetResource(TextResourceKeys.UniversitiesUsers);

        /// <summary>
        /// Gets the free for universities users.
        /// </summary>
        /// <value>
        /// The free for universities users.
        /// </value>
        public static string AccessFreeForUniversitiesUsers => GetResource(TextResourceKeys.AccessFreeForUniversitiesUsers);

        /// <summary>
        /// Gets the professional log on.
        /// </summary>
        /// <value>
        /// The professional log on.
        /// </value>
        public static string ProfessionalLogOn => GetResource(TextResourceKeys.ProfessionalLogOn);

        /// <summary>
        /// Gets the help required.
        /// </summary>
        /// <value>
        /// The help required.
        /// </value>
        public static string HelpRequired => GetResource(TextResourceKeys.HelpRequired);

        /// <summary>
        /// Gets the service availability.
        /// </summary>
        /// <value>
        /// The service availability.
        /// </value>
        public static string ServiceAvailability => GetResource(TextResourceKeys.ServiceAvailability);

        /// <summary>
        /// Gets the home log on.
        /// </summary>
        /// <value>
        /// The home log on.
        /// </value>
        public static string HomeLogOn => GetResource(TextResourceKeys.HomeLogOn);

        /// <summary>
        /// Gets the sources breadcrumb all.
        /// </summary>
        /// <value>
        /// The sources breadcrumb all.
        /// </value>
        public static string SourcesBreadcrumbAll => GetResource(TextResourceKeys.SourcesBreadcrumbAll);

        /// <summary>
        /// Gets the sources total source count sort by.
        /// </summary>
        /// <value>
        /// The sources total source count sort by.
        /// </value>
        public static string SourcesTotalSourceCountSortBy => GetResource(TextResourceKeys.SourcesTotalSourceCountSortBy);

        /// <summary>
        /// Gets the sources source count singular.
        /// </summary>
        /// <value>
        /// The sources source count singular.
        /// </value>
        public static string SourcesSourceCountSingular => GetResource(TextResourceKeys.SourcesSourceCountSingular);

        /// <summary>
        /// Gets the sources source count plural.
        /// </summary>
        /// <value>
        /// The sources source count plural.
        /// </value>
        public static string SourcesSourceCountPlural => GetResource(TextResourceKeys.SourcesSourceCountPlural);

        /// <summary>
        /// Gets the source placeholder search.
        /// </summary>
        /// <value>
        /// The source placeholder search.
        /// </value>
        public static string SourcePlaceholderSearch => GetResource(TextResourceKeys.SourcePlaceholderSearch);

        /// <summary>
        /// Gets the source preview link add to homepage.
        /// </summary>
        /// <value>
        /// The source preview link add to homepage.
        /// </value>
        public static string SourcePreviewLinkAddToHomepage => GetResource(TextResourceKeys.SourcePreviewLinkAddToHomepage);

        /// <summary>
        /// Gets the source preview link create alert.
        /// </summary>
        /// <value>
        /// The source preview link create alert.
        /// </value>
        public static string SourcePreviewLinkCreateAlert => GetResource(TextResourceKeys.SourcePreviewLinkCreateAlert);

        /// <summary>
        /// Gets the sources source profile.
        /// </summary>
        /// <value>
        /// The sources source profile.
        /// </value>
        public static string SourcesSourceProfile => GetResource(TextResourceKeys.SourcesSourceProfile);

        /// <summary>
        /// Gets the sources publication title.
        /// </summary>
        /// <value>
        /// The sources publication title.
        /// </value>
        public static string SourcesPublicationTitle => GetResource(TextResourceKeys.SourcesPublicationTitle);

        /// <summary>
        /// Gets the law areas.
        /// </summary>
        /// <value>
        /// The law areas.
        /// </value>
        public static string LawAreas => GetResource(TextResourceKeys.LawAreas);

        /// <summary>
        /// Gets the sources availability.
        /// </summary>
        /// <value>
        /// The sources availability.
        /// </value>
        public static string SourcesAvailability => GetResource(TextResourceKeys.SourcesAvailability);

        /// <summary>
        /// Gets the sources total availability.
        /// </summary>
        /// <value>
        /// The sources total availability.
        /// </value>
        public static string SourcesTotalAvailability => GetResource(TextResourceKeys.SourcesTotalAvailability);

        /// <summary>
        /// Gets the source issue number.
        /// </summary>
        /// <value>
        /// The  issue number.
        /// </value>
        public static string SourceIssueNumber => GetResource(TextResourceKeys.SourceIssueNumber);

        /// <summary>
        /// Gets the source last addition date.
        /// </summary>
        /// <value>
        /// The source last addition date.
        /// </value>
        public static string SourceLastAdditionDate => GetResource(TextResourceKeys.SourceLastAdditionDate);

        /// <summary>
        /// Gets the source options.
        /// </summary>
        /// <value>
        /// The source options.
        /// </value>
        public static string SourceOptions => GetResource(TextResourceKeys.SourceOptions);

        /// <summary>
        /// Gets the source preview link show all results link.
        /// </summary>
        /// <value>
        /// The source preview link show all results link.
        /// </value>
        public static string SourcePreviewLinkShowAllResultsLink => GetResource(TextResourceKeys.SourcePreviewLinkShowAllResultsLink);

        /// <summary>
        /// Gets the collections.
        /// </summary>
        /// <value>
        /// The collections.
        /// </value>
        public static string Collections => GetResource(TextResourceKeys.Collections);

        /// <summary>
        /// Gets the source preview access from.
        /// </summary>
        /// <value>
        /// The source preview access from.
        /// </value>
        public static string SourcePreviewAccessFrom => GetResource(TextResourceKeys.SourcePreviewAccessFrom);

        /// <summary>
        /// Gets the source preview up to and including.
        /// </summary>
        /// <value>
        /// The source preview up to and including.
        /// </value>
        public static string SourcePreviewUpToAndIncluding => GetResource(TextResourceKeys.SourcePreviewUpToAndIncluding);

        /// <summary>
        /// Gets the selection container header.
        /// </summary>
        /// <value>
        /// The selection container header.
        /// </value>
        public static string SelectionContainerHeader => GetResource(TextResourceKeys.SelectionContainerHeader);

        /// <summary>
        /// Gets the selection container link empty.
        /// </summary>
        /// <value>
        /// The selection container link empty.
        /// </value>
        public static string SelectionContainerLinkEmpty => GetResource(TextResourceKeys.SelectionContainerLinkEmpty);

        /// <summary>
        /// Gets the source add to selection container.
        /// </summary>
        /// <value>
        /// The source add to selection container.
        /// </value>
        public static string SourceAddToSelectionContainer => GetResource(TextResourceKeys.SourceAddToSelectionContainer);

        /// <summary>
        /// Gets the source add to bookshelf or dossier.
        /// </summary>
        /// <value>
        /// The source add to bookshelf or dossier.
        /// </value>
        public static string SourceAddToBookshelfOrDossier => GetResource(TextResourceKeys.SourceAddToBookshelfOrDossier);

        /// <summary>
        /// Gets the source bookshelf or dossier.
        /// </summary>
        /// <value>
        /// The source bookshelf or dossier.
        /// </value>
        public static string SourceBookshelfOrDossier => GetResource(TextResourceKeys.SourceBookshelfOrDossier);

        /// <summary>
        /// Gets the source preview related collections.
        /// </summary>
        /// <value>
        /// The source preview related collections.
        /// </value>
        public static string SourcePreviewRelatedCollections => GetResource(TextResourceKeys.SourcePreviewRelatedCollections);

        /// <summary>
        /// Gets the source preview more collections.
        /// </summary>
        /// <value>
        /// The source preview more collections.
        /// </value>
        public static string SourcePreviewMoreCollections => GetResource(TextResourceKeys.SourcePreviewMoreCollections);

        /// <summary>
        /// Gets the sources part.
        /// </summary>
        /// <value>
        /// The sources part.
        /// </value>
        public static string SourcesPart => GetResource(TextResourceKeys.SourcesPart);

        /// <summary>
        /// Gets the name of the source sorting.
        /// </summary>
        /// <value>
        /// The name of the source sorting.
        /// </value>
        public static string SourceSortingName => GetResource(TextResourceKeys.SourceSortingName);

        /// <summary>
        /// Gets the source sorting publication date.
        /// </summary>
        /// <value>
        /// The source sorting publication date.
        /// </value>
        public static string SourceSortingPublicationDate => GetResource(TextResourceKeys.SourceSortingPublicationDate);

        /// <summary>
        /// Gets the admin public source sub site mapping all text.
        /// </summary>
        /// <value>
        /// The admin public source sub site mapping all text.
        /// </value>
        public static string AdminPublicSourceSubSiteMappingAllText => GetResource(TextResourceKeys.AdminPublicSourceSubSiteMappingAllText);

        /// <summary>
        /// Gets the admin excluded public source access profile text.
        /// </summary>
        /// <value>
        /// The admin excluded public source access profile text.
        /// </value>
        public static string AdminExcludedPublicSourceAccessProfileText => GetResource(TextResourceKeys.AdminExcludedPublicSourceAccessProfileText);

        /// <summary>
        /// Gets the public sources.
        /// </summary>
        /// <value>
        /// The public sources.
        /// </value>
        public static string PublicSources => GetResource(TextResourceKeys.PublicSources);

        /// <summary>
        /// Gets the sources no source found.
        /// </summary>
        /// <value>
        /// The sources no source found.
        /// </value>
        public static string SourcesNoSourceFound => GetResource(TextResourceKeys.SourcesNoSourceFound);

        /// <summary>
        /// Gets the sources no source available.
        /// </summary>
        /// <value>
        /// The sources no source available.
        /// </value>
        public static string SourcesNoSourceAvailable => GetResource(TextResourceKeys.SourcesNoSourceAvailable);

        /// <summary>
        /// Gets the selection container no item message.
        /// </summary>
        /// <value>
        /// The selection container no item message.
        /// </value>
        public static string SelectionContainerNoItemMessage => GetResource(TextResourceKeys.SelectionContainerNoItemMessage);

        /// <summary>
        /// Gets the selection container information message.
        /// </summary>
        /// <value>
        /// The selection container information message.
        /// </value>
        public static string SelectionContainerInformationMessage => GetResource(TextResourceKeys.SelectionContainerInformationMessage);

        /// <summary>
        /// Gets the source edit alert message.
        /// </summary>
        /// <value>
        /// The source edit alert message.
        /// </value>
        public static string SourceEditAlertMessage => GetResource(TextResourceKeys.SourceEditAlertMessage);

        /// <summary>
        /// Gets the add to homepage tooltip.
        /// </summary>
        /// <value>
        /// The add to homepage tooltip.
        /// </value>
        public static string AddToHomepageTooltip => GetResource(TextResourceKeys.AddToHomepageTooltip);

        /// <summary>
        /// Gets the arrangement text.
        /// </summary>
        /// <value>
        /// The arrangement text.
        /// </value>
        public static string ArrangementText => GetResource(TextResourceKeys.ArrangementText);

        /// <summary>
        /// Gets the article text.
        /// </summary>
        /// <value>
        /// The article text.
        /// </value>
        public static string ArticleText => GetResource(TextResourceKeys.ArticleText);

        /// <summary>
        /// Gets the document error message.
        /// </summary>
        /// <value>
        /// The document error message.
        /// </value>
        public static string DocumentErrorMessage => GetResource(TextResourceKeys.DocumentErrorMessage);

        /// <summary>
        /// Gets the document error identifier.
        /// </summary>
        /// <value>
        /// The document error identifier.
        /// </value>
        public static string DocumentErrorId => GetResource(TextResourceKeys.DocumentErrorId);

        /// <summary>
        /// Gets the content of the source document.
        /// </summary>
        /// <value>
        /// The content of the source document.
        /// </value>
        public static string SourceDocumentContent => GetResource(TextResourceKeys.SourceDocumentContent);

        /// <summary>
        /// Gets the show in source.
        /// </summary>
        /// <value>
        /// The show in source.
        /// </value>
        public static string ShowInSource => GetResource(TextResourceKeys.ShowInSource);

        /// <summary>
        /// Gets the references text.
        /// </summary>
        /// <value>
        /// The references text.
        /// </value>
        public static string ReferencesText => GetResource(TextResourceKeys.ReferencesText);

        /// <summary>
        /// Gets the search result advance filter.
        /// </summary>
        /// <value>
        /// The search result advance filter.
        /// </value>
        public static string SearchResultAdvanceFilter => GetResource(TextResourceKeys.SearchResultAdvanceFilter);

        /// <summary>
        /// Gets the search result search tips.
        /// </summary>
        /// <value>
        /// The search result search tips.
        /// </value>
        public static string SearchResultSearchTips => GetResource(TextResourceKeys.SearchResultSearchTips);

        /// <summary>
        /// Gets the search result sort by.
        /// </summary>
        /// <value>
        /// The search result sort by.
        /// </value>
        public static string SearchResultSortBy => GetResource(TextResourceKeys.SearchResultSortBy);

        /// <summary>
        /// Gets the search result did you mean.
        /// </summary>
        /// <value>
        /// The search result did you mean.
        /// </value>
        public static string SearchResultDidYouMean => GetResource(TextResourceKeys.SearchResultDidYouMean);

        /// <summary>
        /// Gets the search result print summary.
        /// </summary>
        /// <value>
        /// The search result print summary.
        /// </value>
        public static string SearchResultPrintSummary => GetResource(TextResourceKeys.SearchResultPrintSummary);

        /// <summary>
        /// Gets the search result print total count singular.
        /// </summary>
        /// <value>
        /// The search result print total count singular.
        /// </value>
        public static string SearchResultPrintTotalCountSingular => GetResource(TextResourceKeys.SearchResultPrintTotalCountSingular);

        /// <summary>
        /// Gets the search result print selected count singular.
        /// </summary>
        /// <value>
        /// The search result print selected count singular.
        /// </value>
        public static string SearchResultPrintSelectedCountSingular => GetResource(TextResourceKeys.SearchResultPrintSelectedCountSingular);

        /// <summary>
        /// Gets the search result print total count Plural.
        /// </summary>
        /// <value>
        /// The search result print total count Plural.
        /// </value>
        public static string SearchResultPrintTotalCountPlural => GetResource(TextResourceKeys.SearchResultPrintTotalCountPlural);

        /// <summary>
        /// Gets the search result print selected count Plural.
        /// </summary>
        /// <value>
        /// The search result print selected count Plural.
        /// </value>
        public static string SearchResultPrintSelectedCountPlural => GetResource(TextResourceKeys.SearchResultPrintSelectedCountPlural);

        /// <summary>
        /// Gets the navigation link all.
        /// </summary>
        /// <value>
        /// The navigation link all.
        /// </value>
        public static string NavigationLinkAll => GetResource(TextResourceKeys.NavigationLinkAll);

        /// <summary>
        /// Gets the search result document preview show in source.
        /// </summary>
        /// <value>
        /// The search result document preview show in source.
        /// </value>
        public static string SearchResultDocPreviewShowInSource => GetResource(TextResourceKeys.SearchResultDocPreviewShowInSource);

        /// <summary>
        /// Gets the search result document preview show without shading.
        /// </summary>
        /// <value>
        /// The search result document preview show without shading.
        /// </value>
        public static string SearchResultDocPreviewShowWithoutShading => GetResource(TextResourceKeys.SearchResultDocPreviewShowWithoutShading);

        /// <summary>
        /// Gets the search result document preview close.
        /// </summary>
        /// <value>
        /// The search result document preview close.
        /// </value>
        public static string SearchResultDocPreviewClose => GetResource(TextResourceKeys.SearchResultDocPreviewClose);

        /// <summary>
        /// Gets the search result document preview metadata.
        /// </summary>
        /// <value>
        /// The search result document preview metadata.
        /// </value>
        public static string SearchResultDocPreviewMetadata => GetResource(TextResourceKeys.SearchResultDocPreviewMetadata);

        /// <summary>
        /// Gets the search result document preview dossier.
        /// </summary>
        /// <value>
        /// The search result document preview dossier.
        /// </value>
        public static string SearchResultDocPreviewDossier => GetResource(TextResourceKeys.SearchResultDocPreviewDossier);

        /// <summary>
        /// Gets the search result document preview tags.
        /// </summary>
        /// <value>
        /// The search result document preview tags.
        /// </value>
        public static string SearchResultDocPreviewTags => GetResource(TextResourceKeys.SearchResultDocPreviewTags);

        /// <summary>
        /// Gets the search result search count singular.
        /// </summary>
        /// <value>
        /// The search result search count singular.
        /// </value>
        public static string SearchResultSearchCountSingular => GetResource(TextResourceKeys.SearchResultSearchCountSingular);

        /// <summary>
        /// Gets the search result search count Plural.
        /// </summary>
        /// <value>
        /// The search result search count Plural.
        /// </value>
        public static string SearchResultSearchCountPlural => GetResource(TextResourceKeys.SearchResultSearchCountPlural);

        /// <summary>
        /// Gets the search result scenario feedback text.
        /// </summary>
        /// <value>
        /// The search result scenario feedback text.
        /// </value>
        public static string SearchResultScenarioFeedbackText => GetResource(TextResourceKeys.SearchResultScenarioFeedbackText);

        /// <summary>
        /// Gets the search result link back to result.
        /// </summary>
        /// <value>
        /// The search result link back to result.
        /// </value>
        public static string SearchResultLinkBackToResult => GetResource(TextResourceKeys.SearchResultLinkBackToResult);

        /// <summary>
        /// Gets the search result link back to referrals for.
        /// </summary>
        /// <value>
        /// The search result link back to referrals for.
        /// </value>
        public static string SearchResultLinkBackToReferralsFor => GetResource(TextResourceKeys.SearchResultLinkBackToReferralsFor);

        /// <summary>
        /// Gets the search result reference count singular.
        /// </summary>
        /// <value>
        /// The search result reference count singular.
        /// </value>
        public static string SearchResultReferenceCountSingular => GetResource(TextResourceKeys.SearchResultReferenceCountSingular);

        /// <summary>
        /// Gets the search result reference count Plural.
        /// </summary>
        /// <value>
        /// The search result reference count Plural.
        /// </value>
        public static string SearchResultReferenceCountPlural => GetResource(TextResourceKeys.SearchResultReferenceCountPlural);

        /// <summary>
        /// Gets the search result print total reference count Plural.
        /// </summary>
        /// <value>
        /// The search result print total reference count Plural.
        /// </value>
        public static string SearchResultPrintTotalReferenceCountPlural => GetResource(TextResourceKeys.SearchResultPrintTotalReferenceCountPlural);

        /// <summary>
        /// Gets the search result print total reference count singular.
        /// </summary>
        /// <value>
        /// The search result print total reference count singular.
        /// </value>
        public static string SearchResultPrintTotalReferenceCountSingular => GetResource(TextResourceKeys.SearchResultPrintTotalReferenceCountSingular);

        /// <summary>
        /// Gets the search result link law document.
        /// </summary>
        /// <value>
        /// The search result link law document.
        /// </value>
        public static string SearchResultLinkLawDocument => GetResource(TextResourceKeys.SearchResultLinkLawDocument);

        /// <summary>
        /// Gets the search result comprehensive search criteria.
        /// </summary>
        /// <value>
        /// The search result comprehensive search criteria.
        /// </value>
        public static string SearchResultComprehensiveSearchCriteria => GetResource(TextResourceKeys.SearchResultComprehensiveSearchCriteria);

        /// <summary>
        /// Gets the search result comprehensive search message.
        /// </summary>
        /// <value>
        /// The search result comprehensive search message.
        /// </value>
        public static string SearchResultComprehensiveSearchMessage => GetResource(TextResourceKeys.SearchResultComprehensiveSearchMessage);

        /// <summary>
        /// Gets the search result comprehensive search here link text.
        /// </summary>
        /// <value>
        /// The search result comprehensive search here link text.
        /// </value>
        public static string SearchResultComprehensiveSearchHereLinkText => GetResource(TextResourceKeys.SearchResultComprehensiveSearchHereLinkText);

        /// <summary>
        /// Gets the search result back to law browser.
        /// </summary>
        /// <value>
        /// The search result back to law browser.
        /// </value>
        public static string SearchResultBackToLawBrowser => GetResource(TextResourceKeys.SearchResultBackToLawBrowser);

        /// <summary>
        /// Gets the search result no document selected.
        /// </summary>
        /// <value>
        /// The search result no document selected.
        /// </value>
        public static string SearchResultNoDocumentSelected => GetResource(TextResourceKeys.SearchResultNoDocumentSelected);

        /// <summary>
        /// Gets the search result single document selected suffix.
        /// </summary>
        /// <value>
        /// The search result single document selected suffix.
        /// </value>
        public static string SearchResultSingleDocumentSelectedSuffix => GetResource(TextResourceKeys.SearchResultSingleDocumentSelectedSuffix);

        /// <summary>
        /// Gets the search result multiple document selected suffix.
        /// </summary>
        /// <value>
        /// The search result multiple document selected suffix.
        /// </value>
        public static string SearchResultMultipleDocumentSelectedSuffix => GetResource(TextResourceKeys.SearchResultMultipleDocumentSelectedSuffix);

        /// <summary>
        /// Gets the search result option help text.
        /// </summary>
        /// <value>
        /// The search result option help text.
        /// </value>
        public static string SearchResultOptionHelpText => GetResource(TextResourceKeys.SearchResultOptionHelpText);

        /// <summary>
        /// Gets the search result preferred result text.
        /// </summary>
        /// <value>
        /// The search result preferred result text.
        /// </value>
        public static string SearchResultPreferredResultText => GetResource(TextResourceKeys.SearchResultPreferredResultText);

        /// <summary>
        /// Gets the search result filter suggestion header text.
        /// </summary>
        /// <value>
        /// The search result filter suggestion header text.
        /// </value>
        public static string SearchResultFilterSuggestionHeaderText => GetResource(TextResourceKeys.SearchResultFilterSuggestionHeaderText);

        /// <summary>
        /// Gets the search result link title remove breadcrumb.
        /// </summary>
        /// <value>
        /// The search result link title remove breadcrumb.
        /// </value>
        public static string SearchResultLinkTitleRemoveBreadcrumb => GetResource(TextResourceKeys.SearchResultLinkTitleRemoveBreadcrumb);

        /// <summary>
        /// Gets the new dossier.
        /// </summary>
        /// <value>
        /// The new dossier.
        /// </value>
        public static string NewDossier => GetResource(TextResourceKeys.NewDossier);

        /// <summary>
        /// Gets the new sub dossier.
        /// </summary>
        /// <value>
        /// The new sub dossier.
        /// </value>
        public static string NewSubDossier => GetResource(TextResourceKeys.NewSubDossier);

        /// <summary>
        /// Gets the save document in dossier link new collection.
        /// </summary>
        /// <value>
        /// The save document in dossier link new collection.
        /// </value>
        public static string SaveDocumentInDossierLinkNewCollection => GetResource(TextResourceKeys.SaveDocumentInDossierLinkNewCollection);

        /// <summary>
        /// Gets the save in file link new file.
        /// </summary>
        /// <value>
        /// The save in file link new file.
        /// </value>
        public static string SaveDocumentInFileLinkNewFile => GetResource(TextResourceKeys.SaveDocumentInFileLinkNewFile);

        /// <summary>
        /// Gets the save in file place holder new file note.
        /// </summary>
        /// <value>
        /// The save in file place holder new file note.
        /// </value>
        public static string SaveDocumentInFilePlaceholderNewFileNote => GetResource(TextResourceKeys.SaveDocumentInFilePlaceholderNewFileNote);

        /// <summary>
        /// Gets the save document in dossier placeholder new dossier.
        /// </summary>
        /// <value>
        /// The save document in dossier placeholder new dossier.
        /// </value>
        public static string SaveDocumentInDossierPlaceholderNewDossier => GetResource(TextResourceKeys.SaveDocumentInDossierPlaceholderNewDossier);

        /// <summary>
        /// Gets the save document in dossier placeholder new dossier note.
        /// </summary>
        /// <value>
        /// The save document in dossier placeholder new dossier note.
        /// </value>
        public static string SaveDocumentInDossierPlaceholderNewDossierNote => GetResource(TextResourceKeys.SaveDocumentInDossierPlaceholderNewDossierNote);

        /// <summary>
        /// Gets the save document in dossier placeholder new collection.
        /// </summary>
        /// <value>
        /// The save document in dossier placeholder new collection.
        /// </value>
        public static string SaveDocumentInDossierPlaceholderNewCollection => GetResource(TextResourceKeys.SaveDocumentInDossierPlaceholderNewCollection);

        /// <summary>
        /// Gets the save document in dossier placeholder new collection note.
        /// </summary>
        /// <value>
        /// The save document in dossier placeholder new collection note.
        /// </value>
        public static string SaveDocumentInDossierPlaceholderNewCollectionNote => GetResource(TextResourceKeys.SaveDocumentInDossierPlaceholderNewCollectionNote);

        /// <summary>
        /// Gets the save document in file recent dossiers.
        /// </summary>
        /// <value>
        /// The save document in file recent dossiers.
        /// </value>
        public static string SaveDocumentInFileRecentDossiers => GetResource(TextResourceKeys.SaveDocumentInFileRecentDossiers);

        /// <summary>
        /// Gets the save document in file other dossiers.
        /// </summary>
        /// <value>
        /// The save document in file other dossiers.
        /// </value>
        public static string SaveDocumentInFileOtherDossiers => GetResource(TextResourceKeys.SaveDocumentInFileOtherDossiers);

        /// <summary>
        /// Gets the save document in dossier placeholder note title.
        /// </summary>
        /// <value>
        /// The save document in dossier placeholder note title.
        /// </value>
        public static string SaveDocumentInDossierPlaceholderNoteTitle => GetResource(TextResourceKeys.SaveDocumentInDossierPlaceholderNoteTitle);

        /// <summary>
        /// Gets the save document in dossier placeholder note text.
        /// </summary>
        /// <value>
        /// The save document in dossier placeholder note text.
        /// </value>
        public static string SaveDocumentInDossierPlaceholderNoteText => GetResource(TextResourceKeys.SaveDocumentInDossierPlaceholderNoteText);

        /// <summary>
        /// Gets the print search date.
        /// </summary>
        /// <value>
        /// The print search date.
        /// </value>
        public static string PrintSearchDate => GetResource(TextResourceKeys.PrintSearchDate);

        /// <summary>
        /// Gets the print document title.
        /// </summary>
        /// <value>
        /// The print document title.
        /// </value>
        public static string PrintDocumentTitle => GetResource(TextResourceKeys.PrintDocumentTitle);

        /// <summary>
        /// Gets the print type document.
        /// </summary>
        /// <value>
        /// The print type document.
        /// </value>
        public static string DocumentText => GetResource(TextResourceKeys.DocumentText);

        /// <summary>
        /// Gets the dossier results share light box placeholder.
        /// </summary>
        /// <value>
        /// The dossier results share light box placeholder.
        /// </value>
        public static string SharePlaceholder => GetResource(TextResourceKeys.SharePlaceholder);

        /// <summary>
        /// Gets the share read only.
        /// </summary>
        /// <value>
        /// The share read only.
        /// </value>
        public static string ShareReadOnly => GetResource(TextResourceKeys.ShareReadOnly);

        /// <summary>
        /// Gets the change text.
        /// </summary>
        /// <value>
        /// The change text.
        /// </value>
        public static string ChangeText => GetResource(TextResourceKeys.ChangeText);

        /// <summary>
        /// Gets the sharing type no sharing.
        /// </summary>
        /// <value>
        /// The sharing type no sharing.
        /// </value>
        public static string SharingTypeNoSharing => GetResource(TextResourceKeys.SharingTypeNoSharing);

        /// <summary>
        /// Gets the sharing type group sharing.
        /// </summary>
        /// <value>
        /// The sharing type group sharing.
        /// </value>
        public static string SharingTypeGroupSharing => GetResource(TextResourceKeys.SharingTypeGroupSharing);

        /// <summary>
        /// Gets the sharing type company sharing.
        /// </summary>
        /// <value>
        /// The sharing type company sharing.
        /// </value>
        public static string SharingTypeCompanySharing => GetResource(TextResourceKeys.SharingTypeCompanySharing);

        /// <summary>
        /// Gets the sharing dossier search help text.
        /// </summary>
        /// <value>
        /// The sharing dossier search help text.
        /// </value>
        public static string SharingDossierSearchHelpText => GetResource(TextResourceKeys.SharingDossierSearchHelpText);

        /// <summary>
        /// Gets the sharing newsletter search help text.
        /// </summary>
        /// <value>
        /// The sharing newsletter search help text.
        /// </value>
        public static string SharingNewsletterSearchHelpText => GetResource(TextResourceKeys.SharingNewsletterSearchHelpText);

        /// <summary>
        /// Gets the sharing company access type help text.
        /// </summary>
        /// <value>
        /// The sharing company access type help text.
        /// </value>
        public static string SharingCompanyAccessTypeHelpText => GetResource(TextResourceKeys.SharingCompanyAccessTypeHelpText);

        /// <summary>
        /// Gets the sharing make public dossier.
        /// </summary>
        /// <value>
        /// The sharing make public dossier.
        /// </value>
        public static string SharingMakePublicDossier => GetResource(TextResourceKeys.SharingMakePublicDossier);

        /// <summary>
        /// Gets the sharing send alert mail for modification in sharing.
        /// </summary>
        /// <value>
        /// The sharing send alert mail for modification in sharing.
        /// </value>
        public static string SharingSendAlertMailForModificationInSharing => GetResource(TextResourceKeys.SharingSendAlertMailForModificationInSharing);

        /// <summary>
        /// Gets the sharing alert search help text.
        /// </summary>
        /// <value>
        /// The sharing alert search help text.
        /// </value>
        public static string SharingAlertSearchHelpText => GetResource(TextResourceKeys.SharingAlertSearchHelpText);

        /// <summary>
        /// Gets the sharing custom filter search help text.
        /// </summary>
        /// <value>
        /// The sharing custom filter search help text.
        /// </value>
        public static string SharingCustomFilterSearchHelpText => GetResource(TextResourceKeys.SharingCustomFilterSearchHelpText);

        /// <summary>
        /// Gets the sharing type external company sharing.
        /// </summary>
        /// <value>
        /// The sharing type external company sharing.
        /// </value>
        public static string SharingTypeExternalCompanySharing => GetResource(TextResourceKeys.SharingTypeExternalCompanySharing);

        /// <summary>
        /// Gets the sharing external user newsletter.
        /// </summary>
        /// <value>
        /// The sharing external user newsletter.
        /// </value>
        public static string SharingExternalUserNewsletter => GetResource(TextResourceKeys.SharingExternalUserNewsletter);

        /// <summary>
        /// Gets the sharing dossier email.
        /// </summary>
        /// <value>
        /// The sharing dossier email.
        /// </value>
        public static string SharingDossierEmail => GetResource(TextResourceKeys.SharingDossierEmail);

        /// <summary>
        /// Gets the sharing dossier email placeholder.
        /// </summary>
        /// <value>
        /// The sharing dossier email placeholder.
        /// </value>
        public static string SharingDossierEmailPlaceholder => GetResource(TextResourceKeys.SharingDossierEmailPlaceholder);

        /// <summary>
        /// Gets the sharing dossier add user.
        /// </summary>
        /// <value>
        /// The sharing dossier add user.
        /// </value>
        public static string SharingDossierAddUser => GetResource(TextResourceKeys.SharingDossierAddUser);

        /// <summary>
        /// Gets the sharing external dossier.
        /// </summary>
        /// <value>
        /// The sharing external dossier.
        /// </value>
        public static string SharingExternalDossier => GetResource(TextResourceKeys.SharingExternalDossier);

        /// <summary>
        /// Gets the sharing dossier confirmed.
        /// </summary>
        /// <value>
        /// The sharing dossier confirmed.
        /// </value>
        public static string SharingDossierConfirmed => GetResource(TextResourceKeys.SharingDossierConfirmed);


        /// <summary>
        /// Gets the sharing dossier awaiting response.
        /// </summary>
        /// <value>
        /// The sharing dossier awaiting response.
        /// </value>
        public static string SharingDossierAwaitingResponse => GetResource(TextResourceKeys.SharingDossierAwaitingResponse);

        /// <summary>
        /// Gets the sharing dossier invitation acceptance pending.
        /// </summary>
        /// <value>
        /// The sharing dossier invitation acceptance pending.
        /// </value>
        public static string SharingDossierInvitationAcceptancePending => GetResource(TextResourceKeys.SharingDossierInvitationAcceptancePending);

        /// <summary>
        /// Gets the label of current tags of tag document in dossier in pop up.
        /// </summary>
        /// <value>
        /// The label of current tags of  tag document in dossier in pop up.
        /// </value>
        public static string TagDocumentCurrentTags => GetResource(TextResourceKeys.TagDocumentCurrentTags);

        /// <summary>
        /// Gets the label of other tags of tag document in dossier in pop up.
        /// </summary>
        /// <value>
        /// The label of other tags of  tag document in dossier in pop up.
        /// </value>
        public static string TagDocumentOtherTags => GetResource(TextResourceKeys.TagDocumentOtherTags);

        /// <summary>
        /// Gets the label of selected documents of tag document in dossier in pop up.
        /// </summary>
        /// <value>
        ///  The label of selected documents of  tag document in dossier in pop up.
        /// </value>
        public static string TagDocumentSelectedDocuments => GetResource(TextResourceKeys.TagDocumentSelectedDocuments);

        /// <summary>
        /// Gets the label of documents of tag document in dossier in pop up.
        /// </summary>
        /// <value>
        ///  The label of documents of  tag document in dossier in pop up.
        /// </value>
        public static string TagDocumentDocuments => GetResource(TextResourceKeys.TagDocumentDocuments);

        /// <summary>
        /// Gets the label of owner name in change owner pop up.
        /// </summary>
        /// <value>
        /// The label of owner name in change owner pop up.
        /// </value>
        public static string ChangeOwnerOwnerName => GetResource(TextResourceKeys.ChangeOwnerOwnerName);

        /// <summary>
        ///  Gets the label of new owner in change owner pop up.
        /// </summary>
        /// <value>
        /// The label of new owner in change owner pop up.
        /// </value>
        public static string ChangeOwnerNewOwner => GetResource(TextResourceKeys.ChangeOwnerNewOwner);

        /// <summary>
        /// Gets the header of change owner pop up.
        /// </summary>
        /// <value>
        /// The header of change owner pop up.
        /// </value>
        public static string ChangeOwnerHeader => GetResource(TextResourceKeys.ChangeOwnerHeader);

        /// <summary>
        /// Gets the default dropdown option of not shared dossier/alert in change owner pop up.
        /// </summary>
        /// <value>
        /// The default dropdown option of not shared dossier/alert in change owner pop up.
        /// </value>
        public static string ChangeOwnerDropDownNotShared => GetResource(TextResourceKeys.ChangeOwnerDropDownNotShared);


        /// <summary>
        /// Gets the change owner alert header.
        /// </summary>
        /// <value>
        /// The change owner alert header.
        /// </value>
        public static string ChangeOwnerAlertHeader => GetResource(TextResourceKeys.ChangeOwnerAlertHeader);


        /// <summary>
        /// Gets the change owner shared alert header.
        /// </summary>
        /// <value>
        /// The change owner shared alert header.
        /// </value>
        public static string ChangeOwnerSharedAlertHeader => GetResource(TextResourceKeys.ChangeOwnerSharedAlertHeader);

        /// <summary>
        /// Gets the copy document title.
        /// </summary>
        /// <value>
        /// The copy document title.
        /// </value>
        public static string CopyDocumentTitle => GetResource(TextResourceKeys.CopyDocumentTitle);

        /// <summary>
        /// Gets the copy document information description.
        /// </summary>
        /// <value>
        /// The copy document information description.
        /// </value>
        public static string CopyDocumentInfoDescription => GetResource(TextResourceKeys.CopyDocumentInfoDescription);

        /// <summary>
        /// Gets the header of subscribe alert in pop up.
        /// </summary>
        /// <value>
        /// The header of subscribe alert in pop up.
        /// </value>
        public static string SubscribeUnsubscribeHeaderSubscribe => GetResource(TextResourceKeys.SubscribeUnsubscribeHeaderSubscribe);

        /// <summary>
        /// Gets the header of unsubscribe alert in pop up.
        /// </summary>
        /// <value>
        /// The header of unsubscribe alert in pop up.
        /// </value>
        public static string SubscribeUnsubscribeHeaderUnsubscribe => GetResource(TextResourceKeys.SubscribeUnsubscribeHeaderUnsubscribe);

        /// <summary>
        /// Gets the header of alert already unsubscribed in pop up.
        /// </summary>
        /// <value>
        /// The header of alert already unsubscribed in pop up.
        /// </value>
        public static string SubscribeUnsubscribeHeaderAlreadyUnsubscribed => GetResource(TextResourceKeys.SubscribeUnsubscribeHeaderAlreadyUnsubscribed);

        /// <summary>
        /// Gets the label of button in subscribe alert pop up.
        /// </summary>
        /// <value>
        /// The label of button in subscribe alert pop up.
        /// </value>
        public static string SubscribeUnsubscribeButtonSubscribe => GetResource(TextResourceKeys.SubscribeUnsubscribeButtonSubscribe);

        /// <summary>
        /// Gets the name of the custom filter share filter.
        /// </summary>
        /// <value>
        /// The name of the custom filter share filter.
        /// </value>
        public static string CustomFilterShareFilterName => GetResource(TextResourceKeys.CustomFilterShareFilterName);

        /// <summary>
        /// Gets the parliament summary header.
        /// </summary>
        /// <value>
        /// The parliament summary header.
        /// </value>
        public static string ParliamentSummaryHeader => GetResource(TextResourceKeys.ParliamentSummaryHeader);

        /// <summary>
        /// Gets the parliament summary synonyms.
        /// </summary>
        /// <value>
        /// The parliament summary synonyms.
        /// </value>
        public static string ParliamentSummarySynonyms => GetResource(TextResourceKeys.ParliamentSummarySynonyms);

        /// <summary>
        /// Gets the parliament summary abbreviations.
        /// </summary>
        /// <value>
        /// The parliament summary abbreviations.
        /// </value>
        public static string ParliamentSummaryAbbreviations => GetResource(TextResourceKeys.ParliamentSummaryAbbreviations);

        /// <summary>
        /// Gets the number.
        /// </summary>
        /// <value>
        /// The number.
        /// </value>
        public static string Number => GetResource(TextResourceKeys.Number);

        /// <summary>
        /// Gets the parliament summary ministry.
        /// </summary>
        /// <value>
        /// The parliament summary ministry.
        /// </value>
        public static string ParliamentSummaryMinistry => GetResource(TextResourceKeys.ParliamentSummaryMinistry);

        /// <summary>
        /// Gets the parliament summary entry into force.
        /// </summary>
        /// <value>
        /// The parliament summary entry into force.
        /// </value>
        public static string ParliamentSummaryEntryIntoForce => GetResource(TextResourceKeys.ParliamentSummaryEntryIntoForce);

        /// <summary>
        /// Gets the parliament summary retrospective.
        /// </summary>
        /// <value>
        /// The parliament summary retrospective.
        /// </value>
        public static string ParliamentSummaryRetrospective => GetResource(TextResourceKeys.ParliamentSummaryRetrospective);

        /// <summary>
        /// Gets the parliament summary subject.
        /// </summary>
        /// <value>
        /// The parliament summary subject.
        /// </value>
        public static string ParliamentSummarySubject => GetResource(TextResourceKeys.ParliamentSummarySubject);

        /// <summary>
        /// Gets the parliament summary origin.
        /// </summary>
        /// <value>
        /// The parliament summary origin.
        /// </value>
        public static string ParliamentSummaryOrigin => GetResource(TextResourceKeys.ParliamentSummaryOrigin);

        /// <summary>
        /// Gets the parliament summary signature.
        /// </summary>
        /// <value>
        /// The parliament summary signature.
        /// </value>
        public static string ParliamentSummarySignature => GetResource(TextResourceKeys.ParliamentSummarySignature);

        /// <summary>
        /// Gets the parliament summary publication.
        /// </summary>
        /// <value>
        /// The parliament summary publication.
        /// </value>
        public static string ParliamentSummaryPublication => GetResource(TextResourceKeys.ParliamentSummaryPublication);

        /// <summary>
        /// Gets the parliament summary papers.
        /// </summary>
        /// <value>
        /// The parliament summary papers.
        /// </value>
        public static string ParliamentSummaryPapers => GetResource(TextResourceKeys.ParliamentSummaryPapers);

        /// <summary>
        /// Gets the parliament summary announcement.
        /// </summary>
        /// <value>
        /// The parliament summary announcement.
        /// </value>
        public static string ParliamentSummaryAnnouncement => GetResource(TextResourceKeys.ParliamentSummaryAnnouncement);

        /// <summary>
        /// Gets the parliament summary summary of changes.
        /// </summary>
        /// <value>
        /// The parliament summary summary of changes.
        /// </value>
        public static string ParliamentSummarySummaryOfChanges => GetResource(TextResourceKeys.ParliamentSummarySummaryOfChanges);

        /// <summary>
        /// Gets the label of sorting in custom filter pop up.
        /// </summary>
        /// <value>
        /// The label of sorting in custom filter pop up.
        /// </value>
        public static string CustomFilterSorting => GetResource(TextResourceKeys.CustomFilterSorting);

        /// <summary>
        /// Gets the label of group name in custom filter pop up.
        /// </summary>
        /// <value>
        /// The label of group name in custom filter pop up.
        /// </value>
        public static string CustomFilterGroupName => GetResource(TextResourceKeys.CustomFilterGroupName);

        /// <summary>
        /// Gets the label of sorting group in custom filter pop up.
        /// </summary>
        /// <value>
        /// The label of sorting group in custom filter pop up.
        /// </value>
        public static string CustomFilterSortingGroup => GetResource(TextResourceKeys.CustomFilterSortingGroup);

        /// <summary>
        /// Gets the label of existing custom filter radio button in custom filter pop up.
        /// </summary>
        /// <value>
        /// The label of radio button in custom filter pop up.
        /// </value>
        public static string CustomFilterRadioButtonExistingCustomFilter => GetResource(TextResourceKeys.CustomFilterRadioButtonExistingCustomFilter);

        /// <summary>
        /// Gets the label of new custom filter radio button in custom filter pop up.
        /// </summary>
        /// <value>
        /// The label of new custom filter radio button in custom filter pop up.
        /// </value>
        public static string CustomFilterRadioButtonNewCustomFilter => GetResource(TextResourceKeys.CustomFilterRadioButtonNewCustomFilter);

        /// <summary>
        /// Gets the label of existing group radio button in custom filter pop up.
        /// </summary>
        /// <value>
        /// The label of existing group radio button in custom filter pop up.
        /// </value>
        public static string CustomFilterRadioButtonExistingGroup => GetResource(TextResourceKeys.CustomFilterRadioButtonExistingGroup);

        /// <summary>
        /// Gets the label of new group radio button in custom filter pop up.
        /// </summary>
        /// <value>
        /// The label of new group radio button in custom filter pop up.
        /// </value>
        public static string CustomFilterRadioButtonNewGroup => GetResource(TextResourceKeys.CustomFilterRadioButtonNewGroup);

        /// <summary>
        /// Gets the custom filter preview sharing type company.
        /// </summary>
        /// <value>
        /// The custom filter preview sharing type company.
        /// </value>
        public static string CustomFilterPreviewSharingTypeCompany => GetResource(TextResourceKeys.CustomFilterPreviewSharingTypeCompany);

        /// <summary>
        /// Gets the custom filter preview link sharing.
        /// </summary>
        /// <value>
        /// The custom filter preview link sharing.
        /// </value>
        public static string CustomFilterPreviewLinkSharing => GetResource(TextResourceKeys.CustomFilterPreviewLinkSharing);

        /// <summary>
        /// Gets the custom filter preview link change pre selection.
        /// </summary>
        /// <value>
        /// The custom filter preview link change pre selection.
        /// </value>
        public static string CustomFilterPreviewLinkChangePreSelection => GetResource(TextResourceKeys.CustomFilterPreviewLinkChangePreSelection);

        /// <summary>
        /// Gets the custom filter preview link change profile.
        /// </summary>
        /// <value>
        /// The custom filter preview link change profile.
        /// </value>
        public static string CustomFilterPreviewLinkChangeProfile => GetResource(TextResourceKeys.CustomFilterPreviewLinkChangeProfile);

        /// <summary>
        /// Gets the custom filter preview main filters.
        /// </summary>
        /// <value>
        /// The custom filter preview main filters.
        /// </value>
        public static string CustomFilterPreviewMainFilters => GetResource(TextResourceKeys.CustomFilterPreviewMainFilters);

        /// <summary>
        /// Gets the custom filter preview advance pre selection filters.
        /// </summary>
        /// <value>
        /// The custom filter preview advance pre selection filters.
        /// </value>
        public static string CustomFilterPreviewAdvancePreSelectionFilters => GetResource(TextResourceKeys.CustomFilterPreviewAdvancePreSelectionFilters);

        /// <summary>
        /// Gets the custom filter preview change owner link.
        /// </summary>
        /// <value>
        /// The custom filter preview change owner link.
        /// </value>
        public static string CustomFilterPreviewChangeOwnerLink => GetResource(TextResourceKeys.CustomFilterPreviewChangeOwnerLink);

        /// <summary>
        /// Gets the header of send newsletter pop up.
        /// </summary>
        /// <value>
        /// The header of send newsletter pop up.
        /// </value>
        public static string SendNewsletterHeader => GetResource(TextResourceKeys.SendNewsletterHeader);

        /// <summary>
        /// Gets the label of last sent newsletter in send newsletter pop up.
        /// </summary>
        /// <value>
        /// The label of last sent newsletter in send newsletter pop up.
        /// </value>
        public static string SendNewsletterLastSentNewsletter => GetResource(TextResourceKeys.SendNewsletterLastSentNewsletter);

        /// <summary>
        /// Gets the label of recipients in send newsletter pop up.
        /// </summary>
        /// <value>
        /// The label of recipients in send newsletter pop up.
        /// </value>
        public static string SendNewsletterMailingList => GetResource(TextResourceKeys.SendNewsletterMailingList);

        /// <summary>
        /// Gets the UI text for Preview text
        /// </summary>
        /// <value>
        /// The UI text for Preview text
        /// </value>
        public static string Preview => GetResource(TextResourceKeys.Preview);

        /// <summary>
        /// Gets the law browser law date main.
        /// </summary>
        /// <value>
        /// The law browser law date main.
        /// </value>
        public static string LawBrowserLawDateMain => GetResource(TextResourceKeys.LawBrowserLawDateMain);

        /// <summary>
        /// Gets the law browser law date sub.
        /// </summary>
        /// <value>
        /// The law browser law date sub.
        /// </value>
        public static string LawBrowserLawDateSub => GetResource(TextResourceKeys.LawBrowserLawDateSub);

        /// <summary>
        /// Gets the law browser tree panel title.
        /// </summary>
        /// <value>
        /// The law browser tree panel title.
        /// </value>
        public static string LawBrowserTreePanelTitle => GetResource(TextResourceKeys.LawBrowserTreePanelTitle);

        /// <summary>
        /// Gets the law browser back to search.
        /// </summary>
        /// <value>
        /// The law browser back to search.
        /// </value>
        public static string LawBrowserBackToSearch => GetResource(TextResourceKeys.LawBrowserBackToSearch);

        /// <summary>
        /// Gets the tooltip for listing icon.
        /// </summary>
        /// <value>
        /// The tooltip for listing icon.
        /// </value>
        public static string LawBrowserTooltipListing => GetResource(TextResourceKeys.LawBrowserTooltipListing);

        /// <summary>
        /// Gets the tooltip for read view icon.
        /// </summary>
        /// <value>
        /// The tooltip for read view icon.
        /// </value>
        public static string LawBrowserTooltipReadView => GetResource(TextResourceKeys.LawBrowserTooltipReadView);

        /// <summary>
        /// Gets the sso user password generation pop header.
        /// </summary>
        /// <value>
        /// The sso user password generation pop header.
        /// </value>
        public static string SsoUserPasswordGenerationPopHeader => GetResource(TextResourceKeys.SsoUserPasswordGenerationPopHeader);

        /// <summary>
        /// Gets the change password.
        /// </summary>
        /// <value>
        /// The change password.
        /// </value>
        public static string ChangePassword => GetResource(TextResourceKeys.ChangePassword);

        /// <summary>
        /// Gets the newsletter distribution header.
        /// </summary>
        /// <value>
        /// The newsletter distribution header.
        /// </value>
        public static string NewsletterDistributionHeader => GetResource(TextResourceKeys.NewsletterDistributionHeader);

        /// <summary>
        /// Gets the newsletter add recipient help text.
        /// </summary>
        /// <value>
        /// The newsletter add recipient help text.
        /// </value>
        public static string NewsletterAddRecipientHelpText => GetResource(TextResourceKeys.NewsletterAddRecipientHelpText);

        /// <summary>
        /// Gets the newsletter add external recipient placeholder.
        /// </summary>
        /// <value>
        /// The newsletter add external recipient placeholder.
        /// </value>
        public static string NewsletterAddExternalRecipientPlaceholder => GetResource(TextResourceKeys.NewsletterAddExternalRecipientPlaceholder);

        /// <summary>
        /// Gets the admin email placeholder page title.
        /// </summary>
        /// <value>
        /// The email placeholder admin page title.
        /// </value>
        public static string AdminEmailPlaceholderPageTitle => GetResource(TextResourceKeys.AdminEmailPlaceholderPageTitle);

        /// <summary>
        /// Gets the subject.
        /// </summary>
        /// <value>
        /// The subject.
        /// </value>
        public static string Subject => GetResource(TextResourceKeys.Subject);

        /// <summary>
        /// Gets the admin email template preview.
        /// </summary>
        /// <value>
        /// The admin email template preview.
        /// </value>
        public static string AdminEmailTemplatePreview => GetResource(TextResourceKeys.AdminEmailTemplatePreview);

        /// <summary>
        /// Gets the admin email template page title.
        /// </summary>
        /// <value>
        /// The admin email template page title.
        /// </value>
        public static string AdminEmailTemplatePageTitle => GetResource(TextResourceKeys.AdminEmailTemplatePageTitle);

        /// <summary>
        /// Gets the admin news selected roles.
        /// </summary>
        /// <value>
        /// The admin news selected roles.
        /// </value>
        public static string AdminNewsSelectedRoles => GetResource(TextResourceKeys.AdminNewsSelectedRoles);

        /// <summary>
        /// Gets the local presentation read mode.
        /// </summary>
        /// <value>
        /// The local presentation read mode.
        /// </value>
        public static string LocalPresentationReadMode => GetResource(TextResourceKeys.LocalPresentationReadMode);

        /// <summary>
        /// Gets the local presentation close read mode.
        /// </summary>
        /// <value>
        /// The local presentation close read mode.
        /// </value>
        public static string LocalPresentationCloseReadMode => GetResource(TextResourceKeys.LocalPresentationCloseReadMode);

        /// <summary>
        /// Gets the size of the local presentation small font.
        /// </summary>
        /// <value>
        /// The size of the local presentation small font.
        /// </value>
        public static string LocalPresentationSmallFontSize => GetResource(TextResourceKeys.LocalPresentationSmallFontSize);

        /// <summary>
        /// Gets the size of the local presentation large font.
        /// </summary>
        /// <value>
        /// The size of the local presentation large font.
        /// </value>
        public static string LocalPresentationLargeFontSize => GetResource(TextResourceKeys.LocalPresentationLargeFontSize);

        /// <summary>
        /// Gets the size of the local presentation extra large font.
        /// </summary>
        /// <value>
        /// The size of the local presentation extra large font.
        /// </value>
        public static string LocalPresentationExtraLargeFontSize => GetResource(TextResourceKeys.LocalPresentationExtraLargeFontSize);

        /// <summary>
        /// Gets the size of the local presentation standard font.
        /// </summary>
        /// <value>
        /// The size of the local presentation standard font.
        /// </value>
        public static string LocalPresentationStandardFontSize => GetResource(TextResourceKeys.LocalPresentationStandardFontSize);

        /// <summary>
        /// Gets the size of the local presentation text.
        /// </summary>
        /// <value>
        /// The size of the local presentation text.
        /// </value>
        public static string LocalPresentationTextSize => GetResource(TextResourceKeys.LocalPresentationTextSize);

        /// <summary>
        /// Gets the local presentation browser mode.
        /// </summary>
        /// <value>
        /// The local presentation browser mode.
        /// </value>
        public static string LocalPresentationBrowserMode => GetResource(TextResourceKeys.LocalPresentationBrowserMode);

        /// <summary>
        /// Gets the annotation header save.
        /// </summary>
        /// <value>
        /// The annotation header save.
        /// </value>
        public static string AnnotationHeaderSave => GetResource(TextResourceKeys.AnnotationHeaderSave);

        /// <summary>
        /// Gets the annotation header view.
        /// </summary>
        /// <value>
        /// The annotation header view.
        /// </value>
        public static string AnnotationHeaderView => GetResource(TextResourceKeys.AnnotationHeaderView);

        /// <summary>
        /// Gets the annotation header delete.
        /// </summary>
        /// <value>
        /// The annotation header delete.
        /// </value>
        public static string AnnotationHeaderDelete => GetResource(TextResourceKeys.AnnotationHeaderDelete);

        /// <summary>
        /// Gets the annotation placeholder quote.
        /// </summary>
        /// <value>
        /// The annotation placeholder quote.
        /// </value>
        public static string AnnotationPlaceholderQuote => GetResource(TextResourceKeys.AnnotationPlaceholderQuote);

        /// <summary>
        /// Gets the annotation link for.
        /// </summary>
        /// <value>
        /// The annotation link for.
        /// </value>
        public static string AnnotationLinkFor => GetResource(TextResourceKeys.AnnotationLinkFor);

        /// <summary>
        /// Gets the annotation label quote.
        /// </summary>
        /// <value>
        /// The annotation label quote.
        /// </value>
        public static string AnnotationLabelQuote => GetResource(TextResourceKeys.AnnotationLabelQuote);

        /// <summary>
        /// Gets the annotation label text.
        /// </summary>
        /// <value>
        /// The annotation label text.
        /// </value>
        public static string AnnotationLabelText => GetResource(TextResourceKeys.AnnotationLabelText);

        /// <summary>
        /// Gets the annotation button.
        /// </summary>
        /// <value>
        /// The annotation button.
        /// </value>
        public static string AnnotationButton => GetResource(TextResourceKeys.AnnotationButton);

        /// <summary>
        /// Gets the annotation tooltip annotated text.
        /// </summary>
        /// <value>
        /// The annotation tooltip annotated text.
        /// </value>
        public static string AnnotationTooltipAnnotatedText => GetResource(TextResourceKeys.AnnotationTooltipAnnotatedText);

        /// <summary>
        /// Gets the invalid email.
        /// </summary>
        /// <value>
        /// The invalid email.
        /// </value>
        public static string InvalidEmail => GetResource(TextResourceKeys.InvalidEmail);

        /// <summary>
        /// Gets the invalid phone no.
        /// </summary>
        /// <value>
        /// The invalid phone no.
        /// </value>
        public static string InvalidPhoneNo => GetResource(TextResourceKeys.InvalidPhoneNo);

        /// <summary>
        /// Gets the input validation for HTML tag.
        /// </summary>
        /// <value>
        /// The input validation for HTML tag.
        /// </value>
        public static string InputValidationForHtmlTag => GetResource(TextResourceKeys.InputValidationForHtmlTag);

        /// <summary>
        /// Gets the client side application error message.
        /// </summary>
        /// <value>
        /// The client side application error message.
        /// </value>
        public static string ClientSideApplicationErrorMessage => GetResource(TextResourceKeys.ClientSideApplicationErrorMessage);

        /// <summary>
        /// Gets the maximum length error message.
        /// </summary>
        /// <value>
        /// The maximum length error message.
        /// </value>
        public static string MaximumLengthErrorMessage => GetResource(TextResourceKeys.MaximumLengthErrorMessage);

        /// <summary>
        /// Gets the mandatory error message.
        /// </summary>
        /// <value>
        /// The mandatory error message.
        /// </value>
        public static string MandatoryErrorMessage => GetResource(TextResourceKeys.MandatoryErrorMessage);

        /// <summary>
        /// Gets the admin book contract invalid data message.
        /// </summary>
        /// <value>
        /// The admin book contract invalid data message.
        /// </value>
        public static string AdminBookContractInvalidDataMessage => GetResource(TextResourceKeys.AdminBookContractInvalidDataMessage);

        /// <summary>
        /// Gets the admin book contract invalid data sub message.
        /// </summary>
        /// <value>
        /// The admin book contract invalid data sub message.
        /// </value>
        public static string AdminBookContractInvalidDataSubMessage => GetResource(TextResourceKeys.AdminBookContractInvalidDataSubMessage);

        /// <summary>
        /// Gets the admin book contract text.
        /// </summary>
        /// <value>
        /// The admin book contract text.
        /// </value>
        public static string AdminBookContractText => GetResource(TextResourceKeys.AdminBookContractText);

        /// <summary>
        /// Gets the admin book contract from.
        /// </summary>
        /// <value>
        /// The admin book contract from.
        /// </value>
        public static string AdminBookContractFrom => GetResource(TextResourceKeys.AdminBookContractFrom);

        /// <summary>
        /// Gets the admin book contract to.
        /// </summary>
        /// <value>
        /// The admin book contract to.
        /// </value>
        public static string AdminBookContractTo => GetResource(TextResourceKeys.AdminBookContractTo);

        /// <summary>
        /// Gets the name of the site.
        /// </summary>
        /// <value>
        /// The name of the site.
        /// </value>
        public static string SiteName => GetResource(TextResourceKeys.SiteName);

        /// <summary>
        /// Gets the company detail option enable NPS dashboard.
        /// </summary>
        /// <value>
        /// The company detail option enable NPS dashboard.
        /// </value>

        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public static string CompanyDetailOptionShowNpsDashboard => GetResource(TextResourceKeys.CompanyDetailOptionShowNpsDashboard);

        /// <summary>
        /// Gets the publisher add multi email placeholder.
        /// </summary>
        /// <value>
        /// The publisher add multi email placeholder.
        /// </value>
        public static string PublisherAddMultipleEmailPlaceholder => GetResource(TextResourceKeys.PublisherAddMultipleEmailPlaceholder);

        /// <summary>
        /// Gets the admin homepagetemplate maxlimit message.
        /// </summary>
        /// <value>
        /// The admin homepagetemplate maxlimit message.
        /// </value>
        public static string AdminHomepageTemplateMaxLimitMessage => GetResource(TextResourceKeys.AdminHomepageTemplateMaxLimitMessage);

        /// <summary>
        /// Gets the library credit page text.
        /// </summary>
        /// <value>
        /// The library credit page text.
        /// </value>
        public static string LibraryCreditPageText => GetResource(TextResourceKeys.LibraryCreditPageText);

        /// <summary>
        /// Gets the library credit text.
        /// </summary>
        /// <value>
        /// The library credit text.
        /// </value>
        public static string LibraryCreditText => GetResource(TextResourceKeys.LibraryCreditText);

        /// <summary>
        /// Gets the library credit from text.
        /// </summary>
        /// <value>
        /// The library credit from text.
        /// </value>
        public static string LibraryCreditFromText => GetResource(TextResourceKeys.LibraryCreditFromText);

        /// <summary>
        /// Gets the library credit to text.
        /// </summary>
        /// <value>
        /// The library credit to text.
        /// </value>
        public static string LibraryCreditToText => GetResource(TextResourceKeys.LibraryCreditToText);

        /// <summary>
        /// Gets the library credit amount.
        /// </summary>
        /// <value>
        /// The library credit amount.
        /// </value>
        public static string LibraryCreditAmount => GetResource(TextResourceKeys.LibraryCreditAmount);

        /// <summary>
        /// Gets the library credit header text.
        /// </summary>
        /// <value>
        /// The library credit header text.
        /// </value>
        public static string LibraryCreditHeaderText => GetResource(TextResourceKeys.LibraryCreditHeaderText);

        /// <summary>
        /// Gets the library credit start date.
        /// </summary>
        /// <value>
        /// The library credit start date.
        /// </value>
        public static string LibraryCreditStartDate => GetResource(TextResourceKeys.LibraryCreditStartDate);

        /// <summary>
        /// Gets the library credit end date.
        /// </summary>
        /// <value>
        /// The library credit end date.
        /// </value>
        public static string LibraryCreditEndDate => GetResource(TextResourceKeys.LibraryCreditEndDate);

        /// <summary>
        /// Gets the library credit amount header.
        /// </summary>
        /// <value>
        /// The library credit amount header.
        /// </value>
        public static string LibraryCreditAmountHeader => GetResource(TextResourceKeys.LibraryCreditAmountHeader);

        /// <summary>
        /// Gets the library credit status.
        /// </summary>
        /// <value>
        /// The library credit status.
        /// </value>
        public static string LibraryCreditStatus => GetResource(TextResourceKeys.LibraryCreditStatus);

        /// <summary>
        /// Gets the library credit invalid data message.
        /// </summary>
        /// <value>
        /// The library credit invalid data message.
        /// </value>
        public static string LibraryCreditInvalidDataMessage => GetResource(TextResourceKeys.LibraryCreditInvalidDataMessage);

        /// <summary>
        /// Gets the library credit invalid data sub message.
        /// </summary>
        /// <value>
        /// The library credit invalid data sub message.
        /// </value>
        public static string LibraryCreditInvalidDataSubMessage => GetResource(TextResourceKeys.LibraryCreditInvalidDataSubMessage);

        /// <summary>
        /// Gets the library credit invalid end date sub message.
        /// </summary>
        /// <value>
        /// The library credit invalid end date sub message.
        /// </value>
        public static string LibraryCreditInvalidEndDateSubMessage => GetResource(TextResourceKeys.LibraryCreditInvalidEndDateSubMessage);

        /// <summary>
        /// Gets the library credit invalid amount sub message.
        /// </summary>
        /// <value>
        /// The library credit invalid amount sub message.
        /// </value>
        public static string LibraryCreditInvalidAmountSubMessage => GetResource(TextResourceKeys.LibraryCreditInvalidAmountSubMessage);

        /// <summary>
        /// The library credit manage credit
        /// </summary>
        public static string LibraryCreditManageCredit => GetResource(TextResourceKeys.LibraryCreditManageCredit);

        #endregion
    }
}