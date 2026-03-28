using LI.Core.Extensions;
using LI.Model.BusinessModel.Search;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Search;
using LI.Web.Core.General;
using LI.Web.ViewModel;
using StructureMap;
using System.Web.Mvc;
using System.Web.SessionState;

namespace LI.Web.Controllers.Document
{
    /// <summary>
    /// Check publication title access controller class
    /// </summary>
    [SessionState(SessionStateBehavior.ReadOnly)]
    public class CheckPublicationTitleAccessController : Controller
    {
        #region Member variables

        /// <summary>
        /// The source service proxy
        /// </summary>
        private ISourceServiceProxy _sourceService;

        #endregion

        #region Property

        /// <summary>
        /// Gets or sets the result service.
        /// </summary>
        /// <value>
        /// The result service.
        /// </value>
        public ISourceServiceProxy SourceService
        {
            get
            {
                return _sourceService ?? (_sourceService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<ISourceServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter {UiCultureCode = CultureManager.GetCurrentUiCultureCode()}));
            }
            set { _sourceService = value; }
        }

        #endregion

        #region Actions

        /// <summary>
        /// Method  to check publication title access.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>Returns display code of the sources in json format.</returns>
        [HttpPost]
        public ActionResult Index(CheckPublicationTitleAccessViewModel model)
        {
            if (model != null && model.DisplayCode != null && model.DisplayCode.Count > 0 && SessionManager.UserId.HasValue)
            {
                var sourceRequest = new SourceAccessRequest
                {
                    UserId = SessionManager.UserId.Value
                };
                sourceRequest.Sources.AddRange(model.DisplayCode);
                var response = SourceService.GetSourcesByAccessRights(sourceRequest);
                if (response != null && response.Count > 0)
                {
                    return Json(new { d = response });
                }
            }
            return null;
        }

        #endregion
    }
}