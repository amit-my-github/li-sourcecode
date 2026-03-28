using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.BusinessLayer.Report;
using LI.Model.BusinessModel.Reports.WoltersKluwerCollections;
using StructureMap;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.Reports
{
    /// <summary>
    /// Default criteria provider controller class.
    /// </summary>
    public class DefaultCriteriaProviderController : BaseApiController
    {
        #region Methods

        /// <summary>
        /// Gets the source usage report data.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public IHttpActionResult GetSourceUsageReportData(int? companyId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var defaultCriteriaProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDefaultCriteriaProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = defaultCriteriaProvider.GetSourceUsageReportData(companyId);
                return Ok(response);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Get the application report data.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public IHttpActionResult GetApplicationReportData(int? companyId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var defaultCriteriaProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDefaultCriteriaProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = defaultCriteriaProvider.GetApplicationReportData(companyId);
                return Ok(response);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the visit report data.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public IHttpActionResult GetVisitReportData(int? companyId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var defaultCriteriaProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDefaultCriteriaProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = defaultCriteriaProvider.GetVisitReportData(companyId);
                return Ok(response);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the search report general filters.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public IHttpActionResult GetSearchReportGeneralFilters(int? companyId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var defaultCriteriaProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDefaultCriteriaProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = defaultCriteriaProvider.GetSearchReportGeneralFilters(companyId);
                return Ok(response);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the automatic complete report general filters.
        /// </summary>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public IHttpActionResult GetAutoCompleteReportGeneralFilters()
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var defaultCriteriaProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDefaultCriteriaProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = defaultCriteriaProvider.GetAutoCompleteReportGeneralFilters();
                return Ok(response);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }
        /// <summary>
        /// Gets the source usage report general filters.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="fromSalesReportPage">From sales report page.</param>
        /// <returns>
        /// Returns basic filters data for source usage report.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public IHttpActionResult GetSourceUsageReportGeneralFilters(int? companyId, bool? fromSalesReportPage)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var defaultCriteriaProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDefaultCriteriaProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = defaultCriteriaProvider.GetSourceUsageGeneralFilters(companyId, fromSalesReportPage);
                return Ok(response);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the general report filters.
        /// </summary>
        /// <returns>
        /// Returns basic filters data for general report.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public IHttpActionResult GetGeneralReportFilters()
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var defaultCriteriaProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDefaultCriteriaProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = defaultCriteriaProvider.GetGeneralReportFilters();
                return Ok(response);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the general report filters.
        /// </summary>
        /// <returns>
        /// Returns account managers list.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public IHttpActionResult GetAccountManagers()
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var defaultCriteriaProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDefaultCriteriaProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                return Ok(defaultCriteriaProvider.GetAccountManagers());
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the library report general filters.
        /// </summary>
        /// <returns>
        /// Returns basic filters data for library report.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public IHttpActionResult GetLibraryReportGeneralFilters()
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var defaultCriteriaProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDefaultCriteriaProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = defaultCriteriaProvider.GetLibraryReportGeneralFilters();
                return Ok(response);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the catalog usage report general filters.
        /// </summary>
        /// <returns>
        /// Returns basic filters data for catalog report.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public IHttpActionResult GetCatalogUsageReportGeneralFilters()
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var defaultCriteriaProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDefaultCriteriaProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = defaultCriteriaProvider.GetCatalogUsageReportGeneralFilters();
                return Ok(response);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the bookshop report general filters.
        /// </summary>
        /// <returns>
        /// Returns bookshop report general filters
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public IHttpActionResult GetBookshopReportGeneralFilters()
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var defaultCriteriaProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDefaultCriteriaProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = defaultCriteriaProvider.GetBookshopReportGeneralFilters();
                return Ok(response);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the product overview report filters.
        /// </summary>
        /// <returns>
        /// Returns product overview report filters.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        public IHttpActionResult GetProductOverviewReportFilters(int? companyId, bool? fromSalesReportPage)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var defaultCriteriaProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDefaultCriteriaProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = defaultCriteriaProvider.GetProductOverviewReportFilters(companyId, fromSalesReportPage);
                return Ok(response);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the users report general filters.
        /// </summary>
        /// <returns>
        /// Returns the users report general filters.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public IHttpActionResult GetUsersReportGeneralFilters()
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var defaultCriteriaProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDefaultCriteriaProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = defaultCriteriaProvider.GetUsersReportGeneralFilters();
                return Ok(response);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the NPS report general filters.
        /// </summary>
        /// <returns>
        /// Returns the NPS report general filters.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public IHttpActionResult GetNpsReportGeneralFilters()
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var defaultCriteriaProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDefaultCriteriaProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = defaultCriteriaProvider.GetNpsReportGeneralFilters();
                return Ok(response);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the wolters kluwer collections report filters.
        /// </summary>
        /// <param name="woltersKluwerCollectionsReportFilterRequest">The wolters kluwer collections report filter request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetWoltersKluwerCollectionsReportFilters(WoltersKluwerCollectionsReportFilterRequest woltersKluwerCollectionsReportFilterRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if(woltersKluwerCollectionsReportFilterRequest != null)
                {
                    var defaultCriteriaProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDefaultCriteriaProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = defaultCriteriaProvider.GetWoltersKluwerCollectionsReportFilters(woltersKluwerCollectionsReportFilterRequest);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(woltersKluwerCollectionsReportFilterRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the user satisfaction score report general filters.
        /// </summary>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public IHttpActionResult GetUserSatisfactionScoreReportGeneralFilters()
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var defaultCriteriaProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDefaultCriteriaProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = defaultCriteriaProvider.GetUserSatisfactionScoreReportGeneralFilters();
                return Ok(response);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        #endregion
    }
}
