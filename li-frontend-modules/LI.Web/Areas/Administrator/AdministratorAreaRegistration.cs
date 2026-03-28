using LI.Web.Infrastructure.Routing;
using System.Web.Mvc;

namespace LI.Web.Areas.Administrator
{
    /// <summary>
    /// Administrator area registration class
    /// </summary>
    public class AdministratorAreaRegistration : AreaRegistration
    {
        #region Properties

        /// <summary>
        /// Gets the name of the area to register.
        /// </summary>
        /// <returns>The name of the area to register.</returns>
        public override string AreaName
        {
            get
            {
                return "Administrator";
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Registers an area in an ASP.NET MVC application using the specified area's context information.
        /// </summary>
        /// <param name="context">Encapsulates the information that is required in order to register the area.</param>
        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.Routes.Ignore("Administrator/{controller}/Index");

            context.MapRoute(
                "Administrator_Report_LIAdmin_NpsReport",
                "Administrator/Reports/liadminreport/nps/{action}",
                new { controller = "NpsReport", action = "Index" }, new[] { "LI.Web.Areas.Administrator.Controllers.Reports" }
                );

            context.MapRoute(
                "Administrator_Report_LIAdmin_UsersReport",
                "Administrator/Reports/liadminreport/users/{action}",
                new { controller = "UsersReport", action = "Index" }, new[] { "LI.Web.Areas.Administrator.Controllers.Reports" }
                );

            context.MapRoute(
                "InternalContent_Edit_Action",
                "Administrator/InternalContent/{id}/{action}",
                new { Controller = "InternalContent", action = "Edit" },
                new { id = @"\d+", action = new RouteConstraint(RouteConstraintType.Exclude, "Index") }
            );

            context.MapRoute(
               "Administrator_Report_LIAdmin_BookshopReport",
               "Administrator/Reports/liadminreport/bookshop/{action}",
               new { controller = "BookshopReport", action = "Index" }, new[] { "LI.Web.Areas.Administrator.Controllers.Reports" }
                );

            context.MapRoute(
                "Administrator_Report_LIAdmin_CatalogUsageReport",
                "Administrator/Reports/liadminreport/catalog/{action}",
                new { controller = "CatalogUsageReport", action = "Index" }, new[] { "LI.Web.Areas.Administrator.Controllers.Reports" }
                );

            context.MapRoute(
                "Administrator_Report_LIAdmin_LibraryReport",
                "Administrator/Reports/liadminreport/library/{action}",
                new { controller = "LibraryReport", action = "Index" }, new[] { "LI.Web.Areas.Administrator.Controllers.Reports" }
                );

            context.MapRoute(
                "Administrator_Report_LIAdmin_ProductOverviewReport",
                "Administrator/Reports/liadminreport/productoverview/{action}",
                new { controller = "ProductOverviewReport", action = "Index", fromSalesReportPage = false }, new[] { "LI.Web.Areas.Administrator.Controllers.Reports" }
                );

            context.MapRoute(
                "Administrator_Report_LIAdmin_WoltersKluwerCollectionsReport",
                "Administrator/Reports/liadminreport/wolterskluwercollections/{action}",
                new { controller = "WoltersKluwerCollectionsReport", action = "Index", fromSalesReportPage = false }, new[] { "LI.Web.Areas.Administrator.Controllers.Reports" }
                );

            context.MapRoute(
                "Administrator_Report_LIAdmin_AlertOverviewReport",
                "Administrator/Reports/liadminreport/alertoverview/{action}",
                new { controller = "AlertOverviewReport", action = "Index", fromSalesReportPage = false }, new[] { "LI.Web.Areas.Administrator.Controllers.Reports" }
                );

            context.MapRoute(
                "Administrator_Report_LIAdmin_DossierOverviewReport",
                "Administrator/Reports/liadminreport/dossieroverview/{action}",
                new { controller = "DossierOverviewReport", action = "Index", fromSalesReportPage = false }, new[] { "LI.Web.Areas.Administrator.Controllers.Reports" }
                );

            context.MapRoute(
               "Administrator_Report_CompanyAdmin_SearchReport",
               "Administrator/Reports/adminreport/search/{action}",
               new { controller = "SearchReport", action = "Index", fromSalesReportPage = false }, new[] { "LI.Web.Areas.Administrator.Controllers.Reports" }
               );

            context.MapRoute(
                "Administrator_Report_CompanyAdmin_SourceUsageReport",
                "Administrator/Reports/adminreport/sourceusage/{action}",
                new { controller = "SourceUsageReport", action = "Index", fromSalesReportPage = false }, new[] { "LI.Web.Areas.Administrator.Controllers.Reports" }
                );

            context.MapRoute(
               "Administrator_Report_CompanyAdmin_WoltersKluwerCollectionsReport",
               "Administrator/Reports/adminreport/wolterskluwercollections/{action}",
               new { controller = "WoltersKluwerCollectionsReport", action = "Index", fromSalesReportPage = false }, new[] { "LI.Web.Areas.Administrator.Controllers.Reports" }
           );

            context.MapRoute(
                "Administrator_Report_CompanyAdmin_ProductOverviewReport",
                "Administrator/Reports/adminreport/productoverview/{action}",
                new { controller = "ProductOverviewReport", action = "Index", fromSalesReportPage = false }, new[] { "LI.Web.Areas.Administrator.Controllers.Reports" }
            );

            context.MapRoute(
                "Administrator_Report_CompanyAdmin_AlertOverviewReport",
                "Administrator/Reports/adminreport/alertoverview/{action}",
                new { controller = "AlertOverviewReport", action = "Index", fromSalesReportPage = false }, new[] { "LI.Web.Areas.Administrator.Controllers.Reports" }
                );

            context.MapRoute(
                "Administrator_Report_CompanyAdmin_DossierOverviewReport",
                "Administrator/Reports/adminreport/dossieroverview/{action}",
                new { controller = "DossierOverviewReport", action = "Index", fromSalesReportPage = false }, new[] { "LI.Web.Areas.Administrator.Controllers.Reports" }
                );

            context.MapRoute(
                "Administrator_Report_CompanyAdmin_Menu",
                "Administrator/Reports/adminreport/{action}",
                new { controller = "CompanyAdminReport", action = "Index" }, new[] { "LI.Web.Areas.Administrator.Controllers.Reports" }
                );

            context.MapRoute(
                "Administrator_Report_SalesReport_WoltersKluwerCollectionsReport",
                "Administrator/Reports/salesreport/wolterskluwercollections/{action}",
                new { controller = "WoltersKluwerCollectionsReport", action = "Index" , fromSalesReportPage = true }, new[] { "LI.Web.Areas.Administrator.Controllers.Reports" }
                );

            context.MapRoute(
                "Administrator_Report_SalesReport_Search",
                "Administrator/Reports/salesreport/search/{action}",
                new { controller = "SearchReport", action = "Index", fromSalesReportPage = true }, new[] { "LI.Web.Areas.Administrator.Controllers.Reports" }
                );

            context.MapRoute(
                "Administrator_Report_SourceUsageSalesReport_SourceUsageReport",
                "Administrator/Reports/salesreport/sourceusage/{action}",
                new { controller = "SourceUsageReport", action = "Index", fromSalesReportPage = true }, new[] { "LI.Web.Areas.Administrator.Controllers.Reports" }
            );

            context.MapRoute(
                "Administrator_Report_SalesReport_GeneralReport",
                "Administrator/Reports/salesreport/general/{action}",
                new { controller = "GeneralReport", action = "Index", fromSalesReportPage = true }, new[] { "LI.Web.Areas.Administrator.Controllers.Reports" }
            );

            context.MapRoute(
                "Administrator_Report_SalesReport_ProductOverviewReport",
                "Administrator/Reports/salesreport/productoverview/{action}",
                new { controller = "ProductOverviewReport", action = "Index", fromSalesReportPage = true }, new[] { "LI.Web.Areas.Administrator.Controllers.Reports" }
            );

            context.MapRoute(
                "Administrator_Report_Sales_Menu",
                "Administrator/Reports/salesreport/{action}",
                new { controller = "SalesReport", action = "Index" }, new[] { "LI.Web.Areas.Administrator.Controllers.Reports" }
            );

            context.MapRoute(
                 "Administrator_Report_LIAdmin_SourceUsageReport",
                 "Administrator/Reports/liadminreport/sourceusage/{action}",
                 new { controller = "SourceUsageReport", action = "Index", fromSalesReportPage = false }, new[] { "LI.Web.Areas.Administrator.Controllers.Reports" }
             );

            context.MapRoute(
                "Administrator_Report_LIAdmin_GeneralReport",
                "Administrator/Reports/liadminreport/general/{action}",
                new { controller = "GeneralReport", action = "Index", fromSalesReportPage = false }, new[] { "LI.Web.Areas.Administrator.Controllers.Reports" }
            );

            context.MapRoute(
                "Administrator_Report_LIAdmin_AutoComplete",
                "Administrator/Reports/liadminreport/autocomplete/{action}",
                new { controller = "AutoCompleteReport", action = "Index" }, new[] { "LI.Web.Areas.Administrator.Controllers.Reports" }
            );

            context.MapRoute(
                "Administrator_Report_LIAdmin_Search",
                "Administrator/Reports/liadminreport/search/{action}",
                new { controller = "SearchReport", action = "Index", fromSalesReportPage = false }, new[] { "LI.Web.Areas.Administrator.Controllers.Reports" }
            );

            context.MapRoute(
                "Administrator_Report_LIAdmin_Menu",
                "Administrator/Reports/liadminreport/{action}",
                new { controller = "LIAdminReport", action = "Index" }, new[] { "LI.Web.Areas.Administrator.Controllers.Reports" }
            );

            context.MapRoute(
              "Administrator_Reports_Visit",
              "Administrator/Reports/Visit",
              new { Controller = "Visit", action = "Index" }
           );

            context.MapRoute(
                "Administrator_Company_PublisherContract",
                "Administrator/Companies/{id}/Contract/{action}",
                new { Controller = "PublisherContract", action = "Index" },
                new { id = @"\d+" }
            );

            context.MapRoute(
                "Administrator_User_AccessRight_Company",
                "Administrator/Companies/{companyId}/Users/{userId}/AccessRight/{action}",
                new { Controller = "AccessRight", action = "Index" },
                new { companyId = @"\d+", userId = @"\d+" }
            );

            context.MapRoute(
                "Administrator_User_AccessRight_Individual",
                "Administrator/Companies/{companyId}/Users/{userId}/UserAccessRight/{action}",
                new { Controller = "UserAccessRight", action = "Index" },
                new { companyId = @"\d+", userId = @"\d+" }
            );

            context.MapRoute(
                "Administrator_Company_AccessRight",
                "Administrator/Companies/{companyId}/AccessRight/{action}",
                new { Controller = "AccessRight", action = "Index" },
                new { companyId = @"\d+" }
            );

            context.MapRoute(
                "Administrator_Company_DigibiebAccessRight",
                "Administrator/Companies/{companyId}/LibraryAccessRight/{action}",
                new { Controller = "LibraryAccessRight", action = "Index" },
                new { companyId = @"\d+" }
            );

            context.MapRoute(
                "Administrator_Company_ContentApiRights",
                "Administrator/Companies/{companyId}/ContentApiAccessRights/{action}",
                new { Controller = "ContentApiAccessRights", action = "Index" },
                new { companyId = @"\d+" }
            );

            context.MapRoute(
                "Administrator_User_ContentApiRights",
                "Administrator/Companies/{companyId}/ContentApiAccessRights/{action}",
                new { Controller = "ContentApiAccessRights", action = "Index" },
                new { companyId = @"\d+" }
            );

            context.MapRoute(
                "Administrator_Company_ExcludePublicSourceAccess",
                "Administrator/Companies/{companyId}/ExcludePublicSourceAccess/{action}",
                new { Controller = "ExcludePublicSourceAccess", action = "Index" },
                new { companyId = @"\d+" }
            );

            context.MapRoute(
                "Administrator_Knowhow",
                "Administrator/Companies/{id}/Knowhow",
                new { Controller = "Knowhow", action = "Index" }, new { id = @"\d+" }
            );

            context.MapRoute(
                "Administrator_HomepageTemplate",
                "Administrator/Companies/{id}/HomepageTemplate",
                new { Controller = "HomepageTemplate", action = "Index" },
                new { id = @"\d+" }
            );

            context.MapRoute(
                "AllCompany_User_Action",
                "Administrator/Users/AllCompanyUsers",
                new { Controller = "Users", action = "AllCompanyUsers" }
            );

            context.MapRoute(
                "Administrator_User_Action",
                "Administrator/Companies/{companyId}/Users/{id}/{action}",
                new { Controller = "Users", action = "Edit" },
                new { companyId = @"\d+", id = @"\d+", action = new RouteConstraint(RouteConstraintType.Exclude, "Index") }
            );

            context.MapRoute(
                "Administrator_Users",
                "Administrator/Companies/{companyId}/Users/{action}",
                new { Controller = "Users", action = "Index" },
                new { companyId = @"\d+" }
            );

            context.MapRoute(
                "Administrator_CompanyAdmin_User_AccessRight",
                "Administrator/Users/{userId}/AccessRight/{action}",
                new { Controller = "AccessRight", action = "Index" },
                new { userId = @"\d+" }
            );

            context.MapRoute(
                "CompanyAdministrator_User_Action",
                "Administrator/Users/{id}/{action}",
                new { Controller = "Users", action = "Edit" },
                new { id = @"\d+", action = new RouteConstraint(RouteConstraintType.Exclude, "Index") }
            );

            context.MapRoute(
                "Administrator_Company_Users",
                "Administrator/Users/{action}",
                new { Controller = "Users", action = "Index" }
            );

            context.MapRoute(
                "Administrator_Company_ExternalDossierApproval",
                "Administrator/Companies/{id}/ExternalDossierApproval/{action}",
                new { Controller = "ExternalDossierApproval", action = "Index" },
                new { id = @"\d+" }
            );

            context.MapRoute(
                "Companies_PublisherSso",
                "Administrator/Companies/{id}/PublisherSsoSetting/{action}",
                new { Controller = "PublisherSsoSetting", action = "Index" },
                new { id = @"\d+" }
            );

            context.MapRoute(
                "Administrator_Company_Sso",
                "Administrator/Companies/{id}/Sso/",
                new { Controller = "Sso", action = "Index" },
                new { id = @"\d+" }
            );

            context.MapRoute(
                "Administrator_Company_Action",
                "Administrator/Companies/{id}/{action}",
                new { Controller = "Companies", action = "Edit" },
                new { id = @"\d+", action = new RouteConstraint(RouteConstraintType.Exclude, "Index") }
            );

            context.MapRoute(
                "CompanyAdministrator_User_RoleAssignment",
                "Administrator/Users/{userId}/{action}",
                new { Controller = "Users", action = "RoleAssignment" },
                new { userId = @"\d+" }
            );

            context.MapRoute(
                "Administrator_User_New",
                "Administrator/Companies/{companyId}/Users/Create",
                new { Controller = "Users", action = "Create" },
                new { companyId = @"\d+" }
            );

            context.MapRoute(
                "ComapnyAdministrator_User_New",
                "Administrator/Users/Create",
                new { Controller = "Users", action = "Create" }
            );

            context.MapRoute(
                "Administrator_News",
                "Administrator/News",
                new { Controller = "News", action = "Index" }
            );

            context.MapRoute(
                "Administrator_News_Edit",
                "Administrator/News/{id}/{action}",
                new { controller = "News", action = "Edit" },
                new { id = @"\d+" }
            );

            context.MapRoute(
                "WebsiteContents_Edit",
                "Administrator/WebsiteTexts/{id}",
                new { controller = "WebsiteTexts", action = "Edit" },
                new { id = @"\d+" }
            );

            context.MapRoute(
                "EmailTemplates_Edit",
                "Administrator/EmailTemplates/{id}",
                new { controller = "EmailTemplates", action = "Edit" },
                new { id = @"\d+" }
            );

            context.MapRoute(
                "Administrator_EmailPreview",
                "Administrator/EmailTemplates/{id}/Preview",
                new { Controller = "EmailTemplates", action = "GetEmailTemplatePreview" },
                new { id = @"\d+" }
            );

            context.MapRoute(
                "Companies_Edit",
                "Administrator/Companies/{id}",
                new { controller = "Companies", action = "Edit" },
                new { id = @"\d+" }
            );

            context.MapRoute(
                "PublisherSso_Edit",
                "Administrator/PublisherSso/{id}",
                new { controller = "PublisherSso", action = "Edit" },
                new { id = @"\d+" }
            );

            context.MapRoute(
                "EmailPlaceholder_Edit",
                "Administrator/EmailPlaceholders/{id}",
                new { Controller = "EmailPlaceholders", action = "Edit" },
                new { id = @"\d+" }
            );

            context.MapRoute(
              "Administrator_HelpCenterSteps_Edit",
              "Administrator/HelpCenter/Topics/{topicId}/Subtopics/{subtopicId}/Steps/{id}",
              new { Controller = "Steps", action = "Edit" },
              new { id = @"\d+", topicId = @"\d+", subtopicId = @"\d+", action = new RouteConstraint(RouteConstraintType.Exclude, "Index") }
              );

            context.MapRoute(
               "Administrator_HelpCenterSteps_Create",
               "Administrator/HelpCenter/Topics/{topicId}/Subtopics/{subtopicId}/Steps/Create",
               new { Controller = "Steps", action = "Create" },
               new { topicId = @"\d+", subtopicId = @"\d+", action = new RouteConstraint(RouteConstraintType.Exclude, "Index") }
               );

            context.MapRoute(
                "Administrator_HelpCenterSteps",
                "Administrator/HelpCenter/Topics/{topicId}/Subtopics/{subtopicId}/Steps/{action}",
                new { Controller = "Steps", action = "Index" },
                new { topicId = @"\d+", subtopicId = @"\d+", }
                );

            context.MapRoute(
                "Administrator_Subtopics_Edit",
                "Administrator/HelpCenter/Topics/{topicId}/Subtopics/{id}",
                new { Controller = "Subtopics", action = "Edit" },
                new { topicId = @"\d+", id = @"\d+" }
            );

            context.MapRoute(
                "Administrator_Subtopics_Create",
                "Administrator/HelpCenter/Topics/{topicId}/Subtopics/Create",
                new { Controller = "Subtopics", action = "Create" },
                new { topicId = @"\d+" }
            );

            context.MapRoute(
               "Administrator_Subtopics",
               "Administrator/HelpCenter/Topics/{topicId}/Subtopics/{action}",
               new { Controller = "Subtopics", action = "Index" },
               new { topicId = @"\d+" }
               );

            context.MapRoute(
                "Administrator_Topics_Create",
                "Administrator/HelpCenter/Topics/Create",
                new { Controller = "Topics", action = "Create" }
            );

            context.MapRoute(
                "Administrator_Topics_Edit",
                "Administrator/HelpCenter/Topics/{id}",
                new { controller = "Topics", action = "Edit" },
                new { id = @"\d+" }
            );

            context.MapRoute(
                "Administrator_Topics",
                "Administrator/HelpCenter/Topics/{action}",
                new { Controller = "Topics", action = "Index" }
             );

            context.MapRoute(
                "Administrator_Reports_Dossier_Overview",
                "Administrator/Reports/DossierOverview",
                new { Controller = "DossierOverview", action = "Index" }
            );

            context.MapRoute(
                "Administrator_Reports_ApplicationUsage",
                "Administrator/Reports/ApplicationUsage",
                new { Controller = "ApplicationUsage", action = "Index" }
            );

            context.MapRoute(
                "Administrator_Reports_SourceUsage",
                "Administrator/Reports/SourceUsage",
                new { Controller = "SourceUsage", action = "Index" }
            );

            context.MapRoute(
                "Administrator_Reports_Invoice_Overview",
                "Administrator/Reports/InvoiceOverview",
                new { Controller = "InvoiceOverview", action = "Index" }
            );

            context.MapRoute(
                "Administrator_Reports_Alert_Overview",
                "Administrator/Reports/AlertOverview/{userId}",
                new { controller = "AlertOverview", action = "Index", userId = UrlParameter.Optional }
            );

            context.MapRoute(
                "Administrator_Reports_SourceAccessRightsChange_Overview",
                "Administrator/Reports/SourceAccessRightsChange",
                new { Controller = "SourceAccessRightsChange", action = "Index" }
            );

            context.MapRoute(
                "Administrator_Fallback_Setting",
                "Administrator/Settings",
                new { Controller = "Settings", action = "Index" },
                new { id = @"\d+" }
            );

            context.MapRoute(
                "Administrator_Reports_AuditTrail",
                "Administrator/Reports/AuditTrail",
                new { Controller = "AuditTrail", action = "Index" }
            );

            context.MapRoute(
                "Administrator_Reports_ExternalDossier_Overview",
                "Administrator/Reports/ExternalDossierOverview",
                new { Controller = "ExternalDossierOverview", action = "Index" }
            );

            context.MapRoute(
                "Administrator_Reports_PublicationAccess",
                "Administrator/Reports/PublicationAccess",
                new { Controller = "PublicationAccess", action = "Index" }
            );

            context.MapRoute(
                "InternalContent_reload",
                "Administrator/InternalContent/Reload/{documentid}",
                new { Controller = "InternalContent", action = "Reload" }
            );

            context.MapRoute(
                "Administrator_Reports_NPS_Dashboard",
                "Administrator/Reports/NPS",
                new { Controller = "NpsDashboard", action = "Index" }
            );

            context.MapRoute(
                "CompanyAdministrator_LibraryCatalogs_Topic",
                "Administrator/LibraryCatalogs/Topics",
                new { Controller = "LibraryCatalogs", action = "Topics" }
            );

            context.MapRoute(
                "CompanyAdministrator_LibraryCatalogs_Action",
                "Administrator/LibraryCatalogs/{id}/{action}",
                new { Controller = "LibraryCatalogs", action = "Edit" },
                new { id = @"\d+", action = new RouteConstraint(RouteConstraintType.Exclude, "Index") }
            );

            context.MapRoute(
                "Library_Catalog_CheckInPage",
                "Administrator/Library/PublicLibraryCatalogCheckIn/{action}",
                new { controller = " PublicLibraryCatalogCheckIn", action = "Index" }
            );

            context.MapRoute(
                "Library_Catalog_CheckOutPage",
                "Administrator/Library/PublicLibraryCatalogCheckOut/{action}",
                new { controller = " PublicLibraryCatalogCheckOut", action = "Index" }
            );

            context.MapRoute(
                "Library_Catalog_HomePage",
                "Administrator/Library/PublicLibraryCatalogHome/{action}",
                new { controller = " PublicLibraryCatalogHome", action = "Index" }
            );

            context.MapRoute(
                "Public_Library_Catalog_Overview",
                "Administrator/Library/PublicLibraryCatalogOverview/{action}",
                new { controller = "PublicLibraryCatalogOverview", action = "Index" }
            );

            context.MapRoute(
                "BatchJobDetail",
                "Administrator/BatchJobDetail/{id}",
                new { controller = "BatchJobDetail", action = "Index" },
                new { id = @"\d+" }
            );

            context.MapRoute(
                "BatchJobRunDetail",
                "Administrator/BatchJobDetail/{id}/Configuration",
                new { controller = "BatchJobDetail", action = "GetBatchJobConfigurationDetails" },
                new { id = @"\d+" }
            );

            context.MapRoute(
                "LibraryBillingInformation",
                "Administrator/Library/BillingInfo",
                new { controller = "Library", action = "EditBillingInformation" }
            );

            context.MapRoute(
                "Administrator_Default",
                "Administrator/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }

        #endregion
    }
}