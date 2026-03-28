using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Search.SpecialFeature;
using System;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Document URL helper class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IDocumentUrlHelper" />
    public class DocumentUrlHelper : BusinessBase, IDocumentUrlHelper
    {
        #region Member variables

        /// <summary>
        /// The document URL fallback cache
        /// </summary>
        private readonly IDocumentUrlFallbackCache _documentUrlFallbackCache;

        /// <summary>
        /// The document URL service invoker
        /// </summary>
        private readonly IDocumentUrlServiceInvoker _documentUrlServiceInvoker;

        /// <summary>
        /// The special feature data provider
        /// </summary>
        private readonly ISpecialFeatureDataProvider _specialFeatureDataProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentUrlHelper"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="documentUrlFallbackCache">The document URL fallback cache.</param>
        /// <param name="documentUrlServiceInvoker">The document URL service invoker.</param>
        /// <param name="specialFeatureDataProvider">The special feature data provider.</param>
        public DocumentUrlHelper(string subSiteCode, IDocumentUrlFallbackCache documentUrlFallbackCache, IDocumentUrlServiceInvoker documentUrlServiceInvoker, ISpecialFeatureDataProvider specialFeatureDataProvider)
        {
            _documentUrlFallbackCache = documentUrlFallbackCache;
            _documentUrlServiceInvoker = documentUrlServiceInvoker;
            _specialFeatureDataProvider = specialFeatureDataProvider;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _documentUrlFallbackCache.SubSiteCode = subSiteCode;
            _documentUrlServiceInvoker.SubSiteCode = subSiteCode;
            _specialFeatureDataProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _documentUrlFallbackCache.UiCultureCode = uiCultureCode;
            _documentUrlServiceInvoker.UiCultureCode = uiCultureCode;
            _specialFeatureDataProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the redirect url from content viewer service.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="url">The URL.</param>
        /// <returns>
        /// Returns redirect url from content viewer service.
        /// </returns>
        public string GetContentViewerRedirectUrl(string documentId, string url)
        {
            if (!string.IsNullOrWhiteSpace(documentId) && !string.IsNullOrWhiteSpace(url))
            {
                var uri = new Uri(url);
                if (_documentUrlFallbackCache.IsUrlPrefixExist(uri.Scheme + Uri.SchemeDelimiter + uri.Host))
                {
                    var newUrl = _documentUrlServiceInvoker.Invoke(documentId);
                    return !string.IsNullOrWhiteSpace(newUrl) ? newUrl : url;
                }
            }
            return url;
        }

        /// <summary>
        /// Gets the special feature URL.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="specialFeatureName">Name of the special feature.</param>
        /// <returns>
        /// Returns special feature URL
        /// </returns>
        public string GetSpecialFeatureUrl(string documentId, string specialFeatureName)
        {
            return !string.IsNullOrWhiteSpace(documentId) && !string.IsNullOrWhiteSpace(specialFeatureName)
                ? _specialFeatureDataProvider.GetUrl(documentId, specialFeatureName)
                : null;
        }

        #endregion

    }
}
