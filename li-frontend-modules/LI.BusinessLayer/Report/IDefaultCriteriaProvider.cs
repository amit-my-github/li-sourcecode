using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.AutoComplete;
using LI.Model.BusinessModel.Reports.Search;
using LI.Model.BusinessModel.Reports.WoltersKluwerCollections;
using System.Collections.Generic;

namespace LI.BusinessLayer.Report
{
    /// <summary>
    /// Interface of default criteria provider.
    /// </summary>
    public interface IDefaultCriteriaProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the source usage report data.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the source usage report data.
        /// </returns>
        SourceUsageReportCriteria GetSourceUsageReportData(int? companyId);

        /// <summary>
        /// Gets the application report data.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the application report data.
        /// </returns>
        ApplicationUsageReportData GetApplicationReportData(int? companyId);

        /// <summary>
        /// Gets the visit report data.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns></returns>
        VisitUsageReportData GetVisitReportData(int? companyId);

        /// <summary>
        /// Gets the search report general filters.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Search report data
        /// </returns>
        SearchReportData GetSearchReportGeneralFilters(int? companyId);

        /// <summary>
        /// Gets the automatic complete report general filters.
        /// </summary>
        /// <returns>
        /// Returns Automatic complete report data
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        AutoCompleteReportData GetAutoCompleteReportGeneralFilters();

        /// <summary>
        /// Gets the source usage general filters.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="fromSalesReportPage">From sales report page.</param>
        /// <returns>
        /// Returns basic filters data for general report.
        /// </returns>
        Model.BusinessModel.Reports.SourceUsage.SourceUsageReportData GetSourceUsageGeneralFilters(int? companyId , bool? fromSalesReportPage);

        /// <summary>
        /// Gets the general report filters.
        /// </summary>
        /// <returns>
        /// Returns general report data
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        Model.BusinessModel.Reports.GeneralReport.GeneralReportData GetGeneralReportFilters();

        /// <summary>
        /// Gets the account managers.
        /// </summary>
        /// <returns>
        /// Returns account managers list.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<string> GetAccountManagers();

        /// <summary>
        /// Gets the library report general filters.
        /// </summary>
        /// <returns>
        /// Returns library report data
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        Model.BusinessModel.Reports.Library.LibraryReportData GetLibraryReportGeneralFilters();

        /// <summary>
        /// Gets the catalog usage report general filters.
        /// </summary>
        /// <returns>
        /// Returns Catalog usage report data
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        Model.BusinessModel.Reports.CatalogUsage.CatalogUsageReportData GetCatalogUsageReportGeneralFilters();

        /// <summary>
        /// Gets the bookshop report general filters.
        /// </summary>
        /// <returns>
        /// Returns bookshop report general filters
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        Model.BusinessModel.Reports.AcademicBookshop.BookshopReportData GetBookshopReportGeneralFilters();

        /// <summary>
        /// Gets the product overview report filters.
        /// </summary>
        /// <returns>
        /// Returns product overview report filters.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        Model.BusinessModel.Reports.ProductOverview.ProductOverviewReportFilterData GetProductOverviewReportFilters(int? companyId, bool? fromSalesReportPage);

        /// <summary>
        /// Gets the users report general filters.
        /// </summary>
        /// <returns>
        /// Returns Users report data
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        Model.BusinessModel.Reports.Users.UsersReportData GetUsersReportGeneralFilters();

        /// <summary>
        /// Gets the NPS report general filters.
        /// </summary>
        /// <returns>
        /// Returns NPS report data
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        Model.BusinessModel.Reports.Nps.NpsReportData GetNpsReportGeneralFilters();

        /// <summary>
        /// Gets the wolters kluwer collections report filters.
        /// </summary>
        /// <param name="woltersKluwerCollectionsReportFilterRequest">The wolters kluwer collections report filter request.</param>
        /// <returns>
        /// Returns Wolters kluwer collections report data
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        WoltersKluwerCollectionsReportFilterData GetWoltersKluwerCollectionsReportFilters(WoltersKluwerCollectionsReportFilterRequest woltersKluwerCollectionsReportFilterRequest);

        /// <summary>
        /// Gets the user satisfaction score report general filters.
        /// </summary>
        /// <returns>
        /// Returns User satisfaction score data
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        Model.BusinessModel.Reports.UserSatisfactionScore.UserSatisfactionScoreData GetUserSatisfactionScoreReportGeneralFilters();

        #endregion
    }
}
