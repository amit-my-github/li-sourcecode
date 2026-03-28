using LI.Resources.Localization;
using LI.Web.Core.General;
using System.Diagnostics.CodeAnalysis;

namespace LI.Web.Core.Resources
{
    /// <summary>
    /// Text resources class
    /// </summary>
    [ExcludeFromCodeCoverage]
    public static partial class TextResources
    {
        #region Properties
        

        /// <summary>
        /// Gets the date of last change.
        /// </summary>
        /// <value>
        /// The date of last change.
        /// </value>
        public static string DateOfLastChange => GetResource(TextResourceKeys.DateOfLastChange);

        /// <summary>
        /// Gets the author.
        /// </summary>
        /// <value>
        /// The author.
        /// </value>
        public static string Author => GetResource(TextResourceKeys.Author);

        /// <summary>
        /// Gets the no access.
        /// </summary>
        /// <value>
        /// The no access.
        /// </value>
        public static string NoAccess => GetResource(TextResourceKeys.NoAccess);

        /// <summary>
        /// Gets the institution.
        /// </summary>
        /// <value>
        /// The institution.
        /// </value>
        public static string Institution => GetResource(TextResourceKeys.Institution);

        /// <summary>
        /// Gets the search navigation group publication year.
        /// </summary>
        /// <value>
        /// The search navigation group publication year.
        /// </value>
        public static string SearchNavigationGroupPublicationYear => GetResource(TextResourceKeys.SearchNavigationGroupPublicationYear);

        /// <summary>
        /// Gets the search navigation group topic.
        /// </summary>
        /// <value>
        /// The search navigation group topic.
        /// </value>
        public static string SearchNavigationGroupTopic => GetResource(TextResourceKeys.SearchNavigationGroupTopic);

        /// <summary>
        /// Gets the law area.
        /// </summary>
        /// <value>
        /// The law area.
        /// </value>
        public static string LawArea => GetResource(TextResourceKeys.LawArea);

        /// <summary>
        /// Gets the annotated.
        /// </summary>
        /// <value>
        /// The annotated.
        /// </value>
        public static string Annotated => GetResource(TextResourceKeys.Annotated);

        /// <summary>
        /// Gets the comprehensive search breadcrumb all result text.
        /// </summary>
        /// <value>
        /// The comprehensive search breadcrumb all result text.
        /// </value>
        public static string ComprehensiveSearchBreadcrumbAllResultText => GetResource(TextResourceKeys.ComprehensiveSearchBreadcrumbAllResultText);

        /// <summary>
        /// Gets the not yet active.
        /// </summary>
        /// <value>
        /// The not yet active.
        /// </value>
        public static string NotYetActive => GetResource(TextResourceKeys.NotYetActive);

        /// <summary>
        /// Gets the expired.
        /// </summary>
        /// <value>
        /// The expired.
        /// </value>
        public static string Expired => GetResource(TextResourceKeys.Expired);

        /// <summary>
        /// Gets the company setting postcode.
        /// </summary>
        /// <value>
        /// The company setting postcode.
        /// </value>
        public static string CompanySettingPostcode => GetResource(TextResourceKeys.CompanySettingPostcode);

        /// <summary>
        /// Gets the company setting contact person.
        /// </summary>
        /// <value>
        /// The company setting contact person.
        /// </value>
        public static string CompanySettingContactPerson => GetResource(TextResourceKeys.CompanySettingContactPerson);

        /// <summary>
        /// Gets the recently appeared.
        /// </summary>
        /// <value>
        /// The recently appeared.
        /// </value>
        public static string RecentlyAppeared => GetResource(TextResourceKeys.RecentlyAppeared);

        /// <summary>
        /// Gets the yes.
        /// </summary>
        /// <value>
        /// The yes.
        /// </value>
        public static string Yes => GetResource(TextResourceKeys.Yes);

        /// <summary>
        /// Gets the no.
        /// </summary>
        /// <value>
        /// The no.
        /// </value>
        public static string No => GetResource(TextResourceKeys.No);

        /// <summary>
        /// Gets the customer.
        /// </summary>
        /// <value>
        /// The customer.
        /// </value>
        public static string Customer => GetResource(TextResourceKeys.Customer);

        /// <summary>
        /// Gets the admin user visit all department.
        /// </summary>
        /// <value>
        /// The admin user visit all department.
        /// </value>
        public static string AdminUserVisitAllDepartment => GetResource(TextResourceKeys.AdminUserVisitAllDepartment);

        /// <summary>
        /// Gets the references.
        /// </summary>
        /// <value>
        /// The references.
        /// </value>
        public static string References => GetResource(TextResourceKeys.References);

        /// <summary>
        /// Gets the admin source usage header.
        /// </summary>
        /// <value>
        /// The admin source usage header.
        /// </value>
        public static string AdminSourceUsageHeader => GetResource(TextResourceKeys.AdminSourceUsageHeader);

        /// <summary>
        /// Gets the admin source usage all department.
        /// </summary>
        /// <value>
        /// The admin source usage all department.
        /// </value>
        public static string AdminSourceUsageAllDepartment => GetResource(TextResourceKeys.AdminSourceUsageAllDepartment);

        /// <summary>
        /// Gets the source.
        /// </summary>
        /// <value>
        /// The source.
        /// </value>
        public static string Source => GetResource(TextResourceKeys.Source);

        /// <summary>
        /// Gets the city.
        /// </summary>
        /// <value>
        /// The city.
        /// </value>
        public static string City => GetResource(TextResourceKeys.City);

        /// <summary>
        /// Gets the publisher.
        /// </summary>
        /// <value>
        /// The publisher.
        /// </value>
        public static string Publisher => GetResource(TextResourceKeys.Publisher);

        /// <summary>
        /// Gets the company.
        /// </summary>
        /// <value>
        /// The company.
        /// </value>
        public static string Company => GetResource(TextResourceKeys.Company);

        /// <summary>
        /// Gets the category.
        /// </summary>
        /// <value>
        /// The category.
        /// </value>
        public static string Category => GetResource(TextResourceKeys.Category);

        /// <summary>
        /// Gets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public static string Status => GetResource(TextResourceKeys.Status);

        /// <summary>
        /// Gets the admin homepage template apply template message.
        /// </summary>
        /// <value>
        /// The admin homepage template apply template message.
        /// </value>
        public static string AdminHomepageTemplateApplyTemplateMessage => GetResource(TextResourceKeys.AdminHomepageTemplateApplyTemplateMessage);

        /// <summary>
        /// Gets the admin homepage template apply layout template.
        /// </summary>
        /// <value>
        /// The admin homepage template apply layout template.
        /// </value>
        public static string AdminHomepageTemplateApplyLayoutTemplate => GetResource(TextResourceKeys.AdminHomepageTemplateApplyLayoutTemplate);

        /// <summary>
        /// Gets the admin homepage template add item to template.
        /// </summary>
        /// <value>
        /// The admin homepage template add item to template.
        /// </value>
        public static string AdminHomepageTemplateAddItemToTemplate => GetResource(TextResourceKeys.AdminHomepageTemplateAddItemToTemplate);

        /// <summary>
        /// Gets the admin homepage template apply template.
        /// </summary>
        /// <value>
        /// The admin homepage template apply template.
        /// </value>
        public static string AdminHomepageTemplateApplyTemplate => GetResource(TextResourceKeys.AdminHomepageTemplateApplyTemplate);

        /// <summary>
        /// Gets the admin homepage pass the template apply.
        /// </summary>
        /// <value>
        /// The admin homepage pass template apply.
        /// </value>
        public static string AdminHomepageTemplatePassApplyTemplate => GetResource(TextResourceKeys.AdminHomepageTemplatePassApplyTemplate);

        /// <summary>
        /// Gets the name of the user export report.
        /// </summary>
        /// <value>
        /// The name of the user export report.
        /// </value>
        public static string UserExportReportName => GetResource(TextResourceKeys.UserExportReportName);

        /// <summary>
        /// Gets the source usage export report segment header.
        /// </summary>
        /// <value>
        /// The source usage export report segment header.
        /// </value>
        public static string UserVisitExportReportSegmentHeader => GetResource(TextResourceKeys.UserVisitExportReportSegmentHeader);

        /// <summary>
        /// Gets the customer pilot.
        /// </summary>
        /// <value>
        /// The customer pilot.
        /// </value>
        public static string CustomerPilot => GetResource(TextResourceKeys.CustomerPilot);

        /// <summary>
        /// Gets the internal pilot.
        /// </summary>
        /// <value>
        /// The internal pilot.
        /// </value>
        public static string InternalPilot => GetResource(TextResourceKeys.InternalPilot);

        /// <summary>
        /// Gets the admin digibieb publisher.
        /// </summary>
        /// <value>
        /// The admin digibieb publisher.
        /// </value>
        public static string AdminDigibiebPublisher => GetResource(TextResourceKeys.AdminDigibiebPublisher);

        /// <summary>
        /// Gets the admin digibieb title.
        /// </summary>
        /// <value>
        /// The admin digibieb title.
        /// </value>
        public static string AdminDigibiebTitle => GetResource(TextResourceKeys.AdminDigibiebTitle);

        /// <summary>
        /// Gets the admin digibieb author.
        /// </summary>
        /// <value>
        /// The admin digibieb author.
        /// </value>
        public static string AdminDigibiebAuthor => GetResource(TextResourceKeys.AdminDigibiebAuthor);

        /// <summary>
        /// Gets the admin digibieb isbn.
        /// </summary>
        /// <value>
        /// The admin digibieb isbn.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        public static string AdminDigibiebIsbn => GetResource(TextResourceKeys.AdminDigibiebIsbn);

        /// <summary>
        /// Gets the admin digibieb license.
        /// </summary>
        /// <value>
        /// The admin digibieb license.
        /// </value>
        public static string AdminDigibiebLicense => GetResource(TextResourceKeys.AdminDigibiebLicense);

        /// <summary>
        /// Gets the admin digibieb purchased.
        /// </summary>
        /// <value>
        /// The admin digibieb purchased.
        /// </value>
        public static string AdminDigibiebPurchased => GetResource(TextResourceKeys.AdminDigibiebPurchased);

        /// <summary>
        /// Gets the name of the admin digibieb export report.
        /// </summary>
        /// <value>
        /// The name of the admin digibieb export report.
        /// </value>
        public static string AdminDigibiebExportReportName => GetResource(TextResourceKeys.AdminDigibiebExportReportName);

        /// <summary>
        /// Gets the administrator digibieb book.
        /// </summary>
        /// <value>
        /// The administrator digibieb book.
        /// </value>
        public static string AdministratorDigibiebBook => GetResource(TextResourceKeys.AdministratorDigibiebBook);

        /// <summary>
        /// Gets the admin digibieb last week.
        /// </summary>
        /// <value>
        /// The admin digibieb last week.
        /// </value>
        public static string AdminDigibiebLastWeek => GetResource(TextResourceKeys.AdminDigibiebLastWeek);

        /// <summary>
        /// Gets the administrator digibieb last month.
        /// </summary>
        /// <value>
        /// The administrator digibieb last month.
        /// </value>
        public static string AdminDigibiebLastMonth => GetResource(TextResourceKeys.AdminDigibiebLastMonth);

        /// <summary>
        /// Gets the admin digibieb price.
        /// </summary>
        /// <value>
        /// The admin digibieb price.
        /// </value>
        public static string AdminDigibiebPrice => GetResource(TextResourceKeys.AdminDigibiebPrice);

