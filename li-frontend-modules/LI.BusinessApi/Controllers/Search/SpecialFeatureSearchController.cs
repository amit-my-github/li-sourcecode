using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.BusinessLayer.Search;
using LI.BusinessLayer.Search.SpecialFeature;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Search.SpecialFeature;
using LI.Model.BusinessModel.SearchV2;
using StructureMap;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.Search
{
    /// <summary>
    /// Special feature search controller class.
    /// </summary>
    /// <seealso cref="ApiController" />
    public class SpecialFeatureSearchController : BaseApiController
    {
        #region Methods

        /// <summary>
        /// Gets the URL.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns URL.
        /// </returns>
        [SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetUrl(SpecialFeatureDataRequest request)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (request != null)
                {
                    if (request.UserId > 0)
                    {
                        var specialFeatureDataProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ISpecialFeatureDataProvider>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                        return Ok(specialFeatureDataProvider.GetUrl(request));
                    }
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(request.UserId)));
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(request)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Executes the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns></returns>
        [SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult Execute(SearchRequest request)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (request != null)
                {
                    var specialFeatureSearchExecutor = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ISearchExecutor>("SpecialFeatureSearchExecutor").SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    return Ok(specialFeatureSearchExecutor.Execute(request));
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(request)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the special features for law browser.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetSpecialFeaturesForLawBrowser(LawBrowserSpecialFeatureRequest requestData)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (requestData != null)
                {
                    var lawBrowserSpecialFeatureProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILawBrowserSpecialFeatureProvider>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    return Ok(lawBrowserSpecialFeatureProvider.GetSpecialFeatures(requestData));
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(requestData)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the parliament summary.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetParliamentSummary(ParliamentSummaryRequest requestData)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (requestData != null)
                {
                    if (string.IsNullOrWhiteSpace(requestData.DocumentId))
                    {
                        return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(requestData.DocumentId)));
                    }
                    if (requestData.UserId <= 0)
                    {
                        return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueMustBeGreaterThanZero, nameof(requestData.UserId)));
                    }
                    var parliamentSummaryProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IParliamentSummaryProvider>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var response = parliamentSummaryProvider.GetParliamentSummary(requestData);
                    return response != null ? (IHttpActionResult)Ok(response) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(requestData)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the special features.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetSpecialFeatures(SpecialFeatureOptionRequest request)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (request != null)
                {
                    if (request.UserId > 0)
                    {
                        if (request.DocumentIds.HasItem())
                        {
                            var specialFeatureOptionProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ISpecialFeatureOptionProvider>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                            var response = specialFeatureOptionProvider.GetSpecialFeatures(request);
                            return response != null ? (IHttpActionResult)Ok(response) : NotFound();
                        }
                        return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(request.DocumentIds)));
                    }
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueMustBeGreaterThanZero, nameof(request.UserId)));
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(request)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the law conversion table.
        /// </summary>
        /// <param name="request">The request data.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetLawConversionTable(LawConversionRequest request)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (request != null)
                {
                    if (string.IsNullOrWhiteSpace(request.DocumentId))
                    {
                        return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(request.DocumentId)));
                    }
                    if (request.UserId <= 0)
                    {
                        return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueMustBeGreaterThanZero, nameof(request.UserId)));
                    }
                    var lawConversionProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILawConversionProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = lawConversionProvider.GetLawConversionTable(request);
                    return response != null ? (IHttpActionResult)Ok(response) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(request)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        #endregion
    }
}
