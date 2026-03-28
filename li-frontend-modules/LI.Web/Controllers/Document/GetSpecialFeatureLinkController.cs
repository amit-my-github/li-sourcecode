using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Search.SpecialFeature;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Search;
using LI.Web.Core.General;
using Newtonsoft.Json;
using StructureMap;
using System;
using System.Web.Mvc;
using System.Web.SessionState;

namespace LI.Web.Controllers.Document
{

    /// <summary>
    /// Get special feature link controller class
    /// </summary>
    /// <seealso cref="Controller" />
    [SessionState(SessionStateBehavior.ReadOnly)]
    public class GetSpecialFeatureLinkController : Controller
    {

        #region Member variables

        /// <summary>
        /// The log manager
        /// </summary>
        private ILoggingManager _logManager;

        /// <summary>
        /// The special feature search service proxy
        /// </summary>
        private ISpecialFeatureSearchServiceProxy _specialFeatureSearchServiceProxy;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the log manager.
        /// </summary>
        /// <value>
        /// The log manager.
        /// </value>
        public ILoggingManager LogManager
        {
            get => _logManager ?? (_logManager = new LoggingManager());
            set => _logManager = value;
        }

        /// <summary>
        /// Gets or sets the special feature search service.
        /// </summary>
        /// <value>
        /// The special feature search service.
        /// </value>
        public ISpecialFeatureSearchServiceProxy SpecialFeatureSearchService
        {
            get => _specialFeatureSearchServiceProxy ?? (_specialFeatureSearchServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<ISpecialFeatureSearchServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = CultureManager.GetCurrentUiCultureCode() }));
            set => _specialFeatureSearchServiceProxy = value;
        }

        #endregion

        #region Actions

        /// <summary>
        /// Indexes the specified document identifier.
        /// </summary>
        /// <param name="docId">The document identifier.</param>
        /// <returns>Return special feature content.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Handle exception and return status=TECH_ERROR")]
        public ActionResult Index(string docId)
        {
            string responseResult;
            try
            {
                if (!SessionManager.UserId.HasValue)
                {
                    responseResult = "{\"status\":\"USER_NOT_LOGGEDIN\"}";
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(docId))
                    {
                        responseResult = "{\"status\":\"MISSING_PARAMETER\"}";
                    }
                    else
                    {
                        responseResult = CommonFunction.CheckInputValidation(docId) ? GetSpecialFeatureLinkInformation(docId) : "{\"status\":\"INVALID_DATA\"}";
                    }
                }
            }
            catch (Exception ex)
            {
                var errMessageVal = "Error in GetSpecialFeatureLink.... docId: " + (!string.IsNullOrWhiteSpace(docId) ? docId : string.Empty) + Environment.NewLine + ex.Message + Environment.NewLine + " [Stack]:" + ex.StackTrace;
                LogManager.LogErrorMessage(errMessageVal, HttpContext);
                responseResult = "{\"status\":\"TECH_ERROR\"}";
            }
            return Content(responseResult, ContentType.ApplicationJson);
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the special feature link information.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>
        /// Returns String
        /// </returns>
        private string GetSpecialFeatureLinkInformation(string documentId)
        {
            string response = null;
            var request = new LawBrowserSpecialFeatureRequest { DocumentId = documentId, UserId = SessionManager.UserId ?? 0 };
            var responseData = SpecialFeatureSearchService.GetLawBrowserSpecialFeatures(request);
            if (responseData != null)
            {
                response = "{\"status\":\"SUCCESS\",\"searchNumber\":" + JsonConvert.ToString(responseData.SearchNumber) + ",\"articleNumberFromTitleText\":" + JsonConvert.ToString(responseData.ArticleNumber) + ",\"docLink\":" + JsonConvert.SerializeObject(responseData.SpecialFeatureLinks) + "}";
            }
            return response;
        }

        #endregion
    }
}