        /// <summary>
        /// Gets the book purchased report price header.
        /// </summary>
        /// <value>
        /// The book purchased report price header.
        /// </value>
        public static string SalesReportPriceHeader => GetResource(TextResourceKeys.SalesReportPriceHeader);

        /// <summary>
        /// Gets the book purchased report email header.
        /// </summary>
        /// <value>
        /// The book purchased report email header.
        /// </value>
        public static string SalesReportEmailHeader => GetResource(TextResourceKeys.SalesReportEmailHeader);

        /// <summary>
        /// Gets the type.
        /// </summary>
        /// <value>
        /// The type.
        /// </value>
        public static string Type => GetResource(TextResourceKeys.Type);

        /// <summary>
        /// Gets the custom filter preview advance pre selection filters with options.
        /// </summary>
        /// <value>
        /// The custom filter preview advance pre selection filters with options.
        /// </value>
        public static string CustomFilterPreviewAdvancePreSelectionFiltersWithOptions => GetResource(TextResourceKeys.CustomFilterPreviewAdvancePreSelectionFiltersWithOptions);

        /// <summary>
        /// Gets the label of group.
        /// </summary>
        /// <value>
        /// The label of group.
        /// </value>
        public static string Group => GetResource(TextResourceKeys.Group);

        /// <summary>
        /// Gets the none.
        /// </summary>
        /// <value>
        /// The none.
        /// </value>
        public static string None => GetResource(TextResourceKeys.None);

        /// <summary>
        /// Gets the dossier.
        /// </summary>
        /// <value>
        /// The dossier.
        /// </value>
        public static string Dossier => GetResource(TextResourceKeys.Dossier);

        /// <summary>
        /// Gets the invalid data message.
        /// </summary>
        /// <value>
        /// The invalid data message.
        /// </value>
        public static string InvalidData => GetResource(TextResourceKeys.InvalidData);

        /// <summary>
        /// Gets the validation fail message.
        /// </summary>
        /// <value>
        /// The validation fail message.
        /// </value>
        public static string ValidationFailMessage => GetResource(TextResourceKeys.ValidationFailMessage);

        /// <summary>
        /// Gets the help center steps.
        /// </summary>
        /// <value>
        /// The help center steps.
        /// </value>
        public static string HelpCenterSteps => GetResource(TextResourceKeys.HelpCenterSteps);

        /// <summary>
        /// Gets the NPS dashboard header.
        /// </summary>
        /// <value>
        /// The NPS dashboard header.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public static string NpsDashboardHeader => GetResource(TextResourceKeys.NpsDashboardHeader);

        /// <summary>
        /// Gets the NPS dashboard end date.
        /// </summary>
        /// <value>
        /// The NPS dashboard end date.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public static string NpsDashboardEndDate => GetResource(TextResourceKeys.NpsDashboardEndDate);

        /// <summary>
        /// Gets the NPS dashboard report period.
        /// </summary>
        /// <value>
        /// The NPS dashboard report period.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public static string NpsDashboardReportPeriod => GetResource(TextResourceKeys.NpsDashboardReportPeriod);

        /// <summary>
        /// Gets the NPS dashboard automatic complete message.
        /// </summary>
        /// <value>
        /// The NPS dashboard automatic complete message.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public static string NpsDashboardAutoCompleteMessage => GetResource(TextResourceKeys.NpsDashboardAutoCompleteMessage);

        /// <summary>
        /// Gets the NPS dashboard user information.
        /// </summary>
        /// <value>
        /// The NPS dashboard user information.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public static string NpsDashboardUserInfo => GetResource(TextResourceKeys.NpsDashboardUserInfo);

        /// <summary>
        /// Gets the NPS dashboard user.
        /// </summary>
        /// <value>
        /// The NPS dashboard user.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NPS")]
        public static string NpsDashboardUser => GetResource(TextResourceKeys.NpsDashboardUser);

        /// <summary>
        /// Gets the NPS dashboard user page.
        /// </summary>
        /// <value>
        /// The NPS dashboard user page.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public static string NpsDashboardUserPage => GetResource(TextResourceKeys.NpsDashboardUserPage);

        /// <summary>
        /// Gets the NPS dashboard user reason.
        /// </summary>
        /// <value>
        /// The NPS dashboard user reason.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public static string NpsDashboardUserReason => GetResource(TextResourceKeys.NpsDashboardUserReason);

        /// <summary>
        /// Gets the NPS general dashboard all time.
        /// </summary>
        /// <value>
        /// The NPS general dashboard all time.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public static string NpsGeneralDashboardAllTime => GetResource(TextResourceKeys.NpsGeneralDashboardAllTime);

        /// <summary>
        /// Gets the NPS general dashboard current month.
        /// </summary>
        /// <value>
        /// The NPS general dashboard current month.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public static string NpsGeneralDashboardCurrentMonth => GetResource(TextResourceKeys.NpsGeneralDashboardCurrentMonth);

        /// <summary>
        /// Gets the NPS general dashboard ytd.
        /// </summary>
        /// <value>
        /// The NPS general dashboard ytd.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public static string NpsGeneralDashboardYear => GetResource(TextResourceKeys.NpsGeneralDashboardYear);

        /// <summary>
        /// Gets the NPS general dashboard impressions current month.
        /// </summary>
        /// <value>
        /// The NPS general dashboard impressions current month.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public static string NpsGeneralDashboardImpressionsCurrentMonth => GetResource(TextResourceKeys.NpsGeneralDashboardImpressionsCurrentMonth);

        /// <summary>
        /// Gets the NPS general dashboard impressions ytd.
        /// </summary>
        /// <value>
        /// The NPS general dashboard impressions ytd.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public static string NpsGeneralDashboardImpressionsYear => GetResource(TextResourceKeys.NpsGeneralDashboardImpressionsYear);

        /// <summary>
        /// Gets the NPS general dashboard responses current month.
        /// </summary>
        /// <value>
        /// The NPS general dashboard responses current month.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public static string NpsGeneralDashboardResponsesCurrentMonth => GetResource(TextResourceKeys.NpsGeneralDashboardResponsesCurrentMonth);

        /// <summary>
        /// Gets the NPS general dashboard responses ytd.
        /// </summary>
        /// <value>
        /// The NPS general dashboard responses ytd.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public static string NpsGeneralDashboardResponsesYear => GetResource(TextResourceKeys.NpsGeneralDashboardResponsesYear);

        /// <summary>
        /// Gets the NPS general dashboard responses month.
        /// </summary>
        /// <value>
        /// The NPS general dashboard responses month.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public static string NpsGeneralDashboardResponsesMonth => GetResource(TextResourceKeys.NpsGeneralDashboardResponsesMonth);

        /// <summary>
        /// Gets the NPS general dashboard responses all time.
        /// </summary>
        /// <value>
        /// The NPS general dashboard responses all time.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public static string NpsGeneralDashboardResponsesAllTime => GetResource(TextResourceKeys.NpsGeneralDashboardResponsesAllTime);

        /// <summary>
        /// Gets the NPS general dashboard NPS responses ytd.
        /// </summary>
        /// <value>
        /// The NPS general dashboard NPS responses ytd.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public static string NpsGeneralDashboardNpsResponsesYear => GetResource(TextResourceKeys.NpsGeneralDashboardNpsResponsesYear);

        /// <summary>
        /// Gets the NPS general.
        /// </summary>
        /// <value>
        /// The NPS general.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public static string NpsGeneral => GetResource(TextResourceKeys.NpsGeneral);

        /// <summary>
        /// Gets the admin library no alert selected.
        /// </summary>
        /// <value>
        /// The admin library no alert selected.
        /// </value>
        public static string AdminLibraryAlertSelected => GetResource(TextResourceKeys.AdminLibraryAlertSelected);

        /// <summary>
        /// Gets the admin digibieb total library alert.
        /// </summary>
        /// <value>
        /// The admin digibieb total library alert.
        /// </value>
        public static string AdminDigibiebTotalLibraryAlert => GetResource(TextResourceKeys.AdminDigibiebTotalLibraryAlert);

        /// <summary>
        /// Gets the admin library alert.
        /// </summary>
        /// <value>
        /// The admin library alert.
        /// </value>
        public static string AdminLibraryAlert => GetResource(TextResourceKeys.AdminLibraryAlert);

        /// <summary>
        /// Gets the admin library no alert selected.
        /// </summary>
        /// <value>
        /// The admin library no alert selected.
        /// </value>
        public static string AdminLibraryNoAlertSelected => GetResource(TextResourceKeys.AdminLibraryNoAlertSelected);

        /// <summary>
        /// Gets the admin delete library alert confirmation message.
        /// </summary>
        /// <value>
        /// The admin delete library alert confirmation message.
        /// </value>
        public static string AdminDeleteLibraryAlertConfirmationMessage => GetResource(TextResourceKeys.AdminDeleteLibraryAlertConfirmationMessage);

        /// <summary>
        /// Gets the admin company publisher sso oauth information message.
        /// </summary>
        /// <value>
        /// The admin company publisher sso oauth information message.
        /// </value>
        public static string AdminCompanyPublisherSsoOAuthInfoMessage => GetResource(TextResourceKeys.AdminCompanyPublisherSsoOAuthInfoMessage);

        /// <summary>
        /// Gets the size of the NPS dashboard user page.
        /// </summary>
        /// <value>
        /// The size of the NPS dashboard user page.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public static string NpsDashboardUserPageSize => GetResource(TextResourceKeys.NpsDashboardUserPageSize);

        /// <summary>
        /// Gets the NPS dashboard record not found.
        /// </summary>
        /// <value>
        /// The NPS dashboard record not found.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public static string NpsDashboardRecordNotFound => GetResource(TextResourceKeys.NpsDashboardRecordNotFound);

        /// <summary>
        /// Gets the admin digibieb purchased all in.
        /// </summary>
        /// <value>
        /// The admin digibieb purchased all in.
        /// </value>
        public static string AdminDigibiebPurchasedAllIn => GetResource(TextResourceKeys.AdminDigibiebPurchasedAllIn);

        /// <summary>
        /// Gets the edition.
        /// </summary>
        /// <value>
        /// The edition.
        /// </value>
        public static string Edition => GetResource(TextResourceKeys.Edition);

        /// <summary>
        /// Gets the isbn13.
        /// </summary>
        /// <value>
        /// The isbn13.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        public static string Isbn13 => GetResource(TextResourceKeys.Isbn13);

        /// <summary>
        /// Gets the remarks.
        /// </summary>
        /// <value>
        /// The remarks.
        /// </value>
        public static string Remarks => GetResource(TextResourceKeys.Remarks);

        /// <summary>
        /// Gets the summary.
        /// </summary>
        /// <value>
        /// The summary.
        /// </value>
        public static string Summary => GetResource(TextResourceKeys.Summary);

        /// <summary>
        /// Gets the place code.
        /// </summary>
        /// <value>
        /// The place code.
        /// </value>
        public static string PlaceCode => GetResource(TextResourceKeys.PlaceCode);

        /// <summary>
        /// Gets the material.
        /// </summary>
        /// <value>
        /// The material.
        /// </value>
        public static string Material => GetResource(TextResourceKeys.Material);

