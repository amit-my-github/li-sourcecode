using LI.Core.Common.Constants;
using LI.ServiceProxy.Content;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.Web.Core.General;
using StructureMap;
using System.Collections.Generic;

namespace LI.Web.Core.Resources
{
    /// <summary>
    /// Search result resource manager
    /// </summary>
    public class SearchResultResourceManager
    {
        #region Member variables

        /// <summary>
        /// The _contents
        /// </summary>
        private Dictionary<string, string> _contents;

        /// <summary>
        /// The _web content service
        /// </summary>
        private IWebContentServiceProxy _webContentService;

        #endregion

        #region Properties

        /// <summary>
        /// Gets the web content service.
        /// </summary>
        /// <value>
        /// The web content service.
        /// </value>
        public IWebContentServiceProxy WebContentService
        {
            get { return _webContentService ?? (_webContentService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<IWebContentServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter {UiCultureCode = CultureManager.GetCurrentUiCultureCode()})); }
            set { _webContentService = value; }
        }

        /// <summary>
        /// Gets the content of the result not found.
        /// </summary>
        /// <value>
        /// The content of the result not found.
        /// </value>
        public string ResultNotFoundContent
        {
            get
            {
                InitializeContent();
                return _contents[ContentKey.ZeroResultContent];
            }
        }

        /// <summary>
        /// Gets the search result error desc.
        /// </summary>
        /// <value>
        /// The search result error desc.
        /// </value>
        public string SearchResultErrorDesc
        {
            get
            {
                InitializeContent();
                return _contents[ContentKey.SearchResultErrorDescription];
            }
        }

        /// <summary>
        /// Gets the solr search parse error message.
        /// </summary>
        /// <value>
        /// The solr search parse error message.
        /// </value>
        public string SolrSearchParseErrorMessage
        {
            get
            {
                InitializeContent();
                return _contents[ContentKey.SolrSearchParseErrorMessage];
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Initializes the content.
        /// </summary>
        private void InitializeContent()
        {
            if (_contents == null)
            {
                _contents =
                 WebContentService.GetWebContentByKeys(new List<string>
                    {
                        ContentKey.ZeroResultContent, ContentKey.SearchResultErrorDescription, ContentKey.SolrSearchParseErrorMessage
                    });
            }
        }

        #endregion
    }
}