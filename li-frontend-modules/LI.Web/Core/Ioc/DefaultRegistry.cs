using LI.Core.IO;
using LI.Web.Core.CrabHandler;
using LI.Web.Core.Features;
using LI.Web.Core.Library;
using LI.Web.Core.Services;
using LI.Web.Infrastructure.Browser;
using LI.Web.Infrastructure.HttpCookies;
using LI.Web.Infrastructure.OpenToken;
using LI.Web.Infrastructure.SessionState;
using StructureMap.Configuration.DSL;
using System.Diagnostics.CodeAnalysis;
using IWebDavRequestHandler = LI.Web.Core.Library.IWebDavRequestHandler;

namespace LI.Web.Core.Ioc
{
    /// <summary>
    /// Default registry class
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class DefaultRegistry : Registry
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DefaultRegistry"/> class.
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        public DefaultRegistry()
        {
            #region Session manager

            For<ISessionFactory>().Use<SessionFactory>();

            #endregion

            #region Cookie manager

            For<IHttpCookieFactory>().Use<HttpCookieFactory>();

            #endregion

            #region Open token manager

            For<IOpenToken>().Use<OpenTokenManager>();

            #endregion

            #region Browser manager

            For<IBrowserCapabilities>().Use<BrowserCapabilities>();

            #endregion

            #region Document open service manager

            For<IDocumentOpenServiceManager>().Use<DocumentOpenServiceManager>();

            #endregion

            #region Feature

            For<IFeature>().Use<MoreLikeThis>().Named("MoreLikeThis");
            For<IFeature>().Use<DisplayInAppMessage>().Named("DisplayInAppMessage");
            For<IFeature>().Use<CitationExtraction>().Named("CitationExtraction");
            For<IFeature>().Use<AlumniCompany>().Named("AlumniCompany");
            For<IFeature>().Use<ThumbnailOnDossierResultPage>().Named("ThumbnailOnDossierResultPage");
            For<IFeature>().Use<ShowDocumentHighlightedAnnotation>().Named("ShowDocumentHighlightedAnnotation");
            For<IFeature>().Use<LawDocumentOpenPreference>().Named("LawDocumentOpenPreference");
            For<IFeature>().Use<JustiBot>().Named("JustiBot");
            For<IFeature>().Use<JurisprudenceDocumentOpenPreference>().Named("JurisprudenceDocumentOpenPreference");
            For<IFeature>().Use<EnhancedJurisprudenceViewer>().Named("EnhancedJurisprudenceViewer");
            For<IFeature>().Use<InViewLabelChange>().Named("InViewLabelChange");

            #endregion

            #region Website tour

            For<General.ITourCount>().Use<General.TourCount>();

            #endregion

            #region Nps feedback campaign

            For<General.INpsFeedbackCampaignManager>().Use<General.NpsFeedbackCampaignManager>();

            #endregion

            #region Library book

            For<ILibraryBookContentXmlGenerator>().Use<LibraryBookContentXmlGenerator>();
            For<IWebDavRequestHandler>().Use<Library.WebDavRequestHandler>();

            #endregion

            #region LI.Core

            For<IFileWrapper>().Use<FileWrapper>();
            For<IDirectoryWrapper>().Use<DirectoryWrapper>();
            For<IDirectoryInfoWrapper>().Use<DirectoryInfoWrapper>();
            For<LI.Core.IO.IWebDavRequestHandler>().Use<LI.Core.IO.WebDavRequestHandler>();
            For<LI.Core.FileUpload.IFileUploader>().Use<LI.Core.FileUpload.FileUploader>();

            #endregion

            #region Dossier

            For<ICrabRequestHandler>().Use<CrabRequestHandler>();

            #endregion

        }

        #endregion
    }
}