        /// <summary>
        /// Gets the location.
        /// </summary>
        /// <value>
        /// The location.
        /// </value>
        public static string Location => GetResource(TextResourceKeys.Location);

        /// <summary>
        /// Gets the administrator add catalog.
        /// </summary>
        /// <value>
        /// The administrator add catalog.
        /// </value>
        public static string AdministratorAddCatalog => GetResource(TextResourceKeys.AdministratorAddCatalog);

        /// <summary>
        /// Gets the administrator edit catalog.
        /// </summary>
        /// <value>
        /// The administrator edit catalog.
        /// </value>
        public static string AdministratorEditCatalog => GetResource(TextResourceKeys.AdministratorEditCatalog);

        /// <summary>
        /// Gets the administrator catalog details.
        /// </summary>
        /// <value>
        /// The administrator catalog details.
        /// </value>
        public static string AdministratorCatalogDetails => GetResource(TextResourceKeys.AdministratorCatalogDetails);

        /// <summary>
        /// Gets the cover image.
        /// </summary>
        /// <value>
        /// The cover image.
        /// </value>
        public static string CoverImage => GetResource(TextResourceKeys.CoverImage);

        /// <summary>
        /// Gets the allowed image files.
        /// </summary>
        /// <value>
        /// The allowed image files.
        /// </value>
        public static string AllowedImageFiles => GetResource(TextResourceKeys.AllowedImageFiles);

        /// <summary>
        /// Gets the allowed internal content files.
        /// </summary>
        /// <value>
        /// The allowed internal content files.
        /// </value>
        public static string AllowedInternalContentFiles => GetResource(TextResourceKeys.AllowedInternalContentFiles);

        /// <summary>
        /// Gets the NPS dashboard promoters.
        /// </summary>
        /// <value>
        /// The NPS dashboard promoters.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public static string NpsDashboardPromoters => GetResource(TextResourceKeys.NpsDashboardPromoters);

        /// <summary>
        /// Gets the NPS dashboard passives.
        /// </summary>
        /// <value>
        /// The NPS dashboard passives.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public static string NpsDashboardPassives => GetResource(TextResourceKeys.NpsDashboardPassives);

        /// <summary>
        /// Gets the NPS dashboard detractors.
        /// </summary>
        /// <value>
        /// The NPS dashboard detractors.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public static string NpsDashboardDetractors => GetResource(TextResourceKeys.NpsDashboardDetractors);

        /// <summary>
        /// Gets the NPS dashboard impressions.
        /// </summary>
        /// <value>
        /// The NPS dashboard impressions.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public static string NpsDashboardImpressions => GetResource(TextResourceKeys.NpsDashboardImpressions);

        /// <summary>
        /// Gets the NPS dashboard impressions responses.
        /// </summary>
        /// <value>
        /// The NPS dashboard impressions responses.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public static string NpsDashboardImpressionsResponses => GetResource(TextResourceKeys.NpsDashboardImpressionsResponses);

        /// <summary>
        /// Gets the NPS dashboard responses.
        /// </summary>
        /// <value>
        /// The NPS dashboard responses.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public static string NpsDashboardResponses => GetResource(TextResourceKeys.NpsDashboardResponses);

        /// <summary>
        /// Gets the company not selected.
        /// </summary>
        /// <value>
        /// The company not selected.
        /// </value>
        public static string CompanyNotSelected => GetResource(TextResourceKeys.CompanyNotSelected);

        /// <summary>
        /// Gets the NPS dashboard response rate.
        /// </summary>
        /// <value>
        /// The NPS dashboard response rate.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public static string NpsDashboardResponseRate => GetResource(TextResourceKeys.NpsDashboardResponseRate);

        /// <summary>
        /// Gets the NPS dashboard general statistics message.
        /// </summary>
        /// <value>
        /// The NPS dashboard general statistics message.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public static string NpsDashboardGeneralStatisticsMessage => GetResource(TextResourceKeys.NpsDashboardGeneralStatisticsMessage);

        /// <summary>
        /// Gets the NPS dashboard company statistics message.
        /// </summary>
        /// <value>
        /// The NPS dashboard company statistics message.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public static string NpsDashboardCompanyStatisticsMessage => GetResource(TextResourceKeys.NpsDashboardCompanyStatisticsMessage);

        ///<summary>
        /// Gets the source access rights change mailing report file name prefix.
        /// </summary>
        /// <value>
        /// The source access rights change mailing report file name prefix.
        /// </value>
        public static string SourceAccessRightsChangeMailingReportFileNamePrefix => GetResource(TextResourceKeys.SourceAccessRightsChangeMailingReportFileNamePrefix);

        /// <summary>
        /// Gets the extend license access denied message.
        /// </summary>
        /// <value>
        /// The extend license access denied message.
        /// </value>
        public static string ExtendLicenseAccessDeniedMessage => GetResource(TextResourceKeys.ExtendLicenseAccessDeniedMessage);


        /// <summary>
        /// Gets the extend license publisher mail message.
        /// </summary>
        /// <value>
        /// The extend license publisher mail message.
        /// </value>
        public static string ExtendLicensePublisherMailMessage => GetResource(TextResourceKeys.ExtendLicensePublisherMailMessage);


        /// <summary>
        /// Gets the extend license access code not available message.
        /// </summary>
        /// <value>
        /// The extend license access code not available message.
        /// </value>
        public static string ExtendLicenseAccessCodeNotAvailableMessage => GetResource(TextResourceKeys.ExtendLicenseAccessCodeNotAvailableMessage);

        /// <summary>
        /// Gets the admin digibieb order credit message.
        /// </summary>
        /// <value>
        /// The admin digibieb order credit message.
        /// </value>
        public static string AdminDigibiebOrderCreditMessage => GetResource(TextResourceKeys.AdminDigibiebOrderCreditMessage);

        /// <summary>
        /// Gets the remaining library credit.
        /// </summary>
        /// <value>
        /// The remaining library credit.
        /// </value>
        public static string RemainingLibraryCredit => GetResource(TextResourceKeys.RemainingLibraryCredit);

        /// <summary>
        /// Gets the sales report transaction type header.
        /// </summary>
        /// <value>
        /// The sales report transaction type header.
        /// </value>
        public static string SalesReportTransactionTypeHeader => GetResource(TextResourceKeys.SalesReportTransactionTypeHeader);

        /// <summary>
        /// Gets the admin digibieb total amount.
        /// </summary>
        /// <value>
        /// The admin digibieb total amount.
        /// </value>
        public static string AdminDigibiebTotalAmount => GetResource(TextResourceKeys.AdminDigibiebTotalAmount);

        /// <summary>
        /// Gets the admin digibieb credit used.
        /// </summary>
        /// <value>
        /// The admin digibieb credit used.
        /// </value>
        public static string AdminDigibiebCreditUsed => GetResource(TextResourceKeys.AdminDigibiebCreditUsed);

        /// <summary>
        /// Gets the admin digibieb net amount.
        /// </summary>
        /// <value>
        /// The admin digibieb net amount.
        /// </value>
        public static string AdminDigibiebNetAmount => GetResource(TextResourceKeys.AdminDigibiebNetAmount);

        /// <summary>
        /// Gets the transaction type regular.
        /// </summary>
        /// <value>
        /// The transaction type regular.
        /// </value>
        public static string TransactionTypeRegular => GetResource(TextResourceKeys.TransactionTypeRegular);

        /// <summary>
        /// Gets the transaction type credit.
        /// </summary>
        /// <value>
        /// The transaction type credit.
        /// </value>
        public static string TransactionTypeCredit => GetResource(TextResourceKeys.TransactionTypeCredit);

        /// <summary>
        /// Gets the transaction type all in.
        /// </summary>
        /// <value>
        /// The transaction type all in.
        /// </value>
        public static string TransactionTypeAllIn => GetResource(TextResourceKeys.TransactionTypeAllIn);

        /// <summary>
        /// Gets the library book publishing status saleable.
        /// </summary>
        /// <value>
        /// The library book publishing status saleable.
        /// </value>
        public static string LibraryBookPublishingStatusSaleable => GetResource(TextResourceKeys.LibraryBookPublishingStatusSaleable);

        /// <summary>
        /// Gets the library book publishing status not saleable.
        /// </summary>
        /// <value>
        /// The library book publishing status not saleable.
        /// </value>
        public static string LibraryBookPublishingStatusNotSaleable => GetResource(TextResourceKeys.LibraryBookPublishingStatusNotSaleable);

        /// <summary>
        /// Gets the library book series number.
        /// </summary>
        /// <value>
        /// The library book series number.
        /// </value>
        public static string LibraryBookSeriesNumber => GetResource(TextResourceKeys.LibraryBookSeriesNumber);

        /// <summary>
        /// Gets the library book title text of series.
        /// </summary>
        /// <value>
        /// The library book title text of series.
        /// </value>
        public static string LibraryBookTitleTextOfSeries => GetResource(TextResourceKeys.LibraryBookTitleTextOfSeries);

        /// <summary>
        /// Gets the library book title text of book.
        /// </summary>
        /// <value>
        /// The library book title text of book.
        /// </value>
        public static string LibraryBookTitleTextOfBook => GetResource(TextResourceKeys.LibraryBookTitleTextOfBook);

        /// <summary>
        /// Gets the library book subtitle text of book.
        /// </summary>
        /// <value>
        /// The library book subtitle text of book.
        /// </value>
        public static string LibraryBookSubtitleTextOfBook => GetResource(TextResourceKeys.LibraryBookSubtitleTextOfBook);

        /// <summary>
        /// Gets the library book edition number.
        /// </summary>
        /// <value>
        /// The library book edition number.
        /// </value>
        public static string LibraryBookEditionNumber => GetResource(TextResourceKeys.LibraryBookEditionNumber);

        /// <summary>
        /// Gets the library book summary.
        /// </summary>
        /// <value>
        /// The library book summary.
        /// </value>
        public static string LibraryBookSummary => GetResource(TextResourceKeys.LibraryBookSummary);

        /// <summary>
        /// Gets the library book product number sku.
        /// </summary>
        /// <value>
        /// The library book product number sku.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sku")]
        public static string LibraryBookProductNumberSku => GetResource(TextResourceKeys.LibraryBookProductNumberSku);

        /// <summary>
        /// Gets the library book isbn.
        /// </summary>
        /// <value>
        /// The library book isbn.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        public static string LibraryBookIsbn => GetResource(TextResourceKeys.LibraryBookIsbn);

        /// <summary>
        /// Gets the name of the library book publisher.
        /// </summary>
        /// <value>
        /// The name of the library book publisher.
        /// </value>
        public static string LibraryBookPublisherName => GetResource(TextResourceKeys.LibraryBookPublisherName);

        /// <summary>
        /// Gets the library book issue year.
        /// </summary>
        /// <value>
        /// The library book issue year.
        /// </value>
        public static string LibraryBookIssueYear => GetResource(TextResourceKeys.LibraryBookIssueYear);

        /// <summary>
        /// Gets the library book publicationdate.
        /// </summary>
        /// <value>
        /// The library book publicationdate.
        /// </value>
        public static string LibraryBookPublicationDate => GetResource(TextResourceKeys.LibraryBookPublicationDate);

        /// <summary>
        /// Gets the library book city of publication.
        /// </summary>
        /// <value>
        /// The library book city of publication.
        /// </value>
        public static string LibraryBookCityOfPublication => GetResource(TextResourceKeys.LibraryBookCityOfPublication);

