using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.BusinessLayer.Report;
using LI.Model.BusinessModel.Reports;
using StructureMap;
using System.Collections.Generic;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.Reports
{
    /// <summary>
    /// Publisher and publication list provider controller class. 
    /// </summary>
    public class PublisherAndPublicationListProviderController : BaseApiController
    {
        /// <summary>
        /// Gets the publications title.
        /// </summary>
        /// <param name="publisherAndPublicationRequest">The publisher and publication request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetPublicationTitles(PublisherAndPublicationRequest publisherAndPublicationRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var publisherAndPublicationProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IPublisherAndPublicationListProvider>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                var response = publisherAndPublicationProvider.GetPublicationTitles(publisherAndPublicationRequest);
                return Ok(response);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }
        
        /// <summary>
        /// Gets the publishers of companies.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        /// <returns>
        /// Returns publishers from company logs
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetPublishersOfCompanies(ICollection<int> companyIds)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var publisherAndPublicationProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IPublisherAndPublicationListProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = publisherAndPublicationProvider.GetPublishersOfCompanies(companyIds);
                return Ok(response);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the publication titles of publishers.
        /// </summary>
        /// <param name="publicationRequest">The publication request.</param>
        /// <returns>
        /// Returns publication titles of publishers from usage logging.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetPublicationTitlesOfPublishers(PublicationRequest publicationRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var publisherAndPublicationProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IPublisherAndPublicationListProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = publisherAndPublicationProvider.GetPublicationTitles(publicationRequest);
                return Ok(response);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }
        
        /// <summary>
        /// Gets publishers.
        /// </summary>
        /// <param name="publisherAndPublicationRequest">The publisher and publication request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetPublishers(PublisherAndPublicationRequest publisherAndPublicationRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var publisherAndPublicationProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IPublisherAndPublicationListProvider>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                var response = publisherAndPublicationProvider.GetPublishers(publisherAndPublicationRequest);
                return Ok(response);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }
    }
}
