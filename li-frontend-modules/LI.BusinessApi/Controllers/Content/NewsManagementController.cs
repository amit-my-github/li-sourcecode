using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Content;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.Model.BusinessModel.Content;
using StructureMap;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.Content
{
    /// <summary>
    /// News management controller class.
    /// </summary>
    public class NewsManagementController : BaseApiController
    {
        #region Methods

        /// <summary>
        /// Gets the news.
        /// </summary>
        /// <param name="newsListRequest">The news list request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetNews(NewsListRequest newsListRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (newsListRequest != null)
                {
                    var newsListProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<INewsListProvider>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var response = newsListProvider.GetNews(newsListRequest);
                    return response != null ? (IHttpActionResult)Ok(response) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(newsListRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Deletes the specified identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult Delete(int id, int loggedInUserId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (loggedInUserId <= 0)
                {
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(loggedInUserId)));
                }
                if (id > 0)
                {
                    var newsManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<INewsManagement>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var response = newsManagement.Delete(id, loggedInUserId);
                    return string.IsNullOrWhiteSpace(response) ? NotFound() : (IHttpActionResult)Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(id)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the news by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetNewsById(int id, int loggedInUserId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (loggedInUserId <= 0)
                {
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(loggedInUserId)));
                }
                if (id > 0)
                {
                    var newsManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<INewsManagement>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var response = newsManagement.GetNewsById(id, loggedInUserId);
                    return response != null ? (IHttpActionResult)Ok(response) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(id)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Saves the specified news.
        /// </summary>
        /// <param name="news">The news.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult Save(News news)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (news == null)
                {
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(news)));
                }
                var newsManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<INewsManagement>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                var response = newsManagement.Save(news);
                return string.IsNullOrWhiteSpace(response.Status) ? (IHttpActionResult)NotFound() : Ok(response);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the sub site access by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetSubSiteAccessByCompanyId(int companyId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (companyId <= 0)
                {
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(companyId)));
                }
                var newsManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<INewsManagement>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                var response = newsManagement.GetSubSiteAccessByCompanyId(companyId);
                return response != null ? (IHttpActionResult)Ok(response) : NotFound();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }


        #endregion
    }
}