        /// <summary>
        /// Gets the library book law area.
        /// </summary>
        /// <value>
        /// The library book law area.
        /// </value>
        public static string LibraryBookLawArea => GetResource(TextResourceKeys.LibraryBookLawArea);

        /// <summary>
        /// Gets the library book publishing status.
        /// </summary>
        /// <value>
        /// The library book publishing status.
        /// </value>
        public static string LibraryBookPublishingStatus => GetResource(TextResourceKeys.LibraryBookPublishingStatus);

        /// <summary>
        /// Gets the name of the library book author.
        /// </summary>
        /// <value>
        /// The name of the library book author.
        /// </value>
        public static string LibraryBookAuthorName => GetResource(TextResourceKeys.LibraryBookAuthorName);

        /// <summary>
        /// Gets the library book add author.
        /// </summary>
        /// <value>
        /// The library book add author.
        /// </value>
        public static string LibraryBookAddAuthor => GetResource(TextResourceKeys.LibraryBookAddAuthor);

        /// <summary>
        /// Gets the library book cover image.
        /// </summary>
        /// <value>
        /// The library book cover image.
        /// </value>
        public static string LibraryBookCoverImage => GetResource(TextResourceKeys.LibraryBookCoverImage);

        /// <summary>
        /// Gets the library book document.
        /// </summary>
        /// <value>
        /// The library book document.
        /// </value>
        public static string LibraryBookDocument => GetResource(TextResourceKeys.LibraryBookDocument);

        /// <summary>
        /// Gets the library book pages.
        /// </summary>
        /// <value>
        /// The library book pages.
        /// </value>
        public static string LibraryBookPages => GetResource(TextResourceKeys.LibraryBookPages);

        /// <summary>
        /// Gets the library book price.
        /// </summary>
        /// <value>
        /// The library book price.
        /// </value>
        public static string LibraryBookPrice => GetResource(TextResourceKeys.LibraryBookPrice);

        /// <summary>
        /// Gets the library book cover image format validation message.
        /// </summary>
        /// <value>
        /// The library book cover image format validation message.
        /// </value>
        public static string LibraryBookCoverImageFormatValidationMessage => GetResource(TextResourceKeys.LibraryBookCoverImageFormatValidationMessage);

        /// <summary>
        /// Gets the library book document format validation message.
        /// </summary>
        /// <value>
        /// The library book document format validation message.
        /// </value>
        public static string LibraryBookDocumentFormatValidationMessage => GetResource(TextResourceKeys.LibraryBookDocumentFormatValidationMessage);

        /// <summary>
        /// Gets the library book upload warning overwrite document when isbn exist.
        /// </summary>
        /// <value>
        /// The library book upload warning overwrite document when isbn exist.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        public static string LibraryBookUploadWarningOverwriteDocumentWhenIsbnExist => GetResource(TextResourceKeys.LibraryBookUploadWarningOverwriteDocumentWhenIsbnExist);

        /// <summary>
        /// Gets the library book authors.
        /// </summary>
        /// <value>
        /// The library book authors.
        /// </value>
        public static string LibraryBookAuthors => GetResource(TextResourceKeys.LibraryBookAuthors);

        /// <summary>
        /// Gets the library book uploaded message.
        /// </summary>
        /// <value>
        /// The library book uploaded message.
        /// </value>
        public static string LibraryBookSuccessfullyUploadedMessage => GetResource(TextResourceKeys.LibraryBookSuccessfullyUploadedMessage);

        /// <summary>
        /// Gets the library book upload error message.
        /// </summary>
        /// <value>
        /// The library book upload error message.
        /// </value>
        public static string LibraryBookUploadErrorMessage => GetResource(TextResourceKeys.LibraryBookUploadErrorMessage);

        /// <summary>
        /// Gets the library book expected digits.
        /// </summary>
        /// <value>
        /// The library book expected digits.
        /// </value>
        public static string LibraryBookExpectedDigits => GetResource(TextResourceKeys.LibraryBookExpectedDigits);

        /// <summary>
        /// Gets the library book fill valid book price.
        /// </summary>
        /// <value>
        /// The library book fill valid book price.
        /// </value>
        public static string LibraryBookFillValidBookPrice => GetResource(TextResourceKeys.LibraryBookFillValidBookPrice);

        /// <summary>
        /// Gets the library book invalid knowhow web dav configuration.
        /// </summary>
        /// <value>
        /// The library book invalid knowhow web dav configuration.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Dav")]
        public static string LibraryBookInvalidKnowhowWebDavConfiguration => GetResource(TextResourceKeys.LibraryBookInvalidKnowhowWebDavConfiguration);

        /// <summary>
        /// Gets the library book incorrect book pages.
        /// </summary>
        /// <value>
        /// The library book incorrect book pages.
        /// </value>
        public static string LibraryBookIncorrectBookPages => GetResource(TextResourceKeys.LibraryBookIncorrectBookPages);

        /// <summary>
        /// Gets the library book isbn length validation message.
        /// </summary>
        /// <value>
        /// The library book isbn length validation message.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        public static string LibraryBookIsbnLengthValidationMessage => GetResource(TextResourceKeys.LibraryBookIsbnLengthValidationMessage);

        /// <summary>
        /// Gets the library book publication year validation message.
        /// </summary>
        /// <value>
        /// The library book publication year validation message.
        /// </value>
        public static string LibraryBookPublicationYearValidationMessage => GetResource(TextResourceKeys.LibraryBookPublicationYearValidationMessage);

        /// <summary>
        /// Gets the library book publication date validation message.
        /// </summary>
        /// <value>
        /// The library book publication date validation message.
        /// </value>
        public static string LibraryBookPublicationDateValidationMessage => GetResource(TextResourceKeys.LibraryBookPublicationDateValidationMessage);

        /// <summary>
        /// Gets the library book remove duplicate author details validation message.
        /// </summary>
        /// <value>
        /// The library book remove duplicate author details validation message.
        /// </value>
        public static string LibraryBookRemoveDuplicateAuthorDetailsValidationMessage => GetResource(TextResourceKeys.LibraryBookRemoveDuplicateAuthorDetailsValidationMessage);

        /// <summary>
        /// Gets the library book author required message.
        /// </summary>
        /// <value>
        /// The library book author required message.
        /// </value>
        public static string LibraryBookAuthorRequiredMessage => GetResource(TextResourceKeys.LibraryBookAuthorRequiredMessage);

        /// <summary>
        /// Gets the administrator location information.
        /// </summary>
        /// <value>
        /// The administrator location information.
        /// </value>
        public static string AdministratorLocationInformation => GetResource(TextResourceKeys.AdministratorLocationInformation);

        /// <summary>
        /// Gets the administrator catalog save message.
        /// </summary>
        /// <value>
        /// The administrator catalog save message.
        /// </value>
        public static string AdministratorCatalogSaveMessage => GetResource(TextResourceKeys.AdministratorCatalogSaveMessage);

        /// <summary>
        /// Gets the library book upload button.
        /// </summary>
        /// <value>
        /// The library book upload button.
        /// </value>
        public static string LibraryBookUploadButton => GetResource(TextResourceKeys.LibraryBookUploadButton);

        /// <summary>
        /// Gets the document open library catalog author.
        /// </summary>
        /// <value>
        /// The document open library catalog author.
        /// </value>
        public static string DocumentOpenLibraryCatalogAuthor => GetResource(TextResourceKeys.DocumentOpenLibraryCatalogAuthor);

        /// <summary>
        /// Gets the document open library catalog publisher.
        /// </summary>
        /// <value>
        /// The document open library catalog publisher.
        /// </value>
        public static string DocumentOpenLibraryCatalogPublisher => GetResource(TextResourceKeys.DocumentOpenLibraryCatalogPublisher);

        /// <summary>
        /// Gets the document open library catalog publication date.
        /// </summary>
        /// <value>
        /// The document open library catalog publication date.
        /// </value>
        public static string DocumentOpenLibraryCatalogPublicationDate => GetResource(TextResourceKeys.DocumentOpenLibraryCatalogPublicationDate);

        /// <summary>
        /// Gets the document open library catalog isbn.
        /// </summary>
        /// <value>
        /// The document open library catalog isbn.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        public static string DocumentOpenLibraryCatalogIsbn => GetResource(TextResourceKeys.DocumentOpenLibraryCatalogIsbn);

        /// <summary>
        /// Gets the document open library catalog topic.
        /// </summary>
        /// <value>
        /// The document open library catalog topic.
        /// </value>
        public static string DocumentOpenLibraryCatalogTopic => GetResource(TextResourceKeys.DocumentOpenLibraryCatalogTopic);

        /// <summary>
        /// Gets the document open library catalog law area.
        /// </summary>
        /// <value>
        /// The document open library catalog law area.
        /// </value>
        public static string DocumentOpenLibraryCatalogLawArea => GetResource(TextResourceKeys.DocumentOpenLibraryCatalogLawArea);

        /// <summary>
        /// Gets the document open library catalog place code.
        /// </summary>
        /// <value>
        /// The document open library catalog place code.
        /// </value>
        public static string DocumentOpenLibraryCatalogPlaceCode => GetResource(TextResourceKeys.DocumentOpenLibraryCatalogPlaceCode);

        /// <summary>
        /// Gets the book code.
        /// </summary>
        /// <value>
        /// The book code.
        /// </value>
        public static string BookCode => GetResource(TextResourceKeys.BookCode);

        /// <summary>
        /// Gets the document open library catalog borrow.
        /// </summary>
        /// <value>
        /// The document open library catalog borrow.
        /// </value>
        public static string DocumentOpenLibraryCatalogBorrow => GetResource(TextResourceKeys.DocumentOpenLibraryCatalogBorrow);

        /// <summary>
        /// Gets the document open library catalog check out date.
        /// </summary>
        /// <value>
        /// The document open library catalog check out date.
        /// </value>
        public static string DocumentOpenLibraryCatalogCheckoutDate => GetResource(TextResourceKeys.DocumentOpenLibraryCatalogCheckoutDate);

        /// <summary>
        /// Gets the document open library catalog check out.
        /// </summary>
        /// <value>
        /// The document open library catalog check out.
        /// </value>
        public static string DocumentOpenLibraryCatalogCheckout => GetResource(TextResourceKeys.DocumentOpenLibraryCatalogCheckout);

        /// <summary>
        /// Gets the document open library catalog check in.
        /// </summary>
        /// <value>
        /// The document open library catalog check in.
        /// </value>
        public static string DocumentOpenLibraryCatalogCheckIn => GetResource(TextResourceKeys.DocumentOpenLibraryCatalogCheckIn);

        /// <summary>
        /// Gets the library catalog book shelf note.
        /// </summary>
        /// <value>
        /// The library catalog book shelf note.
        /// </value>
        public static string LibraryCatalogBookshelfNote => GetResource(TextResourceKeys.LibraryCatalogBookshelfNote);

        /// <summary>
        /// Gets the document open library catalog lightbox header.
        /// </summary>
        /// <value>
        /// The document open library catalog lightbox header.
        /// </value>
        public static string DocumentOpenLibraryCatalogHeader => GetResource(TextResourceKeys.DocumentOpenLibraryCatalogHeader);

        /// <summary>
        /// Gets the document open library catalog lightbox message.
        /// </summary>
        /// <value>
        /// The document open library catalog lightbox message.
        /// </value>
        public static string DocumentOpenLibraryCatalogMessage => GetResource(TextResourceKeys.DocumentOpenLibraryCatalogMessage);

