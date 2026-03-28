using LI.Web.Core.Attributes;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Infrastructure.Results;
using System.Web.Mvc;

namespace LI.Web.Core.Controllers
{
    /// <summary>
    /// Base controller
    /// </summary>
    [CustomAuthorize]
    public class BaseController : Controller
    {
        #region Properties

        /// <summary>
        /// Gets the current theme.
        /// </summary>
        /// <returns>
        /// Returns current theme.
        /// </returns>
        public string CurrentTheme
        {
            get
            {
                var subSiteCode = CommonFunction.GetRouteDataValue(RouteData, RouteDataKeys.Site);
                if (string.IsNullOrWhiteSpace(subSiteCode))
                {
                    subSiteCode = string.Empty;
                }
                return ThemeManager.GetCurrentTheme(subSiteCode);
            }
        }

        /// <summary>
        /// Gets the sub site code.
        /// </summary>
        /// <value>
        /// The sub site code.
        /// </value>
        public string SubSiteCode
        {
            get { return CommonFunction.GetSubSiteCode(RouteData); }
        }

        /// <summary>
        /// Gets the UI culture code.
        /// </summary>
        /// <value>
        /// The UI culture code.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic")]
        public string UiCultureCode
        {
            get { return CultureManager.GetCurrentUiCultureCode(); }
        }

        /// <summary>
        /// Gets a value indicating whether this instance is administrator area.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is administrator area; otherwise, <c>false</c>.
        /// </value>
        public bool IsAdministratorArea
        {
            get { return Request != null && Request.RequestContext != null && Request.RequestContext.RouteData != null && string.Equals(AreaHelper.GetAreaName(Request.RequestContext.RouteData), "Administrator"); }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Creates a <see cref="T:System.Web.Mvc.JsonResult" /> object that serializes the specified object to JavaScript Object Notation (JSON) format using the content type, content encoding, and the JSON request behavior.
        /// </summary>
        /// <param name="data">The JavaScript object graph to serialize.</param>
        /// <param name="contentType">The content type (MIME type).</param>
        /// <param name="contentEncoding">The content encoding.</param>
        /// <param name="behavior">The JSON request behavior</param>
        /// <returns>
        /// The result object that serializes the specified object to JSON format.
        /// </returns>
        protected override JsonResult Json(object data, string contentType, System.Text.Encoding contentEncoding, JsonRequestBehavior behavior)
        {
            return new JsonNetResult
                {
                    Data = data,
                    ContentType = contentType,
                    ContentEncoding = contentEncoding,
                    JsonRequestBehavior = behavior,
                    MaxJsonLength = int.MaxValue
                };
        }

        #endregion
    }
}