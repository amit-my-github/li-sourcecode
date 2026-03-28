using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.BusinessLayer.Report.Library;
using LI.Model.BusinessModel.Reports.Library;
using StructureMap;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.Reports
{
    /// <summary>
    /// Library report controller.
    /// </summary>
    public class LibraryReportController : BaseApiController
    {
        #region Methods

        /// <summary>
        /// Get chart data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetChart(LibraryReportRequest request)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (request != null)
                {
                    var libraryReportProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILibraryReportProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = libraryReportProvider.GetChart(request);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(request)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the shop purchases chart.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetShopPurchasesChart(LibraryReportRequest request)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (request != null)
                {
                    var libraryReportProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILibraryReportProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = libraryReportProvider.GetShopPurchasesChart(request);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(request)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the library book sales statistics.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetLibraryBookSalesStatistics(LibraryBookSalesStatisticsReportRequest request)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (request != null)
                {
                    var libraryReportProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILibraryReportProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = libraryReportProvider.GetLibraryBookSalesStatistics(request);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(request)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Sends the library book sales statistics.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult SendReportData(LibraryReportRequest request)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (request != null)
                {
                    var libraryReportSender = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILibraryReportSender>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    libraryReportSender.SendReportData(request);
                    return Ok();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(request)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

		/// <summary>
		/// Sends the library book sales statistics.
		/// </summary>
		/// <param name="request">The request.</param>
		/// <returns>
		/// Returns HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpPost]
		public IHttpActionResult SendLibraryBookSalesStatisticsReportData(LibraryBookSalesStatisticsReportRequest request)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (request != null)
				{
					var libraryReportSender = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILibraryReportSender>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
					libraryReportSender.SendLibraryBookSalesStatisticsReportData(request);
					return Ok();
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(request)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Sends the shop purchases.
		/// </summary>
		/// <param name="request">The request.</param>
		/// <returns>
		/// Returns HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult SendShopPurchases(LibraryShopPurchaseReportRequest request)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (request != null)
                {
                    var libraryReportSender = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILibraryReportSender>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    libraryReportSender.SendShopPurchases(request);
                    return Ok();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(request)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        #endregion
    }
}