        /// <summary>
        /// Gets the document open library catalog user message.
        /// </summary>
        /// <value>
        /// The document open library catalog user message.
        /// </value>
        public static string DocumentOpenLibraryCatalogUserMessage => GetResource(TextResourceKeys.DocumentOpenLibraryCatalogUserMessage);

        /// <summary>
        /// Gets the document open library catalog summary.
        /// </summary>
        /// <value>
        /// The document open library catalog summary.
        /// </value>
        public static string DocumentOpenLibraryCatalogSummary => GetResource(TextResourceKeys.DocumentOpenLibraryCatalogSummary);

        /// <summary>
        /// Gets the document open library catalog material.
        /// </summary>
        /// <value>
        /// The document open library catalog material.
        /// </value>
        public static string DocumentOpenLibraryCatalogMaterial => GetResource(TextResourceKeys.DocumentOpenLibraryCatalogMaterial);

        /// <summary>
        /// Gets the document open library catalog location.
        /// </summary>
        /// <value>
        /// The document open library catalog location.
        /// </value>
        public static string DocumentOpenLibraryCatalogLocation => GetResource(TextResourceKeys.DocumentOpenLibraryCatalogLocation);

        /// <summary>
        /// Gets the document open library catalog edition.
        /// </summary>
        /// <value>
        /// The document open library catalog edition.
        /// </value>
        public static string DocumentOpenLibraryCatalogEdition => GetResource(TextResourceKeys.DocumentOpenLibraryCatalogEdition);

        /// <summary>
        /// Gets the document open library catalog PDF.
        /// </summary>
        /// <value>
        /// The document open library catalog PDF.
        /// </value>
        public static string DocumentOpenLibraryCatalogPdf => GetResource(TextResourceKeys.DocumentOpenLibraryCatalogPdf);

        /// <summary>
        /// Gets the maximum length of the administrator catalog author.
        /// </summary>
        /// <value>
        /// The maximum length of the administrator catalog author.
        /// </value>
        public static string AdministratorCatalogAuthorMaxLength => GetResource(TextResourceKeys.AdministratorCatalogAuthorMaxLength);

        /// <summary>
        /// Gets the administrator catalog save success.
        /// </summary>
        /// <value>
        /// The administrator catalog save success.
        /// </value>
        public static string AdministratorCatalogSaveSuccess => GetResource(TextResourceKeys.AdministratorCatalogSaveSuccess);

        /// <summary>
        /// Gets the administrator catalog add author message.
        /// </summary>
        /// <value>
        /// The administrator catalog add author message.
        /// </value>
        public static string AdministratorCatalogAddAuthorMessage => GetResource(TextResourceKeys.AdministratorCatalogAddAuthorMessage);

        /// <summary>
        /// Gets the administrator catalog information save success.
        /// </summary>
        /// <value>
        /// The administrator catalog information save success.
        /// </value>
        public static string AdministratorCatalogInformationSaveSuccess => GetResource(TextResourceKeys.AdministratorCatalogInformationSaveSuccess);

        /// <summary>
        /// Gets the other references to this document.
        /// </summary>
        /// <value>
        /// The other references to this document.
        /// </value>
        public static string OtherReferencesToThisDocument => GetResource(TextResourceKeys.OtherReferencesToThisDocument);

        /// <summary>
        /// Gets the dossier sort manual.
        /// </summary>
        /// <value>
        /// The dossier sort manual.
        /// </value>
        public static string DossierSortManual => GetResource(TextResourceKeys.DossierSortManual);

        /// <summary>
        /// Gets the dossier sort reverse publication date.
        /// </summary>
        /// <value>
        /// The dossier sort reverse publication date.
        /// </value>
        public static string DossierSortReversePublicationDate => GetResource(TextResourceKeys.DossierSortReversePublicationDate);

        /// <summary>
        /// Gets the dossier sort message.
        /// </summary>
        /// <value>
        /// The dossier sort message.
        /// </value>
        public static string DossierSortMessage => GetResource(TextResourceKeys.DossierSortMessage);

        /// <summary>
        /// Gets the admin company detail publisher already exist message.
        /// </summary>
        /// <value>
        /// The admin company detail publisher already exist message.
        /// </value>
        public static string AdminCompanyDetailPublisherAlreadyExistMessage => GetResource(TextResourceKeys.AdminCompanyDetailPublisherAlreadyExistMessage);

        /// <summary>
        /// Gets the administrator delete catalogs success message.
        /// </summary>
        /// <value>
        /// The administrator delete catalogs success message.
        /// </value>
        public static string AdministratorDeleteCatalogsSuccessMessage => GetResource(TextResourceKeys.AdministratorDeleteCatalogsSuccessMessage);

        /// <summary>
        /// Gets the administrator delete catalogs unauthorized or document not found error message.
        /// </summary>
        /// <value>
        /// The administrator delete catalogs unauthorized or document not found error message.
        /// </value>
        public static string AdministratorDeleteCatalogsUnauthorizedOrDocumentNotFoundErrorMessage => GetResource(TextResourceKeys.AdministratorDeleteCatalogsUnauthorizedOrDocumentNotFoundErrorMessage);

        /// <summary>
        /// Gets the dossier sort added date.
        /// </summary>
        /// <value>
        /// The dossier sort added date.
        /// </value>
        public static string DossierSortAddedDate => GetResource(TextResourceKeys.DossierSortAddedDate);

        /// <summary>
        /// Gets the dossier sorting publication date.
        /// </summary>
        /// <value>
        /// The dossier sorting publication date.
        /// </value>
        public static string DossierSortingPublicationDate => GetResource(TextResourceKeys.DossierSortingPublicationDate);

        /// <summary>
        /// Gets the dossier sorting enactment date.
        /// </summary>
        /// <value>
        /// The dossier sorting enactment date.
        /// </value>
        public static string DossierSortingEnactmentDate => GetResource(TextResourceKeys.DossierSortingEnactmentDate);


        /// <summary>
        /// Gets the admin user detail of excluded user from deactivation.
        /// </summary>
        /// <value>
        /// The admin user detail of excluded user from deactivation.
        /// </value>
        public static string AdminUserDetailExcludeUserFromDeactivation => GetResource(TextResourceKeys.AdminUserDetailExcludeUserFromDeactivation);

        /// <summary>
        /// Gets the size of the library catalog cover image.
        /// </summary>
        /// <value>
        /// The size of the library catalog cover image.
        /// </value>
        public static string LibraryCatalogCoverImageSize => GetResource(TextResourceKeys.LibraryCatalogCoverImageSize);

        /// <summary>
        /// Gets the name of the library catalog author.
        /// </summary>
        /// <value>
        /// The name of the library catalog author.
        /// </value>
        public static string LibraryCatalogAuthorName => GetResource(TextResourceKeys.LibraryCatalogAuthorName);

        /// <summary>
        /// Gets the sharing BCC to send newsletter.
        /// </summary>
        /// <value>
        /// The sharing BCC to send newsletter.
        /// </value>
        public static string SendNewsletterAddRecipientInBcc => GetResource(TextResourceKeys.SendNewsletterAddRecipientInBcc);

        /// <summary>
        /// Gets the company detail option allow to borrow library catalog.
        /// </summary>
        /// <value>
        /// The company detail option allow to borrow library catalog.
        /// </value>
        public static string CompanyDetailOptionAllowToBorrowLibraryCatalog => GetResource(TextResourceKeys.CompanyDetailOptionAllowToBorrowLibraryCatalog);

        /// <summary>
        /// Gets the size of the library book upload cover image.
        /// </summary>
        /// <value>
        /// The size of the library book upload cover image.
        /// </value>
        public static string LibraryBookUploadCoverImageSize => GetResource(TextResourceKeys.LibraryBookUploadCoverImageSize);
        
        /// <summary>
        /// Gets the save alert failure message.
        /// </summary>
        /// <value>
        /// The save alert failure message.
        /// </value>
        public static string SaveAlertFailureMessage => GetResource(TextResourceKeys.SaveAlertFailureMessage);

        /// <summary>
        /// Gets the more users.
        /// </summary>
        /// <value>
        /// The more users.
        /// </value>
        public static string AndMoreUsers => GetResource(TextResourceKeys.AndMoreUsers);

        /// <summary>
        /// Gets the culture code.
        /// </summary>
        /// <value>
        /// The culture code.
        /// </value>
        public static string CultureCode => GetResource(TextResourceKeys.CultureCode);

        /// <summary>
        /// Gets the language.
        /// </summary>
        /// <value>
        /// The language.
        /// </value>
        public static string Language => GetResource(TextResourceKeys.Language);

        /// <summary>
        /// Gets the library catalog book all available.
        /// </summary>
        /// <value>
        /// The library catalog book all available.
        /// </value>
        public static string LibraryCatalogBookAllAvailable => GetResource(TextResourceKeys.LibraryCatalogBookAllAvailable);

        /// <summary>
        /// Gets the library catalog book semi available.
        /// </summary>
        /// <value>
        /// The library catalog book semi available.
        /// </value>
        public static string LibraryCatalogBookSemiAvailable => GetResource(TextResourceKeys.LibraryCatalogBookSemiAvailable);

        /// <summary>
        /// Gets the library catalog book none available.
        /// </summary>
        /// <value>
        /// The library catalog book none available.
        /// </value>
        public static string LibraryCatalogBookNoneAvailable => GetResource(TextResourceKeys.LibraryCatalogBookNoneAvailable);

        /// <summary>
        /// The search result relevance profile
        /// </summary>
        public static string SearchResultRelevanceProfile => GetResource(TextResourceKeys.SearchResultRelevanceProfile);

        /// <summary>
        /// The text query boost function result label
        /// </summary>
        public static string TextQueryBoostFunctionResultLabel => GetResource(TextResourceKeys.TextQueryBoostFunctionResultLabel);

        /// <summary>
        /// The date boost function result label
        /// </summary>
        public static string DateBoostFunctionResultLabel => GetResource(TextResourceKeys.DateBoostFunctionResultLabel);

        /// <summary>
        /// Gets the bibliometric boost function result label.
        /// </summary>
        /// <value>
        /// The bibliometric boost function result label.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bibliometric")]
        public static string BibliometricBoostFunctionResultLabel => GetResource(TextResourceKeys.BibliometricBoostFunctionResultLabel);

        /// <summary>
        /// The preferred result ranking text
        /// </summary>
        public static string PreferredResultRankingText => GetResource(TextResourceKeys.PreferredResultRankingText);

        /// <summary>
        /// The preferred result ranking more information
        /// </summary>
        public static string PreferredResultRankingMoreInformation => GetResource(TextResourceKeys.PreferredResultRankingMoreInformation);

        /// <summary>
        /// Gets the admin topics not found.
        /// </summary>
        /// <value>
        /// The admin topics not found.
        /// </value>
        public static string AdminTopicsNotFound => GetResource(TextResourceKeys.AdminTopicsNotFound);

        /// <summary>
        /// Gets the admin company detail invalid sap identifier message.
        /// </summary>
        /// <value>
        /// The admin company detail invalid sap identifier message.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "SapId")]
        public static string AdminCompanyDetailInvalidSapIdMessage => GetResource(TextResourceKeys.AdminCompanyDetailInvalidSapIdMessage);

