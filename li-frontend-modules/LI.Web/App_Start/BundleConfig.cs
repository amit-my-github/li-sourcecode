using LI.Web.Core.Optimization;
using System.Web.Optimization;

// ReSharper disable CheckNamespace
namespace LI.Web
// ReSharper restore CheckNamespace
{
    /// <summary>
    /// Bundle configuration class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1053:StaticHolderTypesShouldNotHaveConstructors")]
    public static class BundleConfig
    {
        #region Methods

        /// <summary>
        /// Registers the CSS, Scripts like bundles
        /// </summary>
        /// <param name="bundles">The bundles.</param>
        public static void RegisterBundles(BundleCollection bundles)
        {
            #region CSS Bundle

            CssBundleConfig.RegisterBundles(bundles);

            #endregion

            #region Script Bundle

            ScriptBundleConfig.RegisterBundles(bundles);

            #endregion
        }

        #endregion
    }
}
