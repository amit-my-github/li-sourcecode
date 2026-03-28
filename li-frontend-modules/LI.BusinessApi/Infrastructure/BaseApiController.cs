using LI.Core.Common.Constants;
using System.Web.Http;

namespace LI.BusinessApi.Infrastructure
{
    /// <summary>
    /// Base API controller class
    /// </summary>
    /// <seealso cref="ApiController" />
    public class BaseApiController : ApiController
    {
        #region Properties

        /// <summary>
        /// Gets the sub site code.
        /// </summary>
        /// <value>
        /// The sub site code.
        /// </value>
        public string SubSiteCode => GetSubSiteCode();

        /// <summary>
        /// Gets the UI culture code.
        /// </summary>
        /// <value>
        /// The UI culture code.
        /// </value>
        public string UiCultureCode => GetUiCultureCode();

        #endregion

        #region Methods

        /// <summary>
        /// Gets the sub site code.
        /// </summary>
        /// <returns>
        /// Returns sub site code
        /// </returns>
        private string GetSubSiteCode()
        {
            return Request.GetHeader(CustomHeader.SubSiteCode);
        }

        /// <summary>
        /// Gets the UI culture code.
        /// </summary>
        /// <returns>
        /// Returns UI culture code
        /// </returns>
        private string GetUiCultureCode()
        {
            return Request.GetHeader(CustomHeader.UiCultureCode);
        }

        #endregion
    }
}