        /// <summary>
        /// Gets the report for li admin.
        /// </summary>
        /// <value>
        /// The report for li admin.
        /// </value>
        public static string FrontEndMenuReportsLIAdmin => GetResource(TextResourceKeys.FrontEndMenuReportsLIAdmin);

        /// <summary>
        /// Gets the li admin report title text.
        /// </summary>
        /// <value>
        /// The li admin report title text.
        /// </value>
        public static string LIAdminReportTitleText => GetResource(TextResourceKeys.LIAdminReportTitleText);

        /// <summary>
        /// Gets the li admin report tile header text.
        /// </summary>
        /// <value>
        /// The li admin report tile header text.
        /// </value>
        public static string LIAdminReportTileHeaderText => GetResource(TextResourceKeys.LIAdminReportTileHeaderText);

        /// <summary>
        /// Gets the search report description.
        /// </summary>
        /// <value>
        /// The search report description.
        /// </value>
        public static string SearchReportDescription => GetResource(TextResourceKeys.SearchReportDescription);

        /// <summary>
        /// Gets the search report main filters description.
        /// </summary>
        /// <value>
        /// The search report main filters description.
        /// </value>
        public static string SearchReportMainFiltersDescription => GetResource(TextResourceKeys.SearchReportMainFiltersDescription);

        /// <summary>
        /// Gets the search report main filters header text.
        /// </summary>
        /// <value>
        /// The search report main filters header text.
        /// </value>
        public static string SearchReportMainFiltersHeaderText => GetResource(TextResourceKeys.SearchReportMainFiltersHeaderText);

        /// <summary>
        /// Gets the search report search text filter description.
        /// </summary>
        /// <value>
        /// The search report search text filter description.
        /// </value>
        public static string SearchReportSearchTextFilterDescription => GetResource(TextResourceKeys.SearchReportSearchTextFilterDescription);

        /// <summary>
        /// Gets the search report search text filter header text.
        /// </summary>
        /// <value>
        /// The search report search text filter header text.
        /// </value>
        public static string SearchReportSearchTextFilterHeaderText => GetResource(TextResourceKeys.SearchReportSearchTextFilterHeaderText);

        /// <summary>
        /// Gets the search report total search text filter header text.
        /// </summary>
        /// <value>
        /// The search report total search text filter header text.
        /// </value>
        public static string SearchReportTotalSearchTextFilterHeaderText => GetResource(TextResourceKeys.SearchReportTotalSearchTextFilterHeaderText);

        /// <summary>
        /// Gets the period.
        /// </summary>
        /// <value>
        /// The period.
        /// </value>
        public static string Period => GetResource(TextResourceKeys.Period);

        /// <summary>
        /// Gets the search text filter current period option.
        /// </summary>
        /// <value>
        /// The search text filter current period option.
        /// </value>
        public static string SearchTextFilterCurrentPeriodOption => GetResource(TextResourceKeys.SearchTextFilterCurrentPeriodOption);

        /// <summary>
        /// Gets the search text filter previous year option.
        /// </summary>
        /// <value>
        /// The search text filter previous year option.
        /// </value>
        public static string SearchTextFilterPreviousYearOption => GetResource(TextResourceKeys.SearchTextFilterPreviousYearOption);

        /// <summary>
        /// Gets the search text filter unique user option.
        /// </summary>
        /// <value>
        /// The search text filter unique user option.
        /// </value>
        public static string SearchTextFilterUniqueUserOption => GetResource(TextResourceKeys.SearchTextFilterUniqueUserOption);

        /// <summary>
        /// Gets the email export.
        /// </summary>
        /// <value>
        /// The email export.
        /// </value>
        public static string EmailExport => GetResource(TextResourceKeys.EmailExport);

        /// <summary>
        /// Gets the search report total search segment filter header text.
        /// </summary>
        /// <value>
        /// The search report total search segment filter header text.
        /// </value>
        public static string SearchReportTotalSearchSegmentFilterHeaderText => GetResource(TextResourceKeys.SearchReportTotalSearchSegmentFilterHeaderText);

        /// <summary>
        /// Gets the search report frequent searches header text.
        /// </summary>
        /// <value>
        /// The search report frequent searches header text.
        /// </value>
        public static string SearchReportFrequentSearchesHeaderText => GetResource(TextResourceKeys.SearchReportFrequentSearchesHeaderText);

        /// <summary>
        /// Gets the display limit.
        /// </summary>
        /// <value>
        /// The display limit.
        /// </value>
        public static string DisplayLimit => GetResource(TextResourceKeys.DisplayLimit);

        /// <summary>
        /// Gets the previous period.
        /// </summary>
        /// <value>
        /// The previous period.
        /// </value>
        public static string PreviousPeriod => GetResource(TextResourceKeys.PreviousPeriod);

        /// <summary>
        /// Gets the search report text search.
        /// </summary>
        /// <value>
        /// The search report text search.
        /// </value>
        public static string SearchReportTextSearch => GetResource(TextResourceKeys.SearchReportTextSearch);

        /// <summary>
        /// Gets the search report unique user.
        /// </summary>
        /// <value>
        /// The search report unique user.
        /// </value>
        public static string SearchReportUniqueUser => GetResource(TextResourceKeys.SearchReportUniqueUser);

        /// <summary>
        /// Gets the regular.
        /// </summary>
        /// <value>
        /// The regular.
        /// </value>
        public static string Regular => GetResource(TextResourceKeys.Regular);

        /// <summary>
        /// Gets the current period.
        /// </summary>
        /// <value>
        /// The current period.
        /// </value>
        public static string CurrentPeriod => GetResource(TextResourceKeys.CurrentPeriod);

        /// <summary>
        /// Gets the report all government companies.
        /// </summary>
        /// <value>
        /// The report all government companies.
        /// </value>
        public static string ReportAllGovernmentCompanies => GetResource(TextResourceKeys.ReportAllGovernmentCompanies);

        /// <summary>
        /// Gets the user profile language selection.
        /// </summary>
        /// <value>
        /// The user profile language selection.
        /// </value>
        public static string UserProfileLanguageSelection => GetResource(TextResourceKeys.UserProfileLanguageSelection);

        /// <summary>
        /// Gets the user profile invalid language selection.
        /// </summary>
        /// <value>
        /// The user profile invalid language selection.
        /// </value>
        public static string UserProfileInvalidLanguageSelection => GetResource(TextResourceKeys.UserProfileInvalidLanguageSelection);

        /// <summary>
        /// Gets the toc tab text.
        /// </summary>
        /// <value>
        /// The toc tab text.
        /// </value>
        public static string TocTabText => GetResource(TextResourceKeys.TocTabText);

        /// <summary>
        /// Gets the result tab text.
        /// </summary>
        /// <value>
        /// The result tab text.
        /// </value>
        public static string ResultTabText => GetResource(TextResourceKeys.ResultTabText);

        /// <summary>
        /// Gets the no result found.
        /// </summary>
        /// <value>
        /// The no result found.
        /// </value>
        public static string NoResultFound => GetResource(TextResourceKeys.NoResultFound);

        /// <summary>
        /// Gets the result text.
        /// </summary>
        /// <value>
        /// The result text.
        /// </value>
        public static string ResultText => GetResource(TextResourceKeys.ResultText);

        /// <summary>
        /// Gets the results text.
        /// </summary>
        /// <value>
        /// The results text.
        /// </value>
        public static string ResultsText => GetResource(TextResourceKeys.ResultsText);

        /// <summary>
        /// Gets the search report maximum date message.
        /// </summary>
        /// <value>
        /// The search report maximum date message.
        /// </value>
        public static string SearchReportMaximumDateMessage => GetResource(TextResourceKeys.SearchReportMaximumDateMessage);

        /// <summary>
        /// Gets the company detail option allow to use document API.
        /// </summary>
        /// <value>
        /// The company detail option allow to use document API.
        /// </value>
        public static string CompanyDetailOptionAllowToUseDocumentApi => GetResource(TextResourceKeys.CompanyDetailOptionAllowToUseDocumentApi);

        /// <summary>
        /// Gets the edit bookshelf header.
        /// </summary>
        /// <value>
        /// The edit bookshelf header.
        /// </value>
        public static string EditBookshelfHeader => GetResource(TextResourceKeys.EditBookshelfHeader);

        /// <summary>
        /// Gets the edit bookshelf button to save bookshelf.
        /// </summary>
        /// <value>
        /// The edit bookshelf button to save bookshelf.
        /// </value>
        public static string EditBookshelfButtonSaveBookshelf => GetResource(TextResourceKeys.EditBookshelfButtonSaveBookshelf);
        
        /// <summary>
        /// Gets the search search multi view regular.
        /// </summary>
        /// <value>
        /// The search search multi view regular.
        /// </value>
        public static string SearchMultiviewRegular => GetResource(TextResourceKeys.SearchMultiviewRegular);

        /// <summary>
        /// Gets the search multi view large.
        /// </summary>
        /// <value>
        /// The search multi view large.
        /// </value>
        public static string SearchMultiviewLarge => GetResource(TextResourceKeys.SearchMultiviewLarge);

        /// <summary>
        /// Gets the external dossiers export file prefix.
        /// </summary>
        /// <value>
        /// The external dossiers export file prefix.
        /// </value>
        public static string ExternalDossiersExportFilePrefix => GetResource(TextResourceKeys.ExternalDossiersExportFilePrefix);

        /// <summary>
        /// Gets the alerts export file prefix.
        /// </summary>
        /// <value>
        /// The alerts export file prefix.
        /// </value>
        public static string AlertsExportFilePrefix => GetResource(TextResourceKeys.AlertsExportFilePrefix);

        /// <summary>
        /// Gets the administration export file prefix.
        /// </summary>
        /// <value>
        /// The administration export file prefix.
        /// </value>
        public static string AdministrationExportFilePrefix => GetResource(TextResourceKeys.AdministrationExportFilePrefix);

        /// <summary>
        /// Gets the dossiers export file prefix.
        /// </summary>
        /// <value>
        /// The dossiers export file prefix.
        /// </value>
        public static string DossiersExportFilePrefix => GetResource(TextResourceKeys.DossiersExportFilePrefix);

        /// <summary>
        /// Gets the invoices export file prefix.
        /// </summary>
        /// <value>
        /// The invoices export file prefix.
        /// </value>
        public static string InvoicesExportFilePrefix => GetResource(TextResourceKeys.InvoicesExportFilePrefix);

        /// <summary>
        /// Gets the select on.
        /// </summary>
        /// <value>
        /// The select on.
        /// </value>
        public static string SelectOn => GetResource(TextResourceKeys.SelectOn);

        /// <summary>
        /// Gets the admin website tour edit header text.
        /// </summary>
        /// <value>
        /// The admin website tour edit header text.
        /// </value>
        public static string AdminWebsiteTourEditHeaderText => GetResource(TextResourceKeys.AdminWebsiteTourEditHeaderText);

        /// <summary>
        /// Gets the admin digibieb submenu publisher admin customer orders.
        /// </summary>
        /// <value>
        /// The admin digibieb submenu publisher admin customer orders.
        /// </value>
        public static string AdminDigibiebSubmenuPublisherAdminCustomerOrders => GetResource(TextResourceKeys.AdminDigibiebSubmenuPublisherAdminCustomerOrders);
        
