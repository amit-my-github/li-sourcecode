namespace LI.Web.Core.General.WebConstants
{
    /// <summary>
    /// Layout path class
    /// </summary>
    public static class LayoutPath
    {
        #region Member variables

        /// <summary>
        /// The layout view path
        /// </summary>
        public const string Layout = "~/Views/Shared/_Layout.cshtml";

        /// <summary>
        /// The layout after login view path
        /// </summary>
        public const string LayoutAfterLogOn = "~/Views/Shared/_LayoutAfterLogin.cshtml";

        /// <summary>
        /// The layout without login view path
        /// </summary>
        public const string LayoutWithoutLogOn = "~/Views/Shared/_LayoutWithoutLogin.cshtml";

        /// <summary>
        /// The layout administrator
        /// </summary>
        public const string LayoutAdministrator = "~/Areas/Administrator/Views/Shared/_LayoutAdministrator.cshtml";

        #endregion
    }
}