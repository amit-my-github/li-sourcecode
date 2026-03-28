using LI.Web.Core.General.WebConstants;
using System.Web.Routing;

namespace LI.Web.Core.General
{
    /// <summary>
    /// Area helper class
    /// </summary>
    public static class AreaHelper
    {
        #region Methods

        /// <summary>
        /// Gets the name of the area.
        /// </summary>
        /// <param name="routeData">The route data.</param>
        /// <returns>Return name of the area</returns>
        public static string GetAreaName(RouteData routeData)
        {
            object area;
            if (routeData != null && routeData.DataTokens.TryGetValue(RouteDataKeys.Area, out area))
            {
                return area as string;
            }
            return string.Empty;
        }

        #endregion
    }
}