        /// <summary>
        /// Gets the admin digibieb submenu shop admin overview.
        /// </summary>
        /// <value>
        /// The admin digibieb submenu shop admin overview.
        /// </value>
        public static string AdminDigibiebSubmenuShopAdminOverview => GetResource(TextResourceKeys.AdminDigibiebSubmenuShopAdminOverview);

        /// <summary>
        /// Gets the admin digibieb submenu publisher admin my orders.
        /// </summary>
        /// <value>
        /// The admin digibieb submenu publisher admin my orders.
        /// </value>
        public static string AdminDigibiebSubmenuPublisherAdminMyOrders => GetResource(TextResourceKeys.AdminDigibiebSubmenuPublisherAdminMyOrders);

        /// <summary>
        /// Gets the automatic complete report search suggestion.
        /// </summary>
        /// <value>
        /// The automatic complete report search suggestion.
        /// </value>
        public static string AutoCompleteReportSearchSuggestion => GetResource(TextResourceKeys.AutoCompleteReportSearchSuggestion);

        /// <summary>
        /// Gets the automatic complete report total clicks chart header text.
        /// </summary>
        /// <value>
        /// The automatic complete report total clicks chart header text.
        /// </value>
        public static string AutoCompleteReportTotalClicksChartHeaderText => GetResource(TextResourceKeys.AutoCompleteReportTotalClicksChartHeaderText);

        /// <summary>
        /// Gets the automatic complete report total clicks filter header text.
        /// </summary>
        /// <value>
        /// The automatic complete report total clicks filter header text.
        /// </value>
        public static string AutoCompleteReportTotalClicksFilterHeaderText => GetResource(TextResourceKeys.AutoCompleteReportTotalClicksFilterHeaderText);

        /// <summary>
        /// Gets the report date not valid message.
        /// </summary>
        /// <value>
        /// The report date not valid message.
        /// </value>
        public static string ReportDateNotValidMessage => GetResource(TextResourceKeys.ReportDateNotValidMessage);

        /// <summary>
        /// Gets the report date difference message.
        /// </summary>
        /// <value>
        /// The report date difference message.
        /// </value>
        public static string ReportDateDifferenceMessage => GetResource(TextResourceKeys.ReportDateDifferenceMessage);

        /// <summary>
        /// Gets the report blank date message.
        /// </summary>
        /// <value>
        /// The report blank date message.
        /// </value>
        public static string ReportBlankDateMessage => GetResource(TextResourceKeys.ReportBlankDateMessage);

        /// <summary>
        /// Gets the report maximum range message.
        /// </summary>
        /// <value>
        /// The report maximum range message.
        /// </value>
        public static string ReportMaxRangeMessage => GetResource(TextResourceKeys.ReportMaxRangeMessage);

        /// <summary>
        /// Gets the user list button to email users.
        /// </summary>
        /// <value>
        /// The user list button to email users.
        /// </value>
        public static string UserListButtonEmailUsers => GetResource(TextResourceKeys.UserListButtonEmailUsers);

        /// <summary>
        /// Gets the user email header text.
        /// </summary>
        /// <value>
        /// The user email header text.
        /// </value>
        public static string UserEmailHeaderText => GetResource(TextResourceKeys.UserEmailHeaderText);

        /// <summary>
        /// Gets the user email send button.
        /// </summary>
        /// <value>
        /// The user email send button.
        /// </value>
        public static string UserEmailSendButton => GetResource(TextResourceKeys.UserEmailSendButton);

        /// <summary>
        /// Gets the user email subject.
        /// </summary>
        /// <value>
        /// The user email subject.
        /// </value>
        public static string UserEmailSubject => GetResource(TextResourceKeys.UserEmailSubject);

        /// <summary>
        /// Gets the user email text.
        /// </summary>
        /// <value>
        /// The user email text.
        /// </value>
        public static string UserEmailText => GetResource(TextResourceKeys.UserEmailText);

        /// <summary>
        /// Gets the user email subject placeholder text.
        /// </summary>
        /// <value>
        /// The user email subject placeholder text.
        /// </value>
        public static string UserEmailSubjectPlaceholderText => GetResource(TextResourceKeys.UserEmailSubjectPlaceholderText);

        /// <summary>
        /// Gets the user email sent successfully.
        /// </summary>
        /// <value>
        /// The user email sent successfully.
        /// </value>
        public static string UserEmailSentSuccessfully => GetResource(TextResourceKeys.UserEmailSentSuccessfully);

        /// <summary>
        /// Gets the user status invalid selection.
        /// </summary>
        /// <value>
        /// The user status invalid selection.
        /// </value>
        public static string UserStatusInvalidSelection => GetResource(TextResourceKeys.UserStatusInvalidSelection);

        /// <summary>
        /// </summary>
        /// <value>
        /// The automatic complete report position clicked histogram filter header text.
        /// </value>
        public static string AutoCompleteReportPositionClickedHistogramFilterHeaderText => GetResource(TextResourceKeys.AutoCompleteReportPositionClickedHistogramFilterHeaderText);

        /// <summary>
        /// Gets the automatic complete report position clicked histogram chart header text.
        /// </summary>
        /// <value>
        /// The automatic complete report position clicked histogram chart header text.
        /// </value>
        public static string AutoCompleteReportPositionClickedHistogramChartHeaderText => GetResource(TextResourceKeys.AutoCompleteReportPositionClickedHistogramChartHeaderText);

        /// <summary>
        /// Gets the user email select filter placeholder.
        /// </summary>
        /// <value>
        /// The user email select filter placeholder.
        /// </value>
        public static string UserEmailSelectFilterPlaceholder => GetResource(TextResourceKeys.UserEmailSelectFilterPlaceholder);

        /// <summary>
        /// Gets the position clicked.
        /// </summary>
        /// <value>
        /// The position clicked.
        /// </value>
        public static string PositionClicked => GetResource(TextResourceKeys.PositionClicked);

