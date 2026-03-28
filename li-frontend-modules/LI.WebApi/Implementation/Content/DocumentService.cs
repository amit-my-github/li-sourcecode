using LI.Model.BusinessModel.Content;
using LI.ServiceProxy;
using LI.ServiceProxy.Document;
using LI.ServiceProxy.Extensions;

namespace LI.WebApi.Implementation.Content
{
    /// <summary>
    /// Document service class
    /// </summary>
    public class DocumentService : ImplementationBase, IDocumentService
    {
        #region Member variables

        /// <summary>
        /// The access checker service proxy
        /// </summary>
        private readonly IAccessCheckerServiceProxy _accessCheckerServiceProxy;

        /// <summary>
        /// The local content provider service proxy
        /// </summary>
        private readonly ILocalContentProviderServiceProxy _localContentProviderServiceProxy;

        /// <summary>
        /// The content service
        /// </summary>
        private readonly IContentService _contentService;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentService" /> class.
        /// </summary>
        /// <param name="accessCheckerServiceProxy">The access checker service proxy.</param>
        /// <param name="localContentProviderServiceProxy">The local content provider service proxy.</param>
        /// <param name="contentService">The content service.</param>
        public DocumentService(IAccessCheckerServiceProxy accessCheckerServiceProxy, ILocalContentProviderServiceProxy localContentProviderServiceProxy, IContentService contentService)
        {
            _accessCheckerServiceProxy = accessCheckerServiceProxy;
            _localContentProviderServiceProxy = localContentProviderServiceProxy;
            _contentService = contentService;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the access checker service.
        /// </summary>
        /// <value>
        /// The access checker service.
        /// </value>
        public IAccessCheckerServiceProxy AccessCheckerService
        {
            get
            {
                _accessCheckerServiceProxy.SubSiteCode = Controller.SubSiteCode;
                _accessCheckerServiceProxy.SetParameter(new ServiceProxyParameter {UiCultureCode = Controller.CultureCode});
                return _accessCheckerServiceProxy;
            }
        }

        /// <summary>
        /// Gets the local content provider service.
        /// </summary>
        /// <value>
        /// The local content provider service.
        /// </value>
        public ILocalContentProviderServiceProxy LocalContentProviderService
        {
            get
            {
                _localContentProviderServiceProxy.SubSiteCode = Controller.SubSiteCode;
                _localContentProviderServiceProxy.SetParameter(new ServiceProxyParameter {UiCultureCode = Controller.CultureCode});
                return _localContentProviderServiceProxy;
            }
        }

        /// <summary>
        /// Gets the content service.
        /// </summary>
        /// <value>
        /// The content service.
        /// </value>
        public IContentService ContentService
        {
            get
            {
                _contentService.Controller = Controller;
                return _contentService;
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the content.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>
        /// Returns document content.
        /// </returns>
        public DocumentContent GetContent(string documentId)
        {
            DocumentContent documentContent = null;
            var hasAccess = AccessCheckerService.HasAccess(documentId, Controller.UserId);
            ContentService.LogDocumentContentRequest(documentId, hasAccess);
            if (hasAccess)
            {
                documentContent = LocalContentProviderService.GetContent(documentId);
            }
            return documentContent;
        }

        /// <summary>
        /// Determines whether is allow to use document API.
        /// </summary>
        /// <returns>
        /// True if is allow to use document API; otherwise, False.
        /// </returns>
        public bool IsAllowToUseDocumentApi()
        {
            return AccessCheckerService.IsAllowToUseDocumentApi(Controller.UserId);
        }

        #endregion
    }
}