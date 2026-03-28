using LI.Core.Extensions;
using LI.Model.BusinessModel.Source;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Source;
using LI.Web.Core.General;
using StructureMap;
using System.Collections.Generic;

namespace LI.Web.Core.Logging
{
    /// <summary>
    /// Visited source class
    /// </summary>
    public class VisitedSource : IVisitedSource
    {
        #region Member Variables
        /// <summary>
        /// The visited source logger service
        /// </summary>
        private IVisitedSourceLoggerServiceProxy _visitedSourceLoggerService;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the visited source logger service.
        /// </summary>
        /// <value>
        /// The visited source logger service.
        /// </value>
        public IVisitedSourceLoggerServiceProxy VisitedSourceLoggerService
        {
            get { return _visitedSourceLoggerService ?? (_visitedSourceLoggerService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<IVisitedSourceLoggerServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter {UiCultureCode = CultureManager.GetCurrentUiCultureCode()})); }
            set { _visitedSourceLoggerService = value; }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Logs the usage for visited source.
        /// </summary>
        /// <param name="sources">The sources.</param>
        public void LogUsageForVisitedSource(ICollection<string> sources)
        {
            if (sources.HasItem())
            {
                var visitedSourceLoggerRequest = new VisitedSourceLoggerRequest
                {
                    UserId = SessionManager.UserId,
                    SiteId = SubSiteManager.GetSubSiteId()
                };
                visitedSourceLoggerRequest.Sources.AddRange(sources);
                VisitedSourceLoggerService.LogUsageForVisitedSource(visitedSourceLoggerRequest);
            }
        }

        #endregion
    }
}