using System.Web.Optimization;

namespace LI.Web.Core.Optimization
{
    /// <summary>
    /// CSS bundle configuration class
    /// </summary>
    public static class CssBundleConfig
    {
        #region Member variables

        /// <summary>
        /// The public page bundle name
        /// </summary>
        private const string PublicPageBundleName = "public-bundles";

        /// <summary>
        /// The public pages common CSS
        /// </summary>
        private const string PublicPagesCommonCss = "~/Content/themes/Red/common.css";

        /// <summary>
        /// The public pages responsive CSS
        /// </summary>
        private const string PublicPagesResponsiveCss = "~/Content/themes/Red/responsive.css";
        
        /// <summary>
        /// The public pages theme bundle
        /// </summary>
        public static readonly string PublicPagesThemeBundle = "~/Content/themes/Red/" + PublicPageBundleName;

        /// <summary>
        /// The local presentation print bundle
        /// </summary>
        public const string LocalPresentationPrintBundle = "~/Content/local-presentation-print-bundles";

        /// <summary>
        /// The jquery UI bundle
        /// </summary>
        public const string JqueryUiBundle = "~/Content/jqueryui/css-bundles";

        /// <summary>
        /// The color picker bundle
        /// </summary>
        public const string ColorPickerBundle = "~/Content/colorpicker/css-bundles";
        
        /// <summary>
        /// The frontend bundle
        /// </summary>
        public const string FrontEndBundle = "~/Content/frontend-bundles";

        /// <summary>
        /// The front end responsive bundle
        /// </summary>
        public const string FrontEndResponsiveBundle = "~/Content/frontend-responsive-bundles";
        
        /// <summary>
        /// The icon bundle.
        /// </summary>
        public const string IconBundle = "~/Content/icon-bundles";

        /// <summary>
        /// The document bundle
        /// </summary>
        public const string DocumentBundle = "~/Content/document-bundles";

        /// <summary>
        /// The content viewer bundle
        /// </summary>
        public const string ContentViewerBundle = "~/Content/contentviewer-bundles";

        /// <summary>
        /// The select2 bundle
        /// </summary>
        public const string Select2Bundle = "~/Content/select2-bundle";

        /// <summary>
        /// The intro js bundle
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Js")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Js")]
        public const string IntroJsBundle = "~/Content/introjs-bundle";

        /// <summary>
        /// The google font bundle
        /// </summary>
        public const string GoogleFontBundle = "~/Content/google-bundle";

        /// <summary>
        /// The NPS survey bundle
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public const string NpsSurveyBundle = "~/Content/npssurvey-bundles";

        /// <summary>
        /// The toastr bundle
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Toastr")]
        public const string ToastrBundle = "~/Content/toastr-bundles";

        #endregion

        #region Methods

        /// <summary>
        /// Registers the stylesheet (css) bundles.
        /// </summary>
        /// <param name="bundles">The bundles collection object in Asp.Net application</param>
        public static void RegisterBundles(BundleCollection bundles)
        {
            //public page Subsite theme bundle
            bundles.Add(new StyleBundle(PublicPagesThemeBundle).Include(PublicPagesCommonCss).Include( PublicPagesResponsiveCss));
            
            //local presentation theme bundle
            bundles.Add(new StyleBundle(LocalPresentationPrintBundle).Include("~/Content/local_presentation_print.css"));
            bundles.Add(new StyleBundle(JqueryUiBundle).Include("~/Content/jqueryui/jquery-ui.css"));
            bundles.Add(new StyleBundle(ColorPickerBundle).Include("~/Content/colorpicker/colorpicker.css"));
            bundles.Add(new StyleBundle(FrontEndBundle).Include("~/Content/frontend-common.css"));
            bundles.Add(new StyleBundle(FrontEndResponsiveBundle).Include("~/Content/frontend-responsive.css"));
            bundles.Add(new StyleBundle(IconBundle).Include("~/Content/icon.css"));
            bundles.Add(new StyleBundle(DocumentBundle).Include("~/Content/local-presentation-content.css").Include("~/Content/local-presentation-style.css"));
            bundles.Add(new StyleBundle(ContentViewerBundle).Include("~/Content/local-presentation-content.css").Include("~/Content/contentviewer.css"));
            bundles.Add(new StyleBundle(Select2Bundle).Include("~/Content/Select2/select2.css"));
            bundles.Add(new StyleBundle(IntroJsBundle).Include("~/Content/introjs/introjs.css"));
            bundles.Add(new StyleBundle(GoogleFontBundle).Include("~/Content/themes/google-font.css"));
            bundles.Add(new StyleBundle(NpsSurveyBundle).Include("~/Content/NpsSurvey/npssurvey.css"));
            bundles.Add(new StyleBundle(ToastrBundle).Include("~/Content/toastr/toastr.css"));
        }

        #endregion
    }
}