        /// <summary>
        /// Gets the URL invalid message.
        /// </summary>
        /// <value>
        /// The URL invalid message.
        /// </value>
        [SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public static string UrlInvalidMessage => GetResource(TextResourceKeys.UrlInvalidMessage);

        /// <summary>
        /// Gets the admin content api access rights.
        /// </summary>
        /// <value>
        /// The admin content api access rights.
        /// </value>
        public static string AdminContentApiAccessRights => GetResource(TextResourceKeys.AdminContentApiAccessRights);

        /// <summary>
        /// Gets the company detail option allow to use content API.
        /// </summary>
        /// <value>
        /// The company detail option allow to use content API.
        /// </value>
        public static string CompanyDetailOptionAllowToUseContentApi => GetResource(TextResourceKeys.CompanyDetailOptionAllowToUseContentApi);

        /// <summary>
        /// Gets the admin library catalog duplicate book code message.
        /// </summary>
        /// <value>
        /// The admin library catalog duplicate book code message.
        /// </value>
        public static string AdminLibraryCatalogDuplicateBookCodeMessage => GetResource(TextResourceKeys.AdminLibraryCatalogDuplicateBookCodeMessage);

        /// <summary>
        /// The admin content API access rights ip address
        /// </summary>
        public static string AdminContentApiAccessRightsIpAddress => GetResource(TextResourceKeys.AdminContentApiAccessRightsIpAddress);

        /// <summary>
        /// Gets the admin content API access rights publishers.
        /// </summary>
        /// <value>
        /// The admin content API access rights publishers.
        /// </value>
        public static string AdminContentApiAccessRightsPublishers => GetResource(TextResourceKeys.AdminContentApiAccessRightsPublishers);

        /// <summary>
        /// Gets the admin content API access rights duplicate ip address.
        /// </summary>
        /// <value>
        /// The admin content API access rights duplicate ip address.
        /// </value>
        public static string AdminContentApiAccessRightsDuplicateIpAddress => GetResource(TextResourceKeys.AdminContentApiAccessRightsDuplicateIpAddress);
        
        /// <summary>
        /// Gets the admin content API access rights ip address required.
        /// </summary>
        /// <value>
        /// The admin content API access rights ip address required.
        /// </value>
        public static string AdminContentApiAccessRightsIpAddressRequired => GetResource(TextResourceKeys.AdminContentApiAccessRightsIpAddressRequired);
        
        /// <summary>
        /// Gets the admin content API access rights invalid ip address.
        /// </summary>
        /// <value>
        /// The admin content API access rights invalid ip address.
        /// </value>
        public static string AdminContentApiAccessRightsInvalidIpAddress => GetResource(TextResourceKeys.AdminContentApiAccessRightsInvalidIpAddress);
        
        /// <summary>
        /// Gets the admin content API access rights publishers save message.
        /// </summary>
        /// <value>
        /// The admin content API access rights publishers save message.
        /// </value>
        public static string AdminContentApiAccessRightsPublishersSaveMessage => GetResource(TextResourceKeys.AdminContentApiAccessRightsPublishersSaveMessage);

        /// <summary>
        /// Gets the search report total search segment chart text.
        /// </summary>
        /// <value>
        /// The search report total search segment chart text.
        /// </value>
        public static string SearchReportTotalSearchSegmentChartText => GetResource(TextResourceKeys.SearchReportTotalSearchSegmentChartText);

        /// <summary>
        /// Gets the admin content API access rights ip address save message.
        /// </summary>
        /// <value>
        /// The admin content API access rights ip address save message.
        /// </value>
        public static string AdminContentApiAccessRightsIpAddressSaveMessage => GetResource(TextResourceKeys.AdminContentApiAccessRightsIpAddressSaveMessage);

        /// <summary>
        /// Gets the website tour title main page.
        /// </summary>
        /// <value>
        /// The website tour title main page.
        /// </value>

        public static string WebsiteTourTitleMainPage => GetResource(TextResourceKeys.WebsiteTourTitleMainPage);

        /// <summary>
        /// Gets the website tour title tour overview.
        /// </summary>
        /// <value>
        /// The website tour title tour overview.
        /// </value>
        public static string WebsiteTourTitleTourOverview => GetResource(TextResourceKeys.WebsiteTourTitleTourOverview);

        /// <summary>
        /// Gets the website tour title search.
        /// </summary>
        /// <value>
        /// The website tour title search.
        /// </value>
        public static string WebsiteTourTitleSearch => GetResource(TextResourceKeys.WebsiteTourTitleSearch);

        /// <summary>
        /// Gets the website tour title dossiers.
        /// </summary>
        /// <value>
        /// The website tour title dossiers.
        /// </value>
        public static string WebsiteTourTitleDossiers => GetResource(TextResourceKeys.WebsiteTourTitleDossiers);

        /// <summary>
        /// Gets the website tour title alerts.
        /// </summary>
        /// <value>
        /// The website tour title alerts.
        /// </value>
        public static string WebsiteTourTitleAlerts => GetResource(TextResourceKeys.WebsiteTourTitleAlerts);

        /// <summary>
        /// Gets the website tour title advanced search.
        /// </summary>
        /// <value>
        /// The website tour title advanced search.
        /// </value>
        public static string WebsiteTourTitleAdvancedSearch => GetResource(TextResourceKeys.WebsiteTourTitleAdvancedSearch);

        /// <summary>
        /// Gets the website tour title sources.
        /// </summary>
        /// <value>
        /// The website tour title sources.
        /// </value>
        public static string WebsiteTourTitleSources => GetResource(TextResourceKeys.WebsiteTourTitleSources);

        /// <summary>
        /// Gets the website tour title personal homepage.
        /// </summary>
        /// <value>
        /// The website tour title personal homepage.
        /// </value>
        public static string WebsiteTourTitlePersonalHomepage => GetResource(TextResourceKeys.WebsiteTourTitlePersonalHomepage);

        /// <summary>
        /// Gets the website tour title newsletters.
        /// </summary>
        /// <value>
        /// The website tour title newsletters.
        /// </value>
        public static string WebsiteTourTitleNewsletters => GetResource(TextResourceKeys.WebsiteTourTitleNewsletters);

        /// <summary>
        /// Gets the website tour description main page.
        /// </summary>
        /// <value>
        /// The website tour description main page.
        /// </value>
        public static string WebsiteTourDescriptionMainPage => GetResource(TextResourceKeys.WebsiteTourDescriptionMainPage);

        /// <summary>
        /// Gets the website tour description tour overview.
        /// </summary>
        /// <value>
        /// The website tour description tour overview.
        /// </value>
        public static string WebsiteTourDescriptionTourOverview => GetResource(TextResourceKeys.WebsiteTourDescriptionTourOverview);

        /// <summary>
        /// Gets the website tour description dossiers.
        /// </summary>
        /// <value>
        /// The website tour description dossiers.
        /// </value>
        public static string WebsiteTourDescriptionDossiers => GetResource(TextResourceKeys.WebsiteTourDescriptionDossiers);

        /// <summary>
        /// Gets the website tour description search.
        /// </summary>
        /// <value>
        /// The website tour description search.
        /// </value>
        public static string WebsiteTourDescriptionSearch => GetResource(TextResourceKeys.WebsiteTourDescriptionSearch);

        /// <summary>
        /// Gets the website tour description alerts.
        /// </summary>
        /// <value>
        /// The website tour description alerts.
        /// </value>
        public static string WebsiteTourDescriptionAlerts => GetResource(TextResourceKeys.WebsiteTourDescriptionAlerts);

        /// <summary>
        /// Gets the website tour description advanced search.
        /// </summary>
        /// <value>
        /// The website tour description advanced search.
        /// </value>
        public static string WebsiteTourDescriptionAdvancedSearch => GetResource(TextResourceKeys.WebsiteTourDescriptionAdvancedSearch);

        /// <summary>
        /// Gets the website tour description sources.
        /// </summary>
        /// <value>
        /// The website tour description sources.
        /// </value>
        public static string WebsiteTourDescriptionSources => GetResource(TextResourceKeys.WebsiteTourDescriptionSources);

        /// <summary>
        /// Gets the website tour description personal homepage.
        /// </summary>
        /// <value>
        /// The website tour description personal homepage.
        /// </value>
        public static string WebsiteTourDescriptionPersonalHomepage => GetResource(TextResourceKeys.WebsiteTourDescriptionPersonalHomepage);
        
        /// <summary>
        /// Gets the website tour description newsletters.
        /// </summary>
        /// <value>
        /// The website tour description newsletters.
        /// </value>
        public static string WebsiteTourDescriptionNewsletters => GetResource(TextResourceKeys.WebsiteTourDescriptionNewsletters);

        /// <summary>       
        /// Gets the admin content API access rights publishers remove message.
        /// </summary>
        /// <value>
        /// The admin content API access rights publishers remove message.
        /// </value>
        public static string AdminContentApiAccessRightsPublishersRemoveMessage => GetResource(TextResourceKeys.AdminContentApiAccessRightsPublishersRemoveMessage);

        /// <summary>
        /// Gets the admin content API access rights ip address remove message.
        /// </summary>
        /// <value>
        /// The admin content API access rights ip address remove message.
        /// </value>
        public static string AdminContentApiAccessRightsIpAddressRemoveMessage => GetResource(TextResourceKeys.AdminContentApiAccessRightsIpAddressRemoveMessage);

        /// <summary>
        /// Gets the library catalog public home page.
        /// </summary>
        /// <value>
        /// The library catalog public home page.
        /// </value>
        public static string LibraryCatalogPublicHomepage => GetResource(TextResourceKeys.LibraryCatalogPublicHomepage);

        /// <summary>
        /// Gets the  Library catalog checkout.
        /// </summary>
        /// <value>
        /// The catalog checkout.
        /// </value>
        public static string LibraryCatalogCheckout => GetResource(TextResourceKeys.LibraryCatalogCheckout);

        /// <summary>
        /// Gets the library catalog check in.
        /// </summary>
        /// <value>
        /// The library catalog check in.
        /// </value>
        public static string LibraryCatalogCheckIn => GetResource(TextResourceKeys.LibraryCatalogCheckIn);

        /// <summary>
        /// Gets the library catalog overview.
        /// </summary>
        /// <value>
        /// The library catalog overview.
        /// </value>
        public static string LibraryCatalogOverview => GetResource(TextResourceKeys.LibraryCatalogOverview);

        /// <summary>
        /// Gets the administrator catalog checkout not available.
        /// </summary>
        /// <value>
        /// The administrator catalog checkout not available.
        /// </value>
        public static string AdministratorCatalogCheckoutNotAvailable => GetResource(TextResourceKeys.AdministratorCatalogCheckoutNotAvailable);

        /// <summary>
        /// Gets the administrator catalog checkout already taken.
        /// </summary>
        /// <value>
        /// The administrator catalog checkout already taken.
        /// </value>
        public static string AdministratorCatalogCheckoutAlreadyTaken => GetResource(TextResourceKeys.AdministratorCatalogIsAlreadyCheckedOutMessage);

        /// <summary>
        /// Gets the administrator catalog checkout success.
        /// </summary>
        /// <value>
        /// The administrator catalog checkout success.
        /// </value>
        public static string AdministratorCatalogCheckoutSuccess => GetResource(TextResourceKeys.AdministratorCatalogCheckoutSuccess);

        /// <summary>
        /// Gets the administrator catalog checkout automatic complete.
        /// </summary>
        /// <value>
        /// The administrator catalog checkout automatic complete.
        /// </value>
        public static string AdministratorCatalogCheckoutAutoComplete => GetResource(TextResourceKeys.AdministratorCatalogCheckoutAutoComplete);

        /// <summary>
        /// Gets the administrator catalog checkout select user.
        /// </summary>
        /// <value>
        /// The administrator catalog checkout select user.
        /// </value>
        public static string AdministratorCatalogCheckoutSelectUser => GetResource(TextResourceKeys.AdministratorCatalogCheckoutSelectUser);

        /// <summary>
        /// Gets the administrator catalog checkout search.
        /// </summary>
        /// <value>
        /// The administrator catalog checkout search.
        /// </value>
        public static string AdministratorCatalogCheckoutSearch => GetResource(TextResourceKeys.AdministratorCatalogCheckoutSearch);

        /// <summary>
        /// Gets the administrator catalog checkout search placeholder.
        /// </summary>
        /// <value>
        /// The administrator catalog checkout search placeholder.
        /// </value>
        public static string AdministratorCatalogCheckoutSearchPlaceholder => GetResource(TextResourceKeys.AdministratorCatalogCheckoutSearchPlaceholder);

        /// <summary>
        /// Gets the administrator catalog check in success.
        /// </summary>
        /// <value>
        /// The administrator catalog check in success.
        /// </value>
        public static string AdministratorCatalogCheckInSuccess => GetResource(TextResourceKeys.AdministratorCatalogCheckInSuccess);

        /// <summary>
        /// Gets the administrator catalog check in already given.
        /// </summary>
        /// <value>
        /// The administrator catalog check in already given.
        /// </value>
        public static string AdministratorCatalogCheckInAlreadyGiven => GetResource(TextResourceKeys.AdministratorCatalogCheckInAlreadyGiven);
      
        /// <summary>
        /// The show available editions
        /// </summary>
        public static string ShowAvailableEditions => GetResource(TextResourceKeys.ShowAvailableEditions);

        /// <summary>
        /// Gets the administrator catalog checkout automatic complete placeholder.
        /// </summary>
        /// <value>
        /// The administrator catalog checkout automatic complete placeholder.
        /// </value>
        public static string AdministratorCatalogCheckoutAutoCompletePlaceholder => GetResource(TextResourceKeys.AdministratorCatalogCheckoutAutoCompletePlaceholder);
        
        /// <summary>
        /// Gets the report back to overview.
        /// </summary>
        /// <value>
        /// The report back to overview.
        /// </value>
        public static string ReportBackToOverview => GetResource(TextResourceKeys.ReportBackToOverview);

        /// <summary>
        /// Gets the dossier's is allow deletion after newsletter sent.
        /// </summary>
        /// <value>
        /// The dossier's is allow deletion after newsletter sent.
        /// </value>
        public static string DossierIsAllowDeletionAfterNewsletterSent => GetResource(TextResourceKeys.DossierIsAllowDeletionAfterNewsletterSent);

        /// <summary>
        /// Gets the automatic complete report description.
        /// </summary>
        /// <value>
        /// The automatic complete report description.
        /// </value>
        public static string AutoCompleteReportDescription => GetResource(TextResourceKeys.AutoCompleteReportDescription);

        /// <summary>
        /// Gets the user email text required message.
        /// </summary>
        /// <value>
        /// The user email text required message.
        /// </value>
        public static string UserEmailTextRequiredMessage => GetResource(TextResourceKeys.UserEmailTextRequiredMessage);

        /// <summary>
        /// Gets the website tour description for general category.
        /// </summary>
        /// <value>
        /// The website tour description for general category.
        /// </value>
        public static string WebsiteTourDescriptionForGeneralCategory => GetResource(TextResourceKeys.WebsiteTourDescriptionForGeneralCategory);

        /// <summary>
        /// Gets the website tour description for search category.
        /// </summary>
        /// <value>
        /// The website tour description for search category.
        /// </value>
        public static string WebsiteTourDescriptionForSearchCategory => GetResource(TextResourceKeys.WebsiteTourDescriptionForSearchCategory);

        /// <summary>
        /// Gets the website tour description for sources category.
        /// </summary>
        /// <value>
        /// The website tour description for sources category.
        /// </value>
        public static string WebsiteTourDescriptionForSourcesCategory => GetResource(TextResourceKeys.WebsiteTourDescriptionForSourcesCategory);

        /// <summary>
        /// Gets the website tour description for alerts category.
        /// </summary>
        /// <value>
        /// The website tour description for alerts category.
        /// </value>
        public static string WebsiteTourDescriptionForAlertsCategory => GetResource(TextResourceKeys.WebsiteTourDescriptionForAlertsCategory);

        /// <summary>
        /// Gets the website tour description for dossiers category.
        /// </summary>
        /// <value>
        /// The website tour description for dossiers category.
        /// </value>
        public static string WebsiteTourDescriptionForDossiersCategory => GetResource(TextResourceKeys.WebsiteTourDescriptionForDossiersCategory);

        /// <summary>
        /// Gets the unique users report chart header text.
        /// </summary>
        /// <value>
        /// The unique users report chart header text.
        /// </value>
        public static string UniqueUsersReportChartHeaderText => GetResource(TextResourceKeys.UniqueUsersReportChartHeaderText);

        #endregion

        #region Methods

        /// <summary>
        /// Gets the resource.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <returns>Returns resource</returns>
        public static string GetResource(string key)
        {
            return TextResourceManager.GetResource(key, CultureManager.GetCurrentUiCultureCode());
        }

        #endregion
    }
}