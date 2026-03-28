using AutoMapper;
using LI.Model.BusinessModel.Search.SpecialFeature;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Search;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.ViewModel.Search;
using StructureMap;
using System.Web.Mvc;

namespace LI.Web.Controllers.Document
{
    /// <summary>
    /// Special feature redirect controller.
    /// </summary>
    /// <seealso cref="Controller" />
    public class SpecialFeatureRedirectController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The special feature search service proxy
        /// </summary>
        private ISpecialFeatureSearchServiceProxy _specialFeatureSearchServiceProxy;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the special feature search service proxy.
        /// </summary>
        /// <value>
        /// The special feature search service proxy.
        /// </value>
        public ISpecialFeatureSearchServiceProxy SpecialFeatureSearchServiceProxy
        {
            get { return _specialFeatureSearchServiceProxy ?? (_specialFeatureSearchServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ISpecialFeatureSearchServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter {UiCultureCode = UiCultureCode})); }
            set { _specialFeatureSearchServiceProxy = value; }
        }

        #endregion

        #region Method

        /// <summary>
        /// Indexes the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns a document redirect location.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1062:Validate arguments of public methods", MessageId = "0")]
        public ActionResult Index(SpecialFeatureRedirectViewModel request)
        {
            ActionResult navigationActionResult = View();
            if (!string.IsNullOrWhiteSpace(request?.DocumentId) && !string.IsNullOrWhiteSpace(request.SpecialFeatureName))
            {
                var specialFeatureDataRequest = Mapper.Map<SpecialFeatureRedirectViewModel, SpecialFeatureDataRequest>(request);
                specialFeatureDataRequest.UserId = SessionManager.UserId ?? 0;
                var navigationUrl = SpecialFeatureSearchServiceProxy.GetUrl(specialFeatureDataRequest);
                if (!string.IsNullOrWhiteSpace(navigationUrl))
                {
                    navigationActionResult = Redirect(Url.Content(navigationUrl));
                }
            }
            return navigationActionResult;
        } 

        #endregion
    }
}