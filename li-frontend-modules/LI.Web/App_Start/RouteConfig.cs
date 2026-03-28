using LI.Core.Common.Constants;
using LI.Web.Core.Configuration;
using System.Globalization;
using System.Web.Mvc;
using System.Web.Routing;

// ReSharper disable CheckNamespace
namespace LI.Web
// ReSharper restore CheckNamespace
{
    /// <summary>
    /// Route configuration class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1053:StaticHolderTypesShouldNotHaveConstructors")]
    public static class RouteConfig
    {
        #region Methods

        /// <summary>
        /// Registers the URL routes. Maps the specified URL route and sets default route values, constraints, and namespaces. Aids in ignoring certain routes completely.
        /// </summary>
        /// <param name="routes">The Asp.Net routing collection object</param>
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");
            routes.Ignore("Home");
            routes.Ignore("{controller}/Index");

            routes.LowercaseUrls = true;

            //NOTE: Order of routes.MapRoute is important

            routes.MapRoute(
                "Helpcenter_Steps",
                "helpCenter/topics/{topicId}/subtopics/{subtopicId}/steps/{action}",
                new { controller = "Steps", action = "Index" },
                new { topicId = @"\d+", subtopicId = @"\d+" },
                new[] { "LI.Web.Controllers.HelpCenter" }
                );

            routes.MapRoute(
                "Helpcenter_Subtopics",
                "helpCenter/topics/{topicId}/subtopics/{action}",
                new { controller = "Subtopics", action = "Index" },
                new { topicId = @"\d+" },
                new[] { "LI.Web.Controllers.HelpCenter" }
                );

            routes.MapRoute(
                "Helpcenter_Topics",
                "helpCenter/topics/{action}",
                new { controller = "Topics", action = "Index" }, new[] { "LI.Web.Controllers.HelpCenter" }
                );

            routes.MapRoute(
                "SsoLoginWithCode",
                "SsoLogin/{code}",
                new { controller = "Home", action = "SsoLogin" }, new[] { "LI.Web.Controllers" }
                );

            routes.MapRoute(
                "Send_AccountValidation_Mail",
                "SendAccountValidationMail",
                new { controller = "Home", action = "SendAccountValidationMail" }
                );

            routes.MapRoute(
                "ReplayAlertsExtendedWithSubsite",
                "{site}/ReplayAlerts/{viewid}",
                new { controller = "ReplayAlerts", action = "Index", viewid = UrlParameter.Optional },
                new { site = AppSettingManager.SubSiteCodeForUrlRouting }, new[] { "LI.Web.Controllers" }
                );

            routes.MapRoute(
                "SaveDocumentAnnotationHighlightedText",
                "DocumentAnnotationHighlightedText/Save",
                new { controller = "DocumentAnnotationHighlightedText", action = "Save" }, new[] { "LI.Web.Controllers" }
            );

            routes.MapRoute(
                "DeleteDocumentAnnotationHighlightedText",
                "DocumentAnnotationHighlightedText/Delete",
                new { controller = "DocumentAnnotationHighlightedText", action = "Delete" }, new[] { "LI.Web.Controllers" }
            );

            routes.MapRoute(
               "DocumentHighlightedText",
               "DocumentHighlightedText/{action}",
               new { controller = "DocumentAnnotationHighlightedText", action = "Index" }, new[] { "LI.Web.Controllers" }
               );

            routes.MapRoute(
                "SaveDocumentAnnotation",
                "Documents/SaveDocumentAnnotation",
                new { controller = "Documents", action = "SaveDocumentAnnotation" }, new[] { "LI.Web.Controllers" }
            );

            routes.MapRoute(
                "GetDocumentAnnotation",
                "Documents/GetDocumentAnnotation",
                new { controller = "Documents", action = "GetDocumentAnnotation" }, new[] { "LI.Web.Controllers" }
            );

            routes.MapRoute(
                "GetCheckoutId",
                "Documents/GetCheckoutId",
                new { controller = "Documents", action = "GetCheckoutId" }, new[] { "LI.Web.Controllers" }
            );

            routes.MapRoute(
                "UpdateCheckInStatus",
                "Documents/UpdateCheckInStatus",
                new { controller = "Documents", action = "UpdateCheckInStatus" }, new[] { "LI.Web.Controllers" }
            );

            routes.MapRoute(
                "UpdateBorrowStatus",
                "Documents/UpdateBorrowStatus",
                new { controller = "Documents", action = "UpdateBorrowStatus" }, new[] { "LI.Web.Controllers" }
            );

            routes.MapRoute(
                "CheckDuplicateBookCode",
                "LibraryCatalog/CheckDuplicateBookCode",
                new { controller = "LibraryCatalog", action = "CheckDuplicateBookCode" }, new[] { "LI.Web.Controllers" }
            );

            routes.MapRoute(
                "AutoCompleteUserCatalogList",
                "Documents/AutoCompleteUserCatalogList",
                new { controller = "Documents", action = "AutoCompleteUserCatalogList" }, new[] { "LI.Web.Controllers" }
            );

            routes.MapRoute(
                "LoadCatalogUserSelection",
                "Documents/LoadCatalogUserSelection",
                new { controller = "Documents", action = "LoadCatalogUserSelection" }, new[] { "LI.Web.Controllers" }
            );

            routes.MapRoute(
                "LoadCatalogInformation",
                "Documents/LoadCatalogInformation",
                new { controller = "Documents", action = "LoadCatalogInformation" }, new[] { "LI.Web.Controllers" }
            );

            routes.MapRoute(
                "LoadCatalogCheckInConfirmation",
                "Documents/LoadCatalogCheckInConfirmation",
                new { controller = "Documents", action = "LoadCatalogCheckInConfirmation" }, new[] { "LI.Web.Controllers" }
            );

            routes.MapRoute(
                "PdfTronViewer",
                "Documents/GetPartialFileContent",
                new { controller = "Documents", action = "GetPartialFileContent" }, new[] { "LI.Web.Controllers" }
                );

            routes.MapRoute(
                "HtmltoPdfViewer",
                "Documents/ExportToPdf",
                new { controller = "Documents", action = "ExportToPdf", docid = UrlParameter.Optional, url = UrlParameter.Optional }, new[] { "LI.Web.Controllers" }
                );

            routes.MapRoute(
                "BookReadingLockMessage",
                "Documents/BookReadingLockMessage",
                new { controller = "Documents", action = "BookReadingLockMessage" }, new[] { "LI.Web.Controllers" }
                );

            routes.MapRoute(
                "UpdateBookReadingLock",
                "Documents/UpdateBookReadingLock",
                new { controller = "Documents", action = "UpdateBookReadingLock" }, new[] { "LI.Web.Controllers" }
                );

            routes.MapRoute(
                "GetCatalogDocumentCoverImage",
                "Documents/GetCatalogDocumentCoverImage",
                new { controller = "Documents", action = "GetCatalogDocumentCoverImage" }, new[] { "LI.Web.Controllers" }
            );

            routes.MapRoute(
                "LoadReleaseBookLock",
                "Documents/LoadReleaseBookLock",
                new { controller = "Documents", action = "LoadReleaseBookLock" }, new[] { "LI.Web.Controllers" }
                );

            routes.MapRoute(
                "ReleaseBookLock",
                "Documents/ReleaseBookLock",
                new { controller = "Documents", action = "ReleaseBookLock" }, new[] { "LI.Web.Controllers" }
                );

            routes.MapRoute(
                "PerformScopedSearch",
                "Documents/PerformScopedSearch",
                new { controller = "Documents", action = "PerformScopedSearch" }, new[] { "LI.Web.Controllers" }
                );

            routes.MapRoute(
                "GetHighlightTerms",
                "Documents/GetHighlightTerms",
                new { controller = "Documents", action = "GetHighlightTerms" }, new[] { "LI.Web.Controllers" }
                );

            routes.MapRoute(
                "AddRemoveDocumentBookmark",
                "Documents/AddRemoveDocumentBookmark",
                new { controller = "Documents", action = "AddRemoveDocumentBookmark" }, new[] { "LI.Web.Controllers" }
                );

            routes.MapRoute(
                "LoadBookmark",
                "Documents/LoadBookmark",
                new { controller = "Documents", action = "LoadBookmark" }, new[] { "LI.Web.Controllers" }
            );

            routes.MapRoute(
                "LogUsage",
                "Documents/LogUsage",
                new { controller = "Documents", action = "LogUsage" }, new[] { "LI.Web.Controllers" }
            );

            routes.MapRoute(
                "GetEcliReferences",
                "Documents/GetEcliReferences",
                new { controller = "Documents", action = "GetEcliReferences" }, new[] { "LI.Web.Controllers" }
            );

            routes.MapRoute(
                "SaveDocumentAnnotationDossierNoteMapping",
                "Documents/SaveDocumentAnnotationDossierNoteMapping",
                new { controller = "Documents", action = "SaveDocumentAnnotationDossierNoteMapping" }, new[] { "LI.Web.Controllers" }
            );

            routes.MapRoute(
                "GetDocumentAnnotationDossierNoteDetails",
                "Documents/GetDocumentAnnotationDossierNoteDetails",
                new { controller = "Documents", action = "GetDocumentAnnotationDossierNoteDetails" }, new[] { "LI.Web.Controllers" }
            );

            routes.MapRoute(
                "DeleteDocumentAnnotationDossierNoteMapping",
                "Documents/DeleteDocumentAnnotationDossierNoteMapping",
                new { controller = "Documents", action = "DeleteDocumentAnnotationDossierNoteMapping" }, new[] { "LI.Web.Controllers" }
            );

            routes.MapRoute(
                "FindSimilarCase",
                "Documents/FindSimilarCase",
                new { controller = "Documents", action = "FindSimilarCase" }, new[] { "LI.Web.Controllers" }
            );

            routes.MapRoute(
               "SearchSimilarDocumentReference",
               "Documents/SearchSimilarDocumentReference",
               new { controller = "Documents", action = "SearchSimilarDocumentReference" }, new[] { "LI.Web.Controllers" }
            );

            routes.MapRoute(
               "LoadAdvanceJurisprudenceSelectionOverview",
               "Documents/LoadAdvanceJurisprudenceSelectionOverview",
               new { controller = "Documents", action = "LoadAdvanceJurisprudenceSelectionOverview" }, new[] { "LI.Web.Controllers" }
            );

            routes.MapRoute(
                "CopyDocumentInformation",
                "Documents/CopyDocumentInformation",
                new { controller = "Documents", action = "CopyDocumentInformation" }, new[] { "LI.Web.Controllers" }
            );

            routes.MapRoute(
                "LoadBookOrder",
                "Documents/LoadBookOrder",
                new { controller = "Documents", action = "LoadBookOrder" }, new[] { "LI.Web.Controllers" }
            );

            routes.MapRoute(
                "SendBookOrder",
                "Documents/SendBookOrder",
                new { controller = "Documents", action = "SendBookOrder" }, new[] { "LI.Web.Controllers" }
            );

            routes.MapRoute(
                "DocumentsExtended",
                "Documents/{docid}",
                new { controller = "Documents", action = "Index", docid = UrlParameter.Optional }, new[] { "LI.Web.Controllers" }
                );

            routes.MapRoute(
                "ReplayAlertsExtended",
                "ReplayAlerts/{viewid}",
                new { controller = "ReplayAlerts", action = "Index", viewid = UrlParameter.Optional }, new[] { "LI.Web.Controllers" }
                );

            routes.MapRoute(
                "ComprehensiveSearch",
                "search/comprehensive/{action}",
                new { controller = "Comprehensive", action = "Index" }, new[] { "LI.Web.Controllers" }
                );

            routes.MapRoute(
                "DossierResultExtended1",
                "Dossiers/{dossierid}",
                new { controller = "DossierResults", action = "Index" },
                new { dossierid = @"\d+" }, new[] { "LI.Web.Controllers" }
                );

            routes.MapRoute(
                "WebsiteTourByCategory",
                "websitetouroverview/{category}",
                new { controller = "WebsiteTourOverview", action = "GetToursByCategory", category = UrlParameter.Optional },
                new { category = string.Format(CultureInfo.InvariantCulture, "{0}|{1}|{2}|{3}|{4}", WebsiteTourCategory.General, WebsiteTourCategory.Search, WebsiteTourCategory.Sources, WebsiteTourCategory.Alerts, WebsiteTourCategory.Dossiers) },
                new[] { "LI.Web.Controllers.PublicPage" }
                );

            routes.MapRoute(
                "BookshopOrder",
                "bookshop/Order/{action}",
                new { controller = "Order", action = "Index" }, new[] { "LI.Web.Controllers.AcademicBookshop" }
                );
            routes.MapRoute(
                "BookshopCart",
                "bookshop/Cart/{action}",
                new { controller = "Cart", action = "Index" }, new[] { "LI.Web.Controllers.AcademicBookshop" }
                );
            routes.MapRoute(
                "BookshopCheckout",
                "bookshop/Checkout/{action}",
                new { controller = "Checkout", action = "Index" }, new[] { "LI.Web.Controllers.AcademicBookshop" }
                );
            routes.MapRoute(
                "BookshopOrderConfirmation",
                "bookshop/orderconfirmation/{action}",
                new { controller = "OrderConfirmation", action = "Index" }, new[] { "LI.Web.Controllers.AcademicBookshop" }
                );

            routes.MapRoute(
                "BookshopOrderHistory",
                "bookshop/OrderHistory/{action}",
                new { controller = "OrderHistory", action = "Index" }, new[] { "LI.Web.Controllers.AcademicBookshop" }
                );

            routes.MapRoute(
                "Default",
                "{controller}/{action}/{id}",
                new { controller = "Home", action = "Index", id = UrlParameter.Optional },
                new[] { "LI.Web.Controllers" }
                );
        }

        #endregion
    }
}
