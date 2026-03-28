using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Content;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.Core.Extensions;
using StructureMap;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.Content
{
    /// <summary>
    /// Web content controller class
    /// </summary>
    public class WebContentController : BaseApiController
    {
        #region Methods

        /// <summary>
        /// Gets the web content by keys.
        /// </summary>
        /// <param name="keys">The keys.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetWebContentByKeys(ICollection<string> keys)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (keys.HasItem())
                {
                    var contentLogic = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IContentProvider>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode });
                    var contents = contentLogic.GetWebContentByKeys(keys);
                    return contents.HasItem() ? (IHttpActionResult)Ok(contents) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(keys)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the web content by key.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetWebContentByKey(string key)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (!string.IsNullOrWhiteSpace(key))
                {
                    var contentLogic = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IContentProvider>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var contentData = contentLogic.GetWebContentByKey(key);
                    return string.IsNullOrWhiteSpace(contentData) ? NotFound() : (IHttpActionResult)Ok(contentData);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(key)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the content of the reset password page.
        /// </summary>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        [SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetResetPasswordPageContent()
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var contentLogic = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IContentProvider>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                var contents = contentLogic.GetResetPasswordPageContent();
                return contents.HasItem() ? (IHttpActionResult)Ok(contents) : NotFound();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        #endregion
    }
}
