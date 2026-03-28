using LI.ServiceProxy.Content;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using StructureMap;
using System;
using System.Web.Mvc;


namespace LI.Web.Core.HtmlHelpers
{
    /// <summary>
    /// Helper class for Controller property
    /// </summary>
    public static class CommonHelper
    {
        #region Properties

        /// <summary>
        /// Gets or sets the statistics service.
        /// </summary>
        /// <value>
        /// The statistics service.
        /// </value>
        public static IStatisticsServiceProxy StatisticsService { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the current theme.
        /// </summary>
        /// <param name="htmlHelper">The HTML helper.</param>
        /// <returns>
        /// Returns current theme
        /// </returns>
        /// <exception cref="Exception">The controller used to render this view doesn't inherit from base controller</exception>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes")]
        public static string GetCurrentTheme(this HtmlHelper htmlHelper)
        {
            if (!(htmlHelper.ViewContext.Controller is BaseController controller))
            {
#pragma warning disable S112 // General exceptions should never be thrown
                throw new Exception("The controller used to render this view doesn't inherit from base controller");
#pragma warning restore S112 // General exceptions should never be thrown
            }
            return controller.CurrentTheme;
        }

        /// <summary>
        /// Gets the site code.
        /// </summary>
        /// <param name="htmlHelper">The HTML helper.</param>
        /// <returns>
        /// Returns site code
        /// </returns>
        /// <exception cref="Exception">The controller used to render this view doesn't inherit from base controller</exception>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "contller")]
        public static string GetSiteCode(this HtmlHelper htmlHelper)
        {
            if (!(htmlHelper.ViewContext.Controller is BaseController controller))
            {
#pragma warning disable S112 // General exceptions should never be thrown
                throw new Exception("The controller used to render this view doesn't inherit from base controller");
#pragma warning restore S112 // General exceptions should never be thrown
            }
            return controller.SubSiteCode;
        }

        /// <summary>
        /// Gets the name of the site.
        /// </summary>
        /// <param name="htmlHelper">The HTML helper.</param>
        /// <returns>Site name</returns>
        public static string GetSiteName(this HtmlHelper htmlHelper)
        {
            var subSiteCode = GetSiteCode(htmlHelper);
            if (string.IsNullOrWhiteSpace(subSiteCode))
            {
                return SessionManager.UserId.HasValue ? SubSiteManager.GetSubSiteName() : SubSiteManager.GetSubSiteName(string.Empty);
            }
            return SessionManager.UserId.HasValue ? SubSiteManager.GetSubSiteName() : SubSiteManager.GetSubSiteName(subSiteCode);
        }

        /// <summary>
        /// Gets the theme based image URL.
        /// </summary>
        /// <param name="htmlHelper">The HTML helper.</param>
        /// <param name="imageName">Name of the image.</param>
        /// <returns>Return theme based image URL</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1055:UriReturnValuesShouldNotBeStrings")]
        public static string GetThemeBasedImageUrl(this HtmlHelper htmlHelper, string imageName)
        {
            var currentTheme = GetCurrentTheme(htmlHelper);
            var imageUrl = "~/" + WebsiteUrlManager.GetThemeImage(currentTheme, imageName);
            return imageUrl;
        }

        /// <summary>
        /// Gets the selected menu.
        /// </summary>
        /// <param name="htmlHelper">The HTML helper.</param>
        /// <param name="topMenu">The top menu.</param>
        /// <returns>Css class foe selected menu</returns>
        public static string GetSelectedMenu(this HtmlHelper htmlHelper, string topMenu)
        {
            var selectedTopMenu = string.Empty;
            if (htmlHelper.ViewData[GeneralViewDataKeyName.SelectedTopMenu] != null)
            {
                selectedTopMenu = htmlHelper.ViewData[GeneralViewDataKeyName.SelectedTopMenu].ToString();
            }
            return topMenu.Equals(selectedTopMenu) ? "select" : string.Empty;
        }

        /// <summary>
        /// Gets the site stat scripts.
        /// </summary>
        /// <param name="htmlHelper">The HTML helper.</param>
        /// <param name="scriptName">Name of the script.</param>
        /// <returns>StatisticsService script</returns>
        public static string GetSiteStatScripts(this HtmlHelper htmlHelper, string scriptName)
        {
            var statisticsService = StatisticsService ?? ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(GetSiteCode(htmlHelper)).GetInstance<IStatisticsServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter {UiCultureCode = CultureManager.GetCurrentUiCultureCode()});
            var statScript = statisticsService.GetScriptByName(scriptName);
            return string.IsNullOrWhiteSpace(statScript) ? string.Empty : statScript;
        }

        /// <summary>
        /// Gets the theme based image URL.
        /// </summary>
        /// <param name="htmlHelper">The HTML helper.</param>
        /// <param name="imageName">Name of the image.</param>
        /// <returns>Return theme based image URL</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA1801: Review unused parameters"),
            System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1055: UriReturnValuesShouldNotBeStrings")]
        public static string GetThemeBasedImageUrlWithoutBaseController(this HtmlHelper htmlHelper, string imageName)
        {
            var currentTheme = ThemeManager.GetCurrentTheme(string.Empty);
            var imageUrl = "~/" + WebsiteUrlManager.GetThemeImage(currentTheme, imageName);
            return imageUrl;
        }

        #endregion
    }
}