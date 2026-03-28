using LI.Core.Extensions;
using LI.Core.Security;
using LI.Web.Core.Extension;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using System;
using System.Linq;
using System.Web.Mvc;
using System.Web.Routing;

namespace LI.Web.Core.Filters
{
    /// <summary>
    /// QueryString Checksum Validator Action Filter Attribute class.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public sealed class QueryStringChecksumValidatorAttribute : ActionFilterAttribute
    {
        #region Properties

        /// <summary>
        /// Gets or sets the include keys.
        /// </summary>
        /// <value>
        /// The include keys.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1819:PropertiesShouldNotReturnArrays")]
        public string[] IncludeKeys { get; set; }

        /// <summary>
        /// Gets or sets the exclude keys.
        /// </summary>
        /// <value>
        /// The exclude keys.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1819:PropertiesShouldNotReturnArrays")]
        public string[] ExcludeKeys { get; set; }

        /// <summary>
        /// Gets or sets the route data lookup.
        /// </summary>
        /// <value>
        /// The route data lookup.
        /// </value>
        public bool RouteDataLookup { get; set; }

        /// <summary>
        /// Gets or sets the route data keys.
        /// </summary>
        /// <value>
        /// The route data keys.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1819:PropertiesShouldNotReturnArrays")]
        public string[] RouteDataKeys { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [check if key exist].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [check if key exist]; otherwise, <c>false</c>.
        /// </value>
        public bool CheckIfKeyExist { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Called by the ASP.NET MVC framework before the action method executes.
        /// </summary>
        /// <param name="filterContext">The filter context.</param>
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var isValid = false;
            if (filterContext.HttpContext.Request.QueryString[QueryStringValidator.ChecksumQueryString] != null)
            {
                var checkSum = filterContext.HttpContext.Request.QueryString[QueryStringValidator.ChecksumQueryString];
                var queryStringDict = filterContext.HttpContext.Request.QueryString.ToDictionary(IncludeKeys?.ToList(), true);

                // Remove CheckSum key from Dictionary.
                if (queryStringDict.HasItem())
                {
                    queryStringDict.Remove(QueryStringValidator.ChecksumQueryString);
                }

                //Remove all exclude key.
                if (ExcludeKeys != null && ExcludeKeys.Length > 0)
                {
                    queryStringDict = queryStringDict.Where(d => !ExcludeKeys.ToList().ContainsWithoutCase(d.Key)).ToDictionary(x => x.Key, x => x.Value);
                }

                if (RouteDataLookup && RouteDataKeys != null && filterContext.Controller != null && filterContext.Controller.ControllerContext != null && filterContext.Controller.ControllerContext.RouteData != null)
                {
                    foreach (var routeDataKey in RouteDataKeys)
                    {
                        var routeValue = CommonFunction.GetRouteDataValue(filterContext.Controller.ControllerContext.RouteData, routeDataKey);
                        if (!string.IsNullOrWhiteSpace(routeValue) && !queryStringDict.ContainsKeyWithoutCase(routeDataKey))
                        {
                            queryStringDict.Add(routeDataKey, routeValue);
                        }
                    }
                }

                isValid = QueryStringValidator.IsValid(checkSum, queryStringDict);
            }
            else if (CheckIfKeyExist)
            {
                var queryStringDict = filterContext.HttpContext.Request.QueryString.ToDictionary(IncludeKeys?.ToList(), true);
                isValid = !queryStringDict.HasItem();
            }
            if (!isValid)
            {
                filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary
                    {
                        {"action", "Index"},
                        {"controller", "AppError"},
                        {"area", string.Empty},
                        {"type", GeneralQueryStringValue.InvalidQueryString}
                    });
            }
            base.OnActionExecuting(filterContext);
        }

        #endregion
    }
}