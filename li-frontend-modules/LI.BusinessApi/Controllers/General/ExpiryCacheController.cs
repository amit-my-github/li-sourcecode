using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Document;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.BusinessLayer.Publisher;
using StructureMap;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.General
{
    /// <summary>
    /// Expiry cache controller class
    /// </summary>
    public class ExpiryCacheController : BaseApiController
    {
        /// <summary>
        /// Clears the publisher sso cache.
        /// </summary>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult ClearPublisherSsoCache()
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var publisherSsoCache = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IPublisherSsoCache>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                publisherSsoCache.Expire();
                return Ok();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Clears the internal knowhow configuration cache.
        /// </summary>
        /// <param name="compId">The comp identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult ClearInternalKnowhowConfigCache(int compId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (compId > 0)
                {
                    var internalKnowhowAccessConfigCache = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IInternalKnowhowAccessConfigCache>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    internalKnowhowAccessConfigCache.ExpireCache(compId);
                    return Ok(true);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(compId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Clears the internal knowhow configuration cache for all company.
        /// </summary>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult ClearInternalKnowhowConfigCacheForAllCompany()
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var internalKnowhowAccessConfigCache = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IInternalKnowhowAccessConfigCache>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                internalKnowhowAccessConfigCache.ExpireAllCache();
                return Ok();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Expires the fallback cache.
        /// </summary>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult ExpireFallbackCache()
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var fallbackCache = ObjectFactory.Container.GetInstance<IFallbackCache>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                fallbackCache.Expire();
                return Ok();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Expires the logging cache.
        /// </summary>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult ExpireLoggingCache()
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var eventCache = ObjectFactory.Container.GetInstance<IEventCache>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                eventCache.Expire();
                var publicationTitleCache = ObjectFactory.Container.GetInstance<IPublicationTitleCache>();
                publicationTitleCache.Expire();
                return Ok();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Expires the publisher sso saml cache.
        /// </summary>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult ExpirePublisherSsoSamlCache()
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var publisherSsoAuthenticationManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IPublisherSsoAuthenticationManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                publisherSsoAuthenticationManager.ExpirePublisherSsoSamlCache();
                return Ok();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Expires the access code filter cache.
        /// </summary>
        /// <param name="compId">The comp identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult ExpireAccessCodeFilterCache(int compId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (compId > 0)
                {
                    var accessCodeCache = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAccessCodeCache>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    accessCodeCache.ExpireCompanyAccessCodeCache(compId);
                    accessCodeCache.ExpireCompanyFreeAccessCodeCache(compId);
                    accessCodeCache.ExpireAccessCodePublicSourceMappingCache(compId);
                    accessCodeCache.ExpireCompanyAccessCodeSolrFilterCache(compId);
                    accessCodeCache.ExpireCompanyExcludedAccessCodeCache(compId);
                    return Ok();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(compId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Expires all access code filter cache.
        /// </summary>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult ExpireAllAccessCodeFilterCache()
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var accessCodeCache = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAccessCodeCache>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                accessCodeCache.ExpireAllAccessCodeCaches();
                accessCodeCache.ExpireAllFreeAccessCodeCaches();
                accessCodeCache.ExpireAllAccessCodePublicSourceMappingCaches();
                accessCodeCache.ExpireAllAccessCodeSolrFilterCaches();
                accessCodeCache.ExpireAllExcludedAccessCodeCaches();
                accessCodeCache.ExpireExcludedSourcesSolrFilterCache();
                return Ok();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Expires all access code cache.
        /// </summary>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult ExpireAllAccessCodeCache()
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var accessCodeCache = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAccessCodeCache>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                accessCodeCache.ExpireAllCaches();
                return Ok();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Expires the publisher code mapping cache.
        /// </summary>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult ExpirePublisherCodeMappingCache()
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var publisherCodeMappingProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IPublisherCodeMappingProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                publisherCodeMappingProvider.ExpirePublisherCodeMappingCache();
                return Ok();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Expires the application setting cache.
        /// </summary>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult ExpireApplicationSettingCache()
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var applicationSettingCache = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IApplicationSettingCache>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                applicationSettingCache.Expire();
                return Ok();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Expires the content cache.
        /// </summary>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult ExpireContentCache()
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var contentCache = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IContentCache>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                contentCache.Expire();
                return Ok();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Expires the email placeholder cache.
        /// </summary>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult ExpireEmailPlaceholderCache()
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var emailPlaceholderCache = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IEmailPlaceholderCache>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                emailPlaceholderCache.Expire();
                return Ok();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Expires the email template cache.
        /// </summary>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult ExpireEmailTemplateCache()
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var emailTemplateCache = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IEmailTemplateCache>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                emailTemplateCache.Expire();
                return Ok();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Expires the site information cache.
        /// </summary>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult ExpireSiteInformationCache()
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var siteInformationCache = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ISiteInformationCache>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                siteInformationCache.Expire();
                return Ok();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Expires the site statistics cache.
        /// </summary>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult ExpireSiteStatisticsCache()
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var siteStatisticsCache = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ISiteStatisticsCache>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                siteStatisticsCache.Expire();
                return Ok();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Expires the document URL fallback cache.
        /// </summary>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult ExpireDocumentUrlFallbackCache()
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var documentUrlFallbackCache = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDocumentUrlFallbackCache>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                documentUrlFallbackCache.Expire();
                return Ok();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Expires the excluded sources solr filter cache.
        /// </summary>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult ExpireExcludedSourcesSolrFilterCache()
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var accessCodeCache = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAccessCodeCache>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                accessCodeCache.ExpireExcludedSourcesSolrFilterCache();
                return Ok();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Expires the excluded public source access filter cache.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult ExpireExcludedPublicSourceAccessFilterCache(int companyId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (companyId > 0)
                {
                    var accessCodeCache = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAccessCodeCache>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    accessCodeCache.ExpireCompanyExcludedPublicSourceCache(companyId);
                    return Ok();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(companyId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Expires all excluded public source access filter cache.
        /// </summary>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult ExpireAllExcludedPublicSourceAccessFilterCache()
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var accessCodeCache = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAccessCodeCache>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                accessCodeCache.ExpireAllExcludedPublicSourceCaches();
                return Ok();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Expires the usage log publisher and publication cache.
        /// </summary>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult ExpireUsageLogPublisherAndPublicationCache()
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var usageLogPublisherAndPublicationCache = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUsageLogPublisherAndPublicationCache>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                usageLogPublisherAndPublicationCache.Expire();
                return Ok();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

    }
}
