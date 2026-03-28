using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.BusinessLayer.Search.SpecialFeature;
using LI.BusinessLayer.Settings;
using LI.Model.BusinessModel.Settings;
using StructureMap;
using System.Collections.Generic;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.Settings
{
    /// <summary>
    /// Law conversion controller class
    /// </summary>
    public class LawConversionController : BaseApiController
    {
        /// <summary>
        /// Imports the specified law conversion excel data.
        /// </summary>
        /// <param name="lawConversionExcelData">The law conversion excel data.</param>
        /// <returns>Returns the status</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult Import(ICollection<LawConversionExcelData> lawConversionExcelData)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var lawConversionManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILawConversionManager>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                var response = lawConversionManager.Import(lawConversionExcelData);
                return Ok(response);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the law conversions.
        /// </summary>
        /// <param name="pageNumber">The page number.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns the law conversions.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetLawConversions(int pageNumber, string searchText)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (pageNumber < 0)
                {
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(pageNumber)));
                }
                var lawConversionProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILawConversionProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = lawConversionProvider.GetLawConversions(pageNumber, searchText);
                return Ok(response);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the law conversion by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetLawConversionById(int id)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (id > 0)
                {
                    var lawConversionProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILawConversionProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = lawConversionProvider.GetLawConversionById(id);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueMustBeGreaterThanZero, nameof(id)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Updates the law conversion.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns HTTP action result</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult UpdateLawConversion(SaveLawConversionRequest request)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var lawConversionManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILawConversionManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = lawConversionManager.UpdateLawConversion(request);
                return Ok(response);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Deletes the specified law conversion.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns HTTP action result.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult DeleteLawConversion([FromBody] int id)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (id > 0)
                {
                    var lawConversionManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILawConversionManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = lawConversionManager.DeleteLawConversion(id);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(id)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Exports this instance.
        /// </summary>
        /// <returns>
        /// Returns HTTP action result.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult Export()
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var lawConversionManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILawConversionManager>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                var response = lawConversionManager.Export();
                return Ok(response);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }
    }
}
