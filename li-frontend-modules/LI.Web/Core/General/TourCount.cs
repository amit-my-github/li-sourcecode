using LI.ServiceProxy.Content;
using LI.ServiceProxy.Ioc;
using StructureMap;

namespace LI.Web.Core.General
{
    /// <summary>
    /// Website tour count.
    /// </summary>
    public class TourCount : ITourCount
    {
        #region Member variables

        /// <summary>
        /// The website tour service proxy
        /// </summary>
        private IWebsiteTourServiceProxy _websiteTourServiceProxy;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the website tour service proxy.
        /// </summary>
        /// <value>
        /// The website tour service proxy.
        /// </value>
        public IWebsiteTourServiceProxy WebsiteTourServiceProxy
        {
            get
            {
                return _websiteTourServiceProxy ??
                       (_websiteTourServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<IWebsiteTourServiceProxy>());
            }
            set { _websiteTourServiceProxy = value; }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the count.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns count.
        /// </returns>
        public int GetCount(int userId)
        {
            if (!SessionManager.UnvisitedToursCount.HasValue)
            {
                SessionManager.UnvisitedToursCount = WebsiteTourServiceProxy.GetUnvisitedToursCount(userId);
            }
            return SessionManager.UnvisitedToursCount.Value;
        }

        #endregion
    }
}