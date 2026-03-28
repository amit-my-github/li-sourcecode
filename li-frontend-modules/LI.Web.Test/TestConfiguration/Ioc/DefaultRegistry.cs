using LI.Resources.Localization;
using LI.Resources.Localization.Core;
using LI.Web.Infrastructure.Browser;
using LI.Web.Infrastructure.HttpCookies;
using LI.Web.Infrastructure.OpenToken;
using LI.Web.Infrastructure.SessionState;
using StructureMap.Configuration.DSL;

namespace LI.Web.Test.TestConfiguration.Ioc
{
    /// <summary>
    /// Default registry class
    /// </summary>
    public class DefaultRegistry : Registry
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DefaultRegistry"/> class.
        /// </summary>
        public DefaultRegistry()
        {

            #region Session manager

            For<ISessionFactory>().Use<FakeSessionFactory>();

            #endregion

            #region Cookie manager

            For<IHttpCookieFactory>().Use<FakeHttpCookieFactory>();

            #endregion

            #region Open token manager

            For<IOpenToken>().Use<FakeOpenToken>();

            #endregion
            
            #region Resource manager
            
            For<IResourceManager>().Use<FakeResourceManager>();

            #endregion

            #region Browser manager

            For<IBrowserCapabilities>().Use<FakeBrowserCapabilities>();

            #endregion

        }

        #endregion
    }
}
