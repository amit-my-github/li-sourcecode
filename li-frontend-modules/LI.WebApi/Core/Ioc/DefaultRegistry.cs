using LI.Core.IO;
using LI.WebApi.Core.Logging;
using LI.WebApi.Core.Security;
using LI.WebApi.Implementation.Alert;
using LI.WebApi.Implementation.Content;
using LI.WebApi.Implementation.Digibieb;
using LI.WebApi.Implementation.HealthCheck;
using LI.WebApi.Implementation.Publisher;
using LI.WebApi.Implementation.Search;
using LI.WebApi.Implementation.User;
using StructureMap.Configuration.DSL;
using System.Diagnostics.CodeAnalysis;

namespace LI.WebApi.Core.Ioc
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
        public DefaultRegistry()
        {
            #region LI.Core

            For<IFileWrapper>().Use<FileWrapper>();
            For<IDirectoryWrapper>().Use<DirectoryWrapper>();
            For<IDirectoryInfoWrapper>().Use<DirectoryInfoWrapper>();

            #endregion

            #region Logging

            For<ILoggingManager>().Use<LoggingManager>();

            #endregion

            #region Authentication

            For<IClientAuthentication>().Use<ClientAuthentication>();

            #endregion

            #region Service implementation

            RegisterSearchServices();
            RegisterContentServices();
            RegisterPublisherServices();
            RegisterAlertServices();
            RegisterHealthServices();
            RegisterLibrarySourceServices();
            RegisterUserServices();

            #endregion

        }

        #endregion

        #region Methods

        /// <summary>
        /// Registers the search services.
        /// </summary>
        private void RegisterSearchServices()
        {
            For<ISourcesService>().Use<SourcesService>();
            For<ISearchService>().Use<SearchService>();
        }

        /// <summary>
        /// Registers the content services.
        /// </summary>
        private void RegisterContentServices()
        {
            For<IDocumentService>().Use<DocumentService>();
            For<IContentService>().Use<ContentService>().AlwaysUnique();
            For<IDocumentSearchService>().Use<DocumentSearchService>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the publisher services.
        /// </summary>
        private void RegisterPublisherServices()
        {
            For<ICustomerSubscriptionService>().Use<CustomerSubscriptionService>();
        }

        private void RegisterAlertServices()
        {
            For<IAlertService>().Use<AlertService>();
        }

        /// <summary>
        /// Registers the health services.
        /// </summary>
        private void RegisterHealthServices()
        {
            For<IHealthService>().Use<HealthService>();
        }

        /// <summary>
        /// Registers the library source(Digibieb books) services.
        /// </summary>
        private void RegisterLibrarySourceServices()
        {
            For<ILibrarySourceService>().Use<LibrarySourceService>();
        }

        /// <summary>
        /// Registers the user services.
        /// </summary>
        private void RegisterUserServices()
        {
            For<IAutoLoginTokenService>().Use<AutoLoginTokenService>();
        }

        #endregion
    }
}