using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.BusinessLayer.Publisher;
using StructureMap;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.Publisher
{
    /// <summary>
    /// Publisher controller class
    /// </summary>
    public class PublisherInformationController : BaseApiController
    {
        #region Methods

        /// <summary>
        /// Gets the publisher list.
        /// </summary>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetPublishers()
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var publisherListProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IPublisherListProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = publisherListProvider.GetPublishers();
                return response != null ? (IHttpActionResult)Ok(response) : NotFound();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the publishers from solr.
        /// </summary>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        [HttpGet]
        public IHttpActionResult GetPublishersFromSolr()
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var publisherListProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IPublisherListProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = publisherListProvider.GetPublishersFromSolr();
                return response != null ? (IHttpActionResult)Ok(response) : NotFound();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        #endregion
